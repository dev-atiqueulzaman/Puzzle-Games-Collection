using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Keeps the banner ad on screen in every scene and lifts UI out from under it.
/// Backgrounds stay full screen; only controls and text that would be covered move.
/// </summary>
public class BannerSpace : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        var go = new GameObject("BannerSpace");
        DontDestroyOnLoad(go);
        go.AddComponent<BannerSpace>();
    }

    private void Awake() => SceneManager.sceneLoaded += OnSceneLoaded;

    private void OnDestroy() => SceneManager.sceneLoaded -= OnSceneLoaded;

    /// <summary>Banner height in screen pixels, 0 once ads are removed.</summary>
    public static float HeightPixels
    {
        get
        {
            if (global::Prefs.RemoveAds || NoAdsPass.Active) return 0f;
#if UNITY_EDITOR
            return Screen.height * 0.065f; // the editor reports the monitor's dpi, not a phone's
#else
            return 50f * (Screen.dpi > 0f ? Screen.dpi : 320f) / 160f;
#endif
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Consent, ad setup and splash scenes come before the hub and have no banner
        if (scene.buildIndex < SceneUtility.GetBuildIndexByScenePath("Assets/GameSelectionScene.unity")) return;
        StartCoroutine(Apply(scene));
    }

    private IEnumerator Apply(Scene scene)
    {
        yield return null; // let canvas scalers and safe area scripts run first

        if (AdsAdapter._self != null) AdsAdapter.showBanner();

        // The hub lays itself out around the banner
        if (!scene.isLoaded || scene.name == "GameSelectionScene" || HeightPixels <= 0f) yield break;

        foreach (var root in scene.GetRootGameObjects())
        foreach (var canvas in root.GetComponentsInChildren<Canvas>(true))
        {
            if (!canvas.isRootCanvas || canvas.renderMode == RenderMode.WorldSpace || canvas.scaleFactor <= 0f) continue;
            // A small gap so captions hanging below a button stay readable
            float height = (Screen.safeArea.yMin + HeightPixels) / canvas.scaleFactor + 24f;
            foreach (Transform child in canvas.transform)
            {
                // Arrow's booster bar already sits above the banner, so its panel stays at bottom 0
                if (scene.name == "ArrowGame" && child.name == "Play Ui") continue;
                Lift(child as RectTransform, height);
            }
        }
    }

    private static void Lift(RectTransform rect, float height)
    {
        if (rect == null) return;
        var parent = rect.parent as RectTransform;
        if (parent == null || parent.GetComponent<LayoutGroup>() != null) return;

        float parentHeight = parent.rect.height;
        if (parentHeight <= 0f) return;

        // Distance from the parent's bottom edge to this rect's bottom edge
        float bottom = rect.localPosition.y + rect.rect.yMin * rect.localScale.y - parent.rect.yMin;

        if (rect.rect.height * rect.localScale.y > parentHeight * 0.6f)
        {
            // Pure backgrounds and dimmers stay as they are
            if (rect.GetComponentInChildren<Selectable>(true) == null &&
                rect.GetComponentInChildren<TMPro.TMP_Text>(true) == null &&
                rect.GetComponentInChildren<Text>(true) == null) return;

            if (rect.GetComponent<Graphic>() == null && rect.anchorMin.y < rect.anchorMax.y && bottom < height)
            {
                rect.offsetMin += new Vector2(0f, height - Mathf.Max(0f, bottom));
                return;
            }

            // A panel with its own picture keeps it full screen; move what is inside
            foreach (Transform child in rect)
                Lift(child as RectTransform, height);
            return;
        }

        // Anything far below the screen is waiting to slide in, so leave it
        if (bottom < height && bottom > -50f)
            rect.anchoredPosition += new Vector2(0f, height - bottom);
    }
}
