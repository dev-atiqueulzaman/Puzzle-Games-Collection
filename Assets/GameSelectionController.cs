using System.Collections;
using CoppraGames;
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

    private BottomTab currentBottomTab = BottomTab.Home;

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
        StartLoading();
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

    public void OnSelectionBtnClicked(string sceneName)
    {
        MultiTechStudio.EscapeGame.SoundManager.Instance.PlaySound("button");
        SceneManager.LoadScene(sceneName);
        FirebaseManager.LogEvent("loadinggame_" + sceneName);
    }

    public void OnSettingBtn()
    {
        MultiTechStudio.EscapeGame.SoundManager.Instance.PlaySound("button");
        loadingScreen.SetActive(false);
        selectionScreen.SetActive(false);
        settingScreen.SetActive(true);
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
