using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Shared game feel: win vibration, confetti and one-time how-to-play cards.</summary>
public class WinFx : MonoBehaviour
{
    public static bool TipOpen { get; private set; }

    private static readonly Color[] Colors =
    {
        new Color(1f, 0.35f, 0.4f), new Color(1f, 0.8f, 0.2f), new Color(0.3f, 0.85f, 0.45f),
        new Color(0.3f, 0.65f, 1f), new Color(0.75f, 0.45f, 1f)
    };

    public static void Vibrate(long milliseconds = 40)
    {
        if (!DataSaver.IsVibrationOn())
            return;

#if UNITY_ANDROID && !UNITY_EDITOR
        using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
        using (var vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator"))
        {
            vibrator.Call("vibrate", milliseconds);
        }
#endif
    }

    /// <summary>A plain green button for screens that have no art for it.</summary>
    public static Button AddButton(Transform parent, string label, Vector2 size)
    {
        var image = AddImage(parent, new Color(0.2f, 0.7f, 0.35f), size);
        AddText(image.transform, label, 52f, Vector2.zero, size).color = Color.white;
        return image.gameObject.AddComponent<Button>();
    }

    public static void Confetti(int pieces = 90)
    {
        var fx = CreateCanvas("Confetti", 950);
        fx.StartCoroutine(fx.Rain(pieces));
    }

    /// <summary>Shows the card only the first time this key is seen.</summary>
    public static void ShowTipOnce(string key, string message)
    {
        if (TipOpen || PlayerPrefs.GetInt(key, 0) == 1)
            return;

        var tip = CreateCanvas("HowToPlay", 900);
        tip.gameObject.AddComponent<GraphicRaycaster>();
        TipOpen = true;

        var dim = AddImage(tip.transform, new Color(0f, 0f, 0f, 0.7f), Vector2.zero);
        dim.rectTransform.anchorMin = Vector2.zero;
        dim.rectTransform.anchorMax = Vector2.one;

        var card = AddImage(dim.transform, Color.white, new Vector2(880f, 620f));
        AddText(card.transform, "How to play", 72f, new Vector2(0f, 200f), new Vector2(800f, 110f));
        AddText(card.transform, message, 44f, new Vector2(0f, 20f), new Vector2(840f, 260f));

        var ok = AddButton(card.transform, "Got it", new Vector2(420f, 130f));
        ((RectTransform)ok.transform).anchoredPosition = new Vector2(0f, -200f);
        ok.onClick.AddListener(() =>
        {
            PlayerPrefs.SetInt(key, 1);
            PlayerPrefs.Save();
            Destroy(tip.gameObject);
        });
    }

    private void OnDestroy()
    {
        if (name == "HowToPlay")
            TipOpen = false;
    }

    private static WinFx CreateCanvas(string name, int order)
    {
        var go = new GameObject(name);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = order;

        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);

        return go.AddComponent<WinFx>();
    }

    private static Image AddImage(Transform parent, Color color, Vector2 size)
    {
        var image = new GameObject("Image", typeof(RectTransform)).AddComponent<Image>();
        image.transform.SetParent(parent, false);
        image.color = color;
        image.rectTransform.sizeDelta = size;
        return image;
    }

    private static TextMeshProUGUI AddText(Transform parent, string value, float size, Vector2 position, Vector2 area)
    {
        var text = new GameObject("Text", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        text.transform.SetParent(parent, false);
        text.text = value;
        text.fontSize = size;
        text.alignment = TextAlignmentOptions.Center;
        text.color = new Color(0.15f, 0.17f, 0.25f);
        text.raycastTarget = false;
        text.rectTransform.anchoredPosition = position;
        text.rectTransform.sizeDelta = area;
        return text;
    }

    private IEnumerator Rain(int count)
    {
        var area = (RectTransform)transform;
        yield return null; // let the canvas scaler size itself

        float width = area.rect.width;
        float height = area.rect.height;
        var pieces = new RectTransform[count];
        var velocity = new Vector2[count];
        var spin = new float[count];

        for (int i = 0; i < count; i++)
        {
            var image = AddImage(transform, Colors[i % Colors.Length], new Vector2(Random.Range(16f, 28f), Random.Range(24f, 40f)));
            image.raycastTarget = false;
            pieces[i] = image.rectTransform;
            pieces[i].anchoredPosition = new Vector2(Random.Range(-width / 2f, width / 2f), height / 2f + Random.Range(0f, height * 0.5f));
            velocity[i] = new Vector2(Random.Range(-120f, 120f), -Random.Range(700f, 1200f));
            spin[i] = Random.Range(-360f, 360f);
        }

        for (float time = 0f; time < 3f; time += Time.unscaledDeltaTime)
        {
            for (int i = 0; i < count; i++)
            {
                pieces[i].anchoredPosition += velocity[i] * Time.unscaledDeltaTime;
                pieces[i].Rotate(0f, 0f, spin[i] * Time.unscaledDeltaTime);
            }

            yield return null;
        }

        Destroy(gameObject);
    }
}
