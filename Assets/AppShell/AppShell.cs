using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// App-wide behaviour that needs no scene setup: scene fades, Android back button
/// and button press feedback. Created automatically and kept across scenes.
/// </summary>
public class AppShell : MonoBehaviour
{
    private const string HubScene = "GameSelectionScene";
    private const float FadeTime = 0.2f;

    private static AppShell instance;

    private CanvasGroup fader;
    private GameObject dialog;
    private bool loading;
    private float timeScaleBeforeDialog = 1f;
    // True when the current game still has its own popup or screen to close with back
    private bool gameWillHandleBack;
    private readonly List<RaycastResult> hits = new List<RaycastResult>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        if (instance != null) return;
        var go = new GameObject("AppShell");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<AppShell>();
    }

    public static void LoadScene(string sceneName)
    {
        if (instance == null)
        {
            SceneManager.LoadScene(sceneName);
            return;
        }

        if (!instance.loading)
            instance.StartCoroutine(instance.LoadRoutine(sceneName));
    }

    private void Awake()
    {
        var canvas = CreateCanvas("Fader", 32000);
        fader = canvas.gameObject.AddComponent<CanvasGroup>();
        CreateImage(canvas.transform, Color.black).raycastTarget = true;
        fader.alpha = 0f;
        fader.blocksRaycasts = false;

        SceneManager.sceneLoaded += OnSceneLoaded;

        // Subscribers stay ad-free from the first frame; the store confirms it a moment later
        HubStore.ApplySavedState();
        HubStore.Connect();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private IEnumerator LoadRoutine(string sceneName)
    {
        loading = true;
        fader.blocksRaycasts = true;
        yield return fader.DOFade(1f, FadeTime).SetUpdate(true).WaitForCompletion();
        yield return SceneManager.LoadSceneAsync(sceneName);
        loading = false;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single) return;

        CloseDialog();
        gameWillHandleBack = false;

        // Any scene after the hub in the build is a game; remember it so the hub can offer deals on return
        if (scene.name != HubScene && scene.buildIndex > SceneUtility.GetBuildIndexByScenePath("Assets/GameSelectionScene.unity"))
            OfferManager.NoteGamePlayed();

        fader.DOKill();
        fader.alpha = 1f;
        fader.blocksRaycasts = false;
        fader.DOFade(0f, FadeTime).SetUpdate(true);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            OnBack();

        if (Input.GetMouseButtonDown(0))
            PressFeedback();
    }

    // Cached after all Updates so a game closing its popup this frame is not seen as "nothing open"
    private void LateUpdate()
    {
        gameWillHandleBack = false;

        switch (SceneManager.GetActiveScene().name)
        {
            case "WordSearchGame":
                var screens = BBG.ScreenManager.Instance;
                var popups = BBG.PopupManager.Instance;
                gameWillHandleBack = (screens != null && screens.CurrentScreenId != screens.HomeScreenId)
                                     || (popups != null && popups.HasActivePopup);
                break;
            case "BlockPuzzleGame":
                var menu = FindFirstObjectByType<BlockPuzzleGameToolkit.Scripts.Popups.MenuManager>();
                gameWillHandleBack = menu != null && menu.popupStack.Count > 0;
                break;
        }
    }

    private void OnBack()
    {
        if (loading) return;

        if (StorePanel.IsOpen)
        {
            StorePanel.Close();
            return;
        }

        if (dialog != null)
        {
            CloseDialog();
            return;
        }

        if (gameWillHandleBack) return;

        var scene = SceneManager.GetActiveScene();

        // Consent, ads and splash scenes: ignore back while the app starts
        if (scene.buildIndex >= 0 && scene.buildIndex < SceneUtility.GetBuildIndexByScenePath("Assets/GameSelectionScene.unity"))
            return;

        if (scene.name == HubScene)
        {
            var hub = FindFirstObjectByType<GameSelectionController>();
            if (hub != null && hub.HandleBack()) return;
            ShowDialog("Exit the game?", Application.Quit);
        }
        else
        {
            ShowDialog("Back to menu?", () =>
            {
                Time.timeScale = 1f;
                LoadScene(HubScene);
            });
        }
    }

    private void PressFeedback()
    {
        var events = EventSystem.current;
        if (events == null) return;

        hits.Clear();
        events.RaycastAll(new PointerEventData(events) { position = Input.mousePosition }, hits);
        if (hits.Count == 0) return;

        var button = hits[0].gameObject.GetComponentInParent<Button>();
        if (button == null || !button.interactable) return;

        var target = button.transform;
        // Skip buttons that already animate, so their scale is never left wrong
        if (DOTween.IsTweening(target)) return;

        target.DOPunchScale(target.localScale * -0.08f, 0.18f, 1, 0f).SetUpdate(true).SetLink(button.gameObject);
    }

    private void ShowDialog(string message, System.Action onYes)
    {
        // Pause so timed levels cannot be lost while the player is reading
        timeScaleBeforeDialog = Time.timeScale;
        Time.timeScale = 0f;

        var canvas = CreateCanvas("BackDialog", 31000);
        dialog = canvas.gameObject;
        CreateImage(canvas.transform, new Color(0f, 0f, 0f, 0.7f));

        var panel = CreateImage(canvas.transform, new Color(0.13f, 0.15f, 0.25f, 1f)).rectTransform;
        SetCentered(panel, Vector2.zero, new Vector2(820, 440));
        panel.localScale = Vector3.one * 0.85f;
        panel.DOScale(1f, 0.2f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(panel.gameObject);

        CreateText(panel, message, new Vector2(0, 90), new Vector2(760, 140), 60);
        CreateButton(panel, "No", new Vector2(-195, -100), new Color(0.4f, 0.43f, 0.55f), CloseDialog);
        CreateButton(panel, "Yes", new Vector2(195, -100), new Color(0.2f, 0.7f, 0.35f), () =>
        {
            CloseDialog();
            onYes();
        });
    }

    private void CloseDialog()
    {
        if (dialog == null) return;
        Destroy(dialog);
        dialog = null;
        Time.timeScale = timeScaleBeforeDialog;
    }

    private Canvas CreateCanvas(string name, int order)
    {
        var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.transform.SetParent(transform, false);
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = order;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 2400);
        scaler.matchWidthOrHeight = 0.5f;
        return canvas;
    }

    // Stretched to fill its parent; callers that need a fixed size call SetCentered
    private static Image CreateImage(Transform parent, Color color)
    {
        var image = new GameObject("Image", typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(parent, false);
        image.color = color;
        var rect = image.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return image;
    }

    private static void SetCentered(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static void CreateText(Transform parent, string value, Vector2 position, Vector2 size, float fontSize)
    {
        var text = new GameObject("Text", typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        text.transform.SetParent(parent, false);
        SetCentered(text.rectTransform, position, size);
        text.text = value;
        text.fontSize = fontSize;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
    }

    private static void CreateButton(Transform parent, string label, Vector2 position, Color color, System.Action onClick)
    {
        var image = CreateImage(parent, color);
        SetCentered(image.rectTransform, position, new Vector2(340, 140));
        image.gameObject.AddComponent<Button>().onClick.AddListener(() => onClick());
        CreateText(image.transform, label, Vector2.zero, new Vector2(340, 140), 52);
    }
}
