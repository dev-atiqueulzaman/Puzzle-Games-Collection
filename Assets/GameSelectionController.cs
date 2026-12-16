using System.Collections;
using CoppraGames;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameSelectionController : MonoBehaviour
{
    private enum BottomTab
    {
        Home,
        Challenges,
        SpinWheel,
        Reward
    }

    [Header("Panels")]
    [SerializeField] private GameObject loadingScreen;
    [SerializeField] private GameObject selectionScreen;
    [SerializeField] private GameObject settingScreen;

    [Header("Loading UI")]
    [SerializeField] private Image loadingFillImage;
    [SerializeField] private TextMeshProUGUI loadingPercentageText;
    [SerializeField] private float loadingDuration = 3f;

    public TextMeshProUGUI coins_Text;
    public TextMeshProUGUI coins_Text2;

    [Header("Bottom Bar - Normal")]
    [SerializeField] private Button homeButton;
    [SerializeField] private Button challengesButton;
    [SerializeField] private Button spinWheelButton;
    [SerializeField] private Button rewardButton;

    [Header("Bottom Bar - Selected")]
    [SerializeField] private Button homeSelectedButton;
    [SerializeField] private Button challengesSelectedButton;
    [SerializeField] private Button spinWheelSelectedButton;
    [SerializeField] private Button rewardSelectedButton;

    [Header("Rewards System")]
    [Tooltip("The 'Scripts Holder' object that has the CoppraGames Main component.")]
    [SerializeField] private Main rewardsSystem;

    [Header("First Session Tutorial")]
    [SerializeField] private Sprite tutorialHand;

    private const string ArrowScene = "ArrowGame";
    private static bool arrowTutorialDone;
    private GameObject hand;

    private BottomTab currentBottomTab = BottomTab.Home;

    // The intro loader is shown once per app launch, not after every game
    private static bool introShown;
    private static int shownCoins = -1;
    private Tween coinTween;

    private void Awake()
    {
        WireBottomBarButtons();
    }

    private void OnEnable()
    {
        UpdateCoinsText(DataSaver.GetCoins(), 0);
        DataSaver.CoinsChanged += UpdateCoinsText;
    }

    private void OnDisable()
    {
        DataSaver.CoinsChanged -= UpdateCoinsText;
    }

    private void UpdateCoinsText(int coins, int difference)
    {
        coinTween?.Kill();
        int from = shownCoins < 0 ? coins : shownCoins;
        if (from == coins)
        {
            SetCoinsText(coins);
            return;
        }

        // Count up (or down) from the last value the player saw
        SetCoinsText(from);
        coinTween = DOTween.To(() => shownCoins, SetCoinsText, coins, 0.6f).SetDelay(0.2f).SetLink(gameObject);
    }

    private void SetCoinsText(int coins)
    {
        shownCoins = coins;

        if (coins_Text != null)
        {
            coins_Text.text = coins.ToString();
        }

        if (coins_Text2 != null)
        {
            coins_Text2.text = coins.ToString();
        }
    }

    private void Start()
    {
        DailyQuests.EnsureToday();
        ApplySafeArea();
        if (FirstSession.IsNewPlayer) SetupFirstSession();

        if (introShown)
        {
            loadingScreen.SetActive(false);
            settingScreen.SetActive(false);
            SelectBottomTab(BottomTab.Home);
        }
        else
        {
            introShown = true;
            StartLoading();
        }

        MultiTechStudio.EscapeGame.SoundManager.Instance.PlayMusic("music1", loop: true, fadeInDuration: 1f);
    }

    private void StartLoading()
    {
        // Start me sirf Loading Screen active hoga
        loadingScreen.SetActive(true);
        selectionScreen.SetActive(false);
        settingScreen.SetActive(false);

        // Loading UI reset
        loadingFillImage.fillAmount = 0f;
        loadingPercentageText.text = "0%";

        StartCoroutine(LoadingRoutine());
    }

    private IEnumerator LoadingRoutine()
    {
        float elapsedTime = 0f;

        while (elapsedTime < loadingDuration)
        {
            elapsedTime += Time.deltaTime;

            // 0 se 1 ke darmiyan progress
            float progress = Mathf.Clamp01(elapsedTime / loadingDuration);

            // Image fill
            loadingFillImage.fillAmount = progress;

            // Same value ko 0 se 100 me convert karo
            int percentage = Mathf.RoundToInt(progress * 100f);

            loadingPercentageText.text = percentage + "%";

            yield return null;
        }

        // Ensure exact final values
        loadingFillImage.fillAmount = 1f;
        loadingPercentageText.text = "100%";

        // Loading complete hone ke baad selection screen
        loadingScreen.SetActive(false);
        settingScreen.SetActive(false);
        SelectBottomTab(BottomTab.Home);
    }

    // A new player is pointed at the Arrow card, which stays on screen until they leave the hub
    private void SetupFirstSession()
    {
        var swap = selectionScreen.GetComponentInChildren<SwappingAnimation>(true);
        if (swap == null) return;
        swap.autoSwap = false;

        var play = swap.transform.Find("Arrow/Play") as RectTransform;
        if (arrowTutorialDone || tutorialHand == null || play == null) return;

        hand = new GameObject("TutorialHand", typeof(RectTransform), typeof(Image));
        hand.layer = play.gameObject.layer;
        var rect = (RectTransform)hand.transform;
        rect.SetParent(play, false);
        rect.sizeDelta = new Vector2(220f, 220f);
        rect.anchoredPosition = new Vector2(150f, -90f);

        var image = hand.GetComponent<Image>();
        image.sprite = tutorialHand;
        image.preserveAspect = true;
        image.raycastTarget = false;

        // Tap-tap motion toward the button
        rect.DOAnchorPos(rect.anchoredPosition + new Vector2(-40f, 40f), 0.55f)
            .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(hand);
    }

    public void OnSelectionBtnClicked(string sceneName)
    {
        if (sceneName == ArrowScene)
        {
            arrowTutorialDone = true;
            if (hand != null) Destroy(hand);
        }

        MultiTechStudio.EscapeGame.SoundManager.Instance.PlaySound("button");
        AppShell.LoadScene(sceneName);
        FirebaseManager.LogEvent("loadinggame_" + sceneName);
    }

    // Android back inside the menu. Returns false when there is nothing left to close
    public bool HandleBack()
    {
        if (loadingScreen.activeSelf) return true;
        if (settingScreen.activeSelf)
        {
            OnSettingBack();
            return true;
        }
        if (currentBottomTab != BottomTab.Home)
        {
            SelectBottomTab(BottomTab.Home);
            return true;
        }
        return false;
    }

    // A reward window closed with its own X button: move the bar back to Home
    private void LateUpdate()
    {
        if (currentBottomTab == BottomTab.Home || rewardsSystem == null || settingScreen.activeSelf) return;
        if (rewardsSystem.DailyRewardsWindow.gameObject.activeSelf
            || rewardsSystem.QuestWindow.gameObject.activeSelf
            || rewardsSystem.SpinWheelWindow.gameObject.activeSelf) return;

        SelectBottomTab(BottomTab.Home);
    }

    // Keeps the header clear of notches and the game list clear of the banner ad
    private void ApplySafeArea()
    {
        var canvas = selectionScreen.GetComponentInParent<Canvas>();
        if (canvas == null) return;

        float scale = canvas.rootCanvas.scaleFactor;
        if (scale <= 0f) return;

        float top = (Screen.height - Screen.safeArea.yMax) / scale;
        float bottom = Screen.safeArea.yMin / scale;

        // Zero once ads are removed
        bottom += BannerSpace.HeightPixels / scale;

        foreach (RectTransform child in selectionScreen.transform)
        {
            if (child.name == "CategoryListScrollRect")
            {
                child.offsetMin += new Vector2(0f, bottom);
                child.offsetMax -= new Vector2(0f, top);
            }
            else
            {
                child.anchoredPosition -= new Vector2(0f, top);
            }
        }

        // Home button -> Background -> BottomBar
        if (homeButton != null)
            ((RectTransform)homeButton.transform.parent.parent).anchoredPosition += new Vector2(0f, bottom);
    }

    public void OnSettingBtn()
    {
        MultiTechStudio.EscapeGame.SoundManager.Instance.PlaySound("button");
        loadingScreen.SetActive(false);
        selectionScreen.SetActive(false);
        settingScreen.SetActive(true);

        var panel = settingScreen.transform.Find("BG");
        if (panel != null)
        {
            panel.DOKill();
            panel.localScale = Vector3.one * 0.85f;
            panel.DOScale(1f, 0.2f).SetEase(Ease.OutBack).SetLink(panel.gameObject);
        }
    }

    public void OnSettingBack()
    {
        loadingScreen.SetActive(false);
        selectionScreen.SetActive(true);
        settingScreen.SetActive(false);
    }

    public void OnPrivacyBtn()
    {
        MultiTechStudio.EscapeGame.SoundManager.Instance.PlaySound("button");
        Application.OpenURL("https://sites.google.com/view/cybrongamesstudio/home");
    }

    // BOTTOM BAR

    private void WireBottomBarButtons()
    {
        AddTabListener(homeButton, BottomTab.Home);
        AddTabListener(homeSelectedButton, BottomTab.Home);

        AddTabListener(challengesButton, BottomTab.Challenges);
        AddTabListener(challengesSelectedButton, BottomTab.Challenges);

        AddTabListener(spinWheelButton, BottomTab.SpinWheel);
        AddTabListener(spinWheelSelectedButton, BottomTab.SpinWheel);

        AddTabListener(rewardButton, BottomTab.Reward);
        AddTabListener(rewardSelectedButton, BottomTab.Reward);
    }

    private void AddTabListener(Button button, BottomTab tab)
    {
        if (button == null) return;
        button.onClick.AddListener(() => OnBottomTabClicked(tab));
    }

    private void OnBottomTabClicked(BottomTab tab)
    {
        if (currentBottomTab == tab) return;

        MultiTechStudio.EscapeGame.SoundManager.Instance.PlaySound("button");
        SelectBottomTab(tab);
    }

    private void SelectBottomTab(BottomTab tab)
    {
        currentBottomTab = tab;

        SetTabVisual(homeButton, homeSelectedButton, tab == BottomTab.Home);
        SetTabVisual(challengesButton, challengesSelectedButton, tab == BottomTab.Challenges);
        SetTabVisual(spinWheelButton, spinWheelSelectedButton, tab == BottomTab.SpinWheel);
        SetTabVisual(rewardButton, rewardSelectedButton, tab == BottomTab.Reward);

        selectionScreen.SetActive(tab == BottomTab.Home);

        switch (tab)
        {
            case BottomTab.Challenges:
                if (rewardsSystem != null) rewardsSystem.OnClickQuestButton();
                break;

            case BottomTab.SpinWheel:
                if (rewardsSystem != null) rewardsSystem.OnClickSpinwheelButton();
                break;

            case BottomTab.Reward:
                if (rewardsSystem != null) rewardsSystem.OnClickDailyRewardsButton();
                break;

            case BottomTab.Home:
            default:
                CloseRewardWindows();
                break;
        }
    }

    private void SetTabVisual(Button normalButton, Button selectedButton, bool isSelected)
    {
        if (normalButton != null) normalButton.gameObject.SetActive(!isSelected);
        if (selectedButton != null) selectedButton.gameObject.SetActive(isSelected);
    }

    private void CloseRewardWindows()
    {
        if (rewardsSystem == null) return;

        rewardsSystem.ShowDailyRewardsWindow(false);
        rewardsSystem.ShowQuestWindow(false);
        rewardsSystem.ShowSpinWheelWindow(false);
    }
}
