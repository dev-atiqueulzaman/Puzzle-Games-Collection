using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Put on a canvas or panel that animates itself, so PanelFx leaves it alone.</summary>
public class NoPanelFx : MonoBehaviour { }

/// <summary>
/// Gives every popup in every game a pop-in with sound, and a close sound when it goes away.
/// It watches the UI canvases, so no game code or scene needs changing. A panel counts as a popup when
/// its name looks like one (popup, settings, complete, fail...), it appears at least a moment after the
/// scene loaded, and it is not already being animated by the game itself.
/// </summary>
public class PanelFx : MonoBehaviour
{
    private const float Duration = 0.3f;
    private const float StartDelay = 1.5f;
    private const int MaxDepth = 3;
    private const int MaxChildren = 60;

    private static readonly string[] Include =
    {
        "popup", "pop_up", "pop up", "dialog", "window", "settings", "pause", "complete", "fail", "win", "lose",
        "reward", "revive", "offer", "gameover", "game over", "result", "continue", "quit", "exit", "rate", "panel", "store", "shop", "lives"
    };

    private static readonly string[] Exclude =
    {
        "hud", "top", "bottom", "bar", "button", "btn", "text", "label", "icon", "image", "bg", "background", "item",
        "tile", "cell", "fx", "effect", "particle", "hand", "grid", "slot", "row", "content", "viewport", "scroll", "banner", "booster", "toggle", "tab"
    };

    private static readonly string[] Big = { "complete", "win", "fail", "lose", "gameover", "game over", "result", "reward", "revive" };

    private static PanelFx instance;
    private static AudioClip open;
    private static AudioClip close;
    private static AudioClip whoosh;

    private readonly Dictionary<int, bool> active = new Dictionary<int, bool>();
    private readonly HashSet<int> baselined = new HashSet<int>();
    private readonly Dictionary<int, Transform> opened = new Dictionary<int, Transform>();
    private readonly HashSet<int> running = new HashSet<int>();
    private readonly List<Canvas> canvases = new List<Canvas>();
    private readonly List<int> closed = new List<int>();
    private AudioSource source;
    private float sceneStart;
    private float nextRefresh;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        if (instance != null) return;
        var go = new GameObject("PanelFx");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<PanelFx>();
    }

    private void Awake()
    {
        open = Resources.Load<AudioClip>("PanelSfx/panel_open");
        close = Resources.Load<AudioClip>("PanelSfx/panel_close");
        whoosh = Resources.Load<AudioClip>("PanelSfx/panel_whoosh");
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        sceneStart = Time.unscaledTime;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Additive) return;
        active.Clear();
        baselined.Clear();
        opened.Clear();
        canvases.Clear();
        sceneStart = Time.unscaledTime;
        nextRefresh = 0f;
    }

    public static void PlayOpen() { if (instance != null) instance.Play(open, 0.8f); }
    public static void PlayClose() { if (instance != null) instance.Play(close, 0.8f); }

    private void Play(AudioClip clip, float volume)
    {
        if (clip == null || !DataSaver.IsSoundOn()) return;
        source.PlayOneShot(clip, volume * DataSaver.GetSoundVolume(1f));
    }

    private void LateUpdate()
    {
        if (Time.unscaledTime >= nextRefresh)
        {
            nextRefresh = Time.unscaledTime + 0.5f;
            RefreshCanvases();
        }

        for (int i = canvases.Count - 1; i >= 0; i--)
        {
            if (canvases[i] == null) { canvases.RemoveAt(i); continue; }
            bool baseline = baselined.Add(canvases[i].GetInstanceID());
            Scan(canvases[i].transform, 0, baseline);
        }

        closed.Clear();
        foreach (var pair in opened)
            if (pair.Value == null || !pair.Value.gameObject.activeInHierarchy)
                closed.Add(pair.Key);
        foreach (int id in closed)
        {
            opened.Remove(id);
            Play(close, 0.7f);
        }
    }

    private void RefreshCanvases()
    {
        foreach (var canvas in FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (canvas.isRootCanvas && !canvases.Contains(canvas))
                canvases.Add(canvas);
    }

    private void Scan(Transform node, int depth, bool baseline)
    {
        int id = node.GetInstanceID();
        bool now = node.gameObject.activeInHierarchy;
        bool known = active.TryGetValue(id, out bool was);
        active[id] = now;

        if (now && !baseline && (!known || !was))
            TryAnimate(node);

        if (depth >= MaxDepth || node.childCount > MaxChildren) return;
        for (int i = 0; i < node.childCount; i++)
            Scan(node.GetChild(i), depth + 1, baseline);
    }

    private void TryAnimate(Transform node)
    {
        if (Time.unscaledTime - sceneStart < StartDelay || running.Contains(node.GetInstanceID())) return;

        string name = node.name.ToLowerInvariant();
        if (!Matches(name, Include) || Matches(name, Exclude)) return;

        var rect = node as RectTransform;
        if (rect == null || rect.rect.width < 250f || rect.rect.height < 250f) return;
        if (node.GetComponent<Selectable>() != null || node.GetComponent<Animator>() != null || node.GetComponent<Animation>() != null) return;
        if (node.GetComponentInParent<NoPanelFx>() != null) return;
        if (!Mathf.Approximately(node.localScale.x, 1f) || !Mathf.Approximately(node.localScale.y, 1f)) return;
        var group = node.GetComponent<CanvasGroup>();
        if (group != null && group.alpha < 0.99f) return;

        bool big = Matches(name, Big);
        Play(big ? whoosh : open, 0.8f);
        opened[node.GetInstanceID()] = node;
        StartCoroutine(PopIn(rect, group, big));
    }

    private static bool Matches(string name, string[] words)
    {
        foreach (string word in words)
            if (name.Contains(word)) return true;
        return false;
    }

    private IEnumerator PopIn(RectTransform rect, CanvasGroup group, bool big)
    {
        int id = rect.GetInstanceID();
        running.Add(id);

        Vector3 scale = rect.localScale;
        bool centered = Mathf.Abs(rect.pivot.x - 0.5f) < 0.05f && Mathf.Abs(rect.pivot.y - 0.5f) < 0.05f;
        float from = big ? 0.6f : 0.8f;
        bool added = group == null;
        if (added) group = rect.gameObject.AddComponent<CanvasGroup>();
        float alpha = added ? 1f : group.alpha;

        var buttons = new List<RectTransform>();
        if (big)
            CollectButtons(rect, 0, buttons);
        foreach (var button in buttons)
            button.localScale = Vector3.zero;

        for (float t = 0f; t < Duration + buttons.Count * 0.08f + 0.25f; t += Time.unscaledDeltaTime)
        {
            if (rect == null) yield break;
            float k = Mathf.Clamp01(t / Duration);
            if (centered) rect.localScale = scale * Mathf.LerpUnclamped(from, 1f, EaseOutBack(k));
            group.alpha = alpha * Mathf.Clamp01(k * 2.5f);

            for (int i = 0; i < buttons.Count; i++)
            {
                if (buttons[i] == null) continue;
                float bk = Mathf.Clamp01((t - Duration * 0.6f - i * 0.08f) / 0.25f);
                buttons[i].localScale = Vector3.one * EaseOutBack(bk);
            }
            yield return null;
        }

        if (rect == null) yield break;
        rect.localScale = scale;
        group.alpha = alpha;
        foreach (var button in buttons)
            if (button != null) button.localScale = Vector3.one;
        running.Remove(id);
    }

    private static void CollectButtons(Transform node, int depth, List<RectTransform> list)
    {
        for (int i = 0; i < node.childCount; i++)
        {
            var child = node.GetChild(i) as RectTransform;
            if (child == null || !child.gameObject.activeSelf) continue;
            if (child.GetComponent<Button>() != null && child.GetComponent<Animator>() == null
                && Mathf.Approximately(child.localScale.x, 1f) && child.pivot.x > 0.4f && child.pivot.x < 0.6f)
                list.Add(child);
            else if (depth < 2)
                CollectButtons(child, depth + 1, list);
        }
    }

    private static float EaseOutBack(float x)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float p = x - 1f;
        return 1f + c3 * p * p * p + c1 * p * p;
    }
}
