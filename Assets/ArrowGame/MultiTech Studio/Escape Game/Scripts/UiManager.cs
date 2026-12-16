using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Watermelon;
#if MT_DOTWEEN
using DG.Tweening;
#endif

namespace MultiTechStudio.EscapeGame
{
    /// <summary>
    /// Handles all user interface states for menus, gameplay HUD, and result screens.
    /// </summary>
    public class UiManager : MonoBehaviour
    {
        [SerializeField] private GameObject mainMenu;
        [SerializeField] private GameObject playUI;
        [SerializeField] private GameObject levelCompleteUI;
        [SerializeField] private GameObject levelFailedUI;
        [SerializeField] private GameObject shopUI;
        [SerializeField] private SettingsUIManager settingsUIGamePlay, settingsUIMenu;
        [SerializeField] private FeatureManager featureManager;
        [SerializeField] public GameObject NotEnoughCoins;

        [Header("Main Menu UI")]
        [SerializeField] private TextMeshProUGUI levelNoText;
        [SerializeField] private TextMeshProUGUI levelDifficultyText;
        [SerializeField] private TextMeshProUGUI coinsText;
        [SerializeField] private Button playButton;
        [SerializeField] private Button closeShopButton;
        [SerializeField] private Button[] settingsButtons;
        [SerializeField] private Button[] shopButtons;
        [SerializeField] public GameObject[] adsButtons;
        public GameObject rewardPanel;

        [Header("Play UI")]
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI difficultyText;
        [SerializeField] private TextMeshProUGUI coinsTotalText;
        [SerializeField] public Sprite liveLostIcon;
        [SerializeField] public Sprite liveGainIcon;
        [SerializeField] private GameObject[] livesIcons;
        [SerializeField] private GameObject liveLoseAnim;
        [SerializeField] private Button mainMenuPlayButton;

        [Header("Level Complete UI")]
        [SerializeField] private TextMeshProUGUI coinsEarnedText;
        [SerializeField] private TextMeshProUGUI coinText_Complete;
        [SerializeField] private Button levelCompleteRvButton;
        [SerializeField] private Button nextLevelButton;
        [SerializeField] private Button mainMenuCompleteButton;

        [SerializeField] private GameObject confity;

        [Header("Coin Animation UI")]
        [SerializeField] private PopFlyMoney flyMoney;
        [SerializeField] private GameObject coinsEarnedAnim;
        [SerializeField] private RectTransform startRectTransform;
        [SerializeField] private float spreadRadius = 200f;// Calculate spread radius for initial positions
        [SerializeField] private float animationDuration = 1.5f;
        [SerializeField] private float delayBetweenCoins = 0.1f;


        [Header("Level Failed UI")]
        [SerializeField] private Button mainMenuFailedButton;
        [SerializeField] private Button retryByAdsButton;
        [SerializeField] private Button retryByCoinsButton;
        [SerializeField] private TextMeshProUGUI coinsRequiredText;

        [Header("Shop")]
        [SerializeField] private TextMeshProUGUI coin_Shop;

        [Header("Store")]
        public GameObject storePanel;
        public Button closeStoreBtn;

        private int lives;

        //private AdsManager Ads => AdsManager.Instance;
        private LevelManager levelManager;

        public event Action<int> OnCoinsChanged;
        [Header("Coins")]
        public int coins
        {
            get => global::DataSaver.GetCoins();
            private set => global::DataSaver.SetCoins(value);
        }
        public void AddCoins(int amount)
        {
            coins += amount;
            OnCoinsChanged?.Invoke(coins);
        }
        public void SpendCoins(int amount)
        {
            coins -= amount;
            OnCoinsChanged?.Invoke(coins);
        }

        void Start()
        {
            levelManager = LevelManager.Instance;
            if (!PlayerPrefs.HasKey("CanShowAd"))
            {
                PlayerPrefs.SetInt("CanShowAd", 15);
            }
            playButton?.onClick.AddListener(PlayButtonClicked);
            levelCompleteRvButton?.onClick.AddListener(LevelCompleteRvButtonClicked);
            nextLevelButton?.onClick.AddListener(NextLevelButtonClicked);

            retryByCoinsButton?.onClick.AddListener(RetryByCoinsButtonClicked);
            retryByAdsButton?.onClick.AddListener(RetryByAdsButtonClicked);

            mainMenuFailedButton?.onClick.AddListener(MainMenuButtonClicked);
            mainMenuPlayButton?.onClick.AddListener(MainMenuButtonClicked);
            mainMenuCompleteButton?.onClick.AddListener(MainMenuButtonClicked);
            closeStoreBtn?.onClick.AddListener(CloseStorePanel);

            foreach (var button in settingsButtons)
            {
                button?.onClick.AddListener(OpenSettingsUI);
            }
#if MT_IAP
            foreach (var button in shopButtons)
            {
                button?.onClick.AddListener(OpenShopUI);
            }
            closeShopButton?.onClick.AddListener(CloseShopUI);
#else
            foreach (var button in shopButtons)
            {
                button?.gameObject.SetActive(false);
            }
            foreach (var button in adsButtons)
            {
                button?.gameObject.SetActive(false);
            }
            closeShopButton?.gameObject.SetActive(false);
#endif
            UpdateLevelText();
            UpdateCoinsText();
            if (confity != null) confity.SetActive(false);
            UpdateLives();
            OnCoinsChanged += OnCoinsChangedHandler;
            SoundManager.Instance.PlayMusic("music1", loop: true, fadeInDuration: 1f);

            // The game opens straight into the current level; Home is still reachable from inside
            if (mainMenu != null) mainMenu.SetActive(false);
            StartCoroutine(PlayNextFrame());
        }

        // Waits a frame so LevelManager has spawned the level
        private System.Collections.IEnumerator PlayNextFrame()
        {
            yield return null;
            PlayButtonClicked();
        }
        void OnDisable()
        {
            OnCoinsChanged -= OnCoinsChangedHandler;
            playButton?.onClick.RemoveListener(PlayButtonClicked);
            levelCompleteRvButton?.onClick.RemoveListener(LevelCompleteRvButtonClicked);
            nextLevelButton?.onClick.RemoveListener(NextLevelButtonClicked);
            foreach (var button in settingsButtons)
            {
                button?.onClick.RemoveListener(OpenSettingsUI);
            }

            retryByCoinsButton?.onClick.RemoveListener(RetryByCoinsButtonClicked);
            retryByAdsButton?.onClick.RemoveListener(RetryByAdsButtonClicked);

            mainMenuFailedButton?.onClick.RemoveListener(MainMenuButtonClicked);
            mainMenuPlayButton?.onClick.RemoveListener(MainMenuButtonClicked);
            mainMenuCompleteButton?.onClick.RemoveListener(MainMenuButtonClicked);
            closeStoreBtn?.onClick.RemoveListener(CloseStorePanel);
#if MT_IAP
            foreach (var button in shopButtons)
            {
                button?.onClick.RemoveListener(OpenShopUI);
            }
            closeShopButton?.onClick.RemoveListener(CloseShopUI);
#endif
        }

        void OnCoinsChangedHandler(int coins)
        {
            UpdateCoinsText();
        }

        void PlayButtonClicked()
        {
            Debug.Log("Play ButtonClicked");

            SoundManager.Instance.PlaySound("button");
            if (confity != null) confity.SetActive(false);
            levelManager.ShowTutorial();

            if (mainMenu != null) mainMenu.SetActive(false);
            if (playUI != null) playUI.SetActive(true);
            if (levelCompleteUI != null) levelCompleteUI.SetActive(false);
            if (levelFailedUI != null) levelFailedUI.SetActive(false);
            if (shopUI != null) shopUI.SetActive(false);

            UpdateLevelText();
            UpdateCoinsText();
            UpdateLives();
            GridManager.I?.AnimateDotsOnLevelStart();
            levelManager.PlayLevelFormationIntro();
            levelManager.levelState = LevelState.Playing;

            FirebaseManager.LogEvent("arrow_startlevel_" + levelManager.currentLevelIndex + 1);
        }

        public void UpdateCoinsText()
        {
            if (coinsText != null) coinsText.text = coins.ToString();
            if (coinsTotalText != null) coinsTotalText.text = coins.ToString();
            if (coinText_Complete != null) coinText_Complete.text = coins.ToString();
            if (coin_Shop != null) coin_Shop.text = coins.ToString();
        }

        /// <summary>
        /// Refreshes the life indicator icons, optionally overriding the current value.
        /// </summary>
        public void UpdateLives(int livesOverride = -1)
        {
            if (livesIcons == null) return;

            if (livesOverride <= -1)
            {
                lives = levelManager != null ? levelManager.startLives : livesIcons.Length;
            }
            else
            {
                lives = livesOverride;
            }

            lives = Mathf.Clamp(lives, 0, livesIcons.Length);

            for (int i = 0; i < livesIcons.Length; i++)
            {
                if (livesIcons[i] != null)
                {
                    //livesIcons[i].SetActive(i < lives);
                    livesIcons[i].GetComponent<Image>().sprite = i < lives ? liveGainIcon : liveLostIcon;
                }
            }
        }

        public void RemoveLife()
        {
            ShowLiveLoseAnim();
            lives = Mathf.Max(0, lives - 1);

            if (livesIcons != null && livesIcons.Length > 0)
            {
                int index = Mathf.Clamp(lives, 0, livesIcons.Length - 1);
                if (livesIcons[index] != null)
                {
                    //livesIcons[index].SetActive(false);
                    livesIcons[index].GetComponent<Image>().sprite = liveLostIcon;
                }
            }

            if (lives <= 0)
            {
                if (levelManager != null) levelManager.levelState = LevelState.Failed;
                Invoke(nameof(LevelFailed), 2f);
            }
        }

        public void ShowLiveLoseAnim()
        {
            if (liveLoseAnim == null) return;

            liveLoseAnim.SetActive(true);
            var animationComponent = liveLoseAnim.GetComponent<Animation>();
            if (animationComponent != null) animationComponent.Play();
            Invoke(nameof(HideLiveLoseAnim), 2f);
        }
        private void OpenSettingsUI()
        {
            settingsUIGamePlay.OpenSettings();
        }

        public void OpenSettingMenu()
        {
            settingsUIMenu.OpenSettings();
        }

        private void HideLiveLoseAnim()
        {
            if (liveLoseAnim != null) liveLoseAnim.SetActive(false);
        }

        void LevelCompleteRvButtonClicked()
        {
            SoundManager.Instance.PlaySound("button");


            AdsAdapter.showRewardedVideoWithDelay(() =>
            {
                // The base reward was already paid at win time; the ad adds it once more
                AddCoins(levelManager.winCoinAmount);
                levelManager.LoadNextLevel();
                flyMoney.FlyMoney();
                if (levelCompleteRvButton)
                    levelCompleteRvButton.GetComponent<Button>().interactable = false;
                if (nextLevelButton)
                    nextLevelButton.GetComponent<Button>().interactable = false;

                Invoke(nameof(PlayButtonClicked), 1.2f);
            });

            FirebaseManager.LogEvent("arrow_nextlevel_" + levelManager.currentLevelIndex + 1);
            FirebaseManager.LogEvent("arrow_vid_double_reward");
        }

        void NextLevelButtonClicked()
        {
            SoundManager.Instance.PlaySound("button");

            if (levelCompleteRvButton)
                levelCompleteRvButton.GetComponent<Button>().interactable = false;
            if (nextLevelButton)
                nextLevelButton.GetComponent<Button>().interactable = false;

            if (levelManager != null)
            {
                levelManager.LoadNextLevel();
                flyMoney.FlyMoney();
            }
            Invoke(nameof(PlayButtonClicked), 1.2f);

            FirebaseManager.LogEvent("arrow_nextlevel_" + levelManager.currentLevelIndex + 1);
        }

        public void PlayConfity()
        {
            if (confity != null)
            {
                confity.SetActive(true);
                var particles = confity.GetComponent<ParticleSystem>();
                if (particles != null) particles.Play();
            }
            SoundManager.Instance.PlaySound("level_complete");
        }

        public void LevelComplete()
        {
            //if (confity != null)
            //{
            //    confity.SetActive(true);
            //    var particles = confity.GetComponent<ParticleSystem>();
            //    if (particles != null) particles.Play();
            //}

            levelManager?.IncreaseLevelNumber();
            levelManager.levelState = LevelState.Completed;
            // Pay immediately so leaving from the win screen does not lose the reward
            AddCoins(levelManager.winCoinAmount);
            DailyQuests.ReportWin("arrow");

            if (levelCompleteRvButton)
                levelCompleteRvButton.GetComponent<Button>().interactable = true;
            if (nextLevelButton)
                nextLevelButton.GetComponent<Button>().interactable = true;

            Invoke(nameof(ShowLevelCompleteUI), 1f);

            FirebaseManager.LogEvent("arrow_completelevel_" + levelManager.currentLevelIndex + 1);
        }

        private void ShowLevelCompleteUI()
        {
            //awais
            //  var ads = Ads;

            if (coinsEarnedText != null && levelManager != null)
                coinsEarnedText.text = $"+{levelManager.winCoinAmount}";

            //    if (levelCompleteRvButton != null)
            //       levelCompleteRvButton.interactable = ads != null && ads.IsRewardVideoReady();
            // StartCoinAnimation(levelManager.winCoinAmount);

            if (levelCompleteUI != null) levelCompleteUI.SetActive(true);
            if (levelFailedUI != null) levelFailedUI.SetActive(false);
            if (mainMenu != null) mainMenu.SetActive(false);
            if (shopUI != null) shopUI.SetActive(false);
            //PlayerPrefs.SetInt("CanShowAd", PlayerPrefs.GetInt("CanShowAd") - 1);
            //if (PlayerPrefs.GetInt("CanShowAd").Equals(0))
            //{
            //    PlayerPrefs.SetInt("CanShowAd", 2);

            Debug.Log("Show Interstitial");
            AdsAdapter.showInterstitialWithDelayWithCloseEvent();
            //}
        }

        private void UpdateLevelText()
        {
            if (levelManager == null || levelManager.levels == null || levelManager.levels.Count == 0) return;

            int levelNumber = levelManager.currentLevelIndex + 1;
            var levelAsset = levelManager.levels[levelManager.currentLevelIndex];
            LevelDifficulty difficulty = levelAsset.levelDifficulty;
            string difficultyString = difficulty.ToString();
            Color difficultyColor = GetDifficultyColor(difficulty);

            if (levelNoText != null) levelNoText.text = $"Level {levelNumber}";

            if (levelDifficultyText != null)
            {
                levelDifficultyText.text = difficultyString;
                var parentImage = levelDifficultyText.transform.parent.GetComponent<Image>();
                if (parentImage != null) parentImage.color = difficultyColor;
            }

            if (levelText != null) levelText.text = $"Level {levelNumber}";
            if (difficultyText != null)
            {
                difficultyText.text = difficultyString;
                difficultyText.color = difficultyColor;
            }
        }

        private void LevelFailed()
        {
            if (levelManager != null && coinsRequiredText != null)
                coinsRequiredText.text = $"{levelManager.coinsRequiredToRetry}";

            if (levelFailedUI != null) levelFailedUI.SetActive(true);
            if (levelCompleteUI != null) levelCompleteUI.SetActive(false);
            if (mainMenu != null) mainMenu.SetActive(false);
            if (playUI != null) playUI.SetActive(false);
            if (shopUI != null) shopUI.SetActive(false);
            levelManager.levelState = LevelState.Failed;

            FirebaseManager.LogEvent("arrow_faillevel_" + levelManager.currentLevelIndex + 1);
        }

        private void RetryByCoinsButtonClicked()
        {
            if (levelManager == null) return;

            if (coins < levelManager.coinsRequiredToRetry)
            {
                //NotEnoughCoins.SetActive(true);
                ShowStorePanel();
                return;
            }

            SpendCoins(levelManager.coinsRequiredToRetry);
            LoadLevel(levelManager.startLives);
            SoundManager.Instance.PlaySound("button");

            if (mainMenu != null) mainMenu.SetActive(false);
            if (playUI != null) playUI.SetActive(true);
            if (levelCompleteUI != null) levelCompleteUI.SetActive(false);
            if (levelFailedUI != null) levelFailedUI.SetActive(false);
            if (shopUI != null) shopUI.SetActive(false);
            levelManager.levelState = LevelState.Playing;

            FirebaseManager.LogEvent("arrow_retrylevelbycoins_" + levelManager.currentLevelIndex + 1);
        }

        private void RetryByAdsButtonClicked()
        {
            //awais
            SoundManager.Instance.PlaySound("button");
            //   var ads = Ads;

            //   if (ads == null || levelManager == null || !ads.IsRewardVideoReady()) return;

            //  ads.ShowRewardedAd(() =>
            //  {

            AdsAdapter.showRewardedVideoWithDelay(() =>
            {
                LoadLevel(1);
                if (mainMenu != null) mainMenu.SetActive(false);
                if (playUI != null) playUI.SetActive(true);
                if (levelCompleteUI != null) levelCompleteUI.SetActive(false);
                if (levelFailedUI != null) levelFailedUI.SetActive(false);
                if (shopUI != null) shopUI.SetActive(false);
                levelManager.levelState = LevelState.Playing;
            });

            FirebaseManager.LogEvent("arrow_retrylevelbyads_" + levelManager.currentLevelIndex + 1);
        }

        private void MainMenuButtonClicked()
        {
            SoundManager.Instance.PlaySound("button");
            levelManager?.ReloadLevel();
            LoadLevel();
            if (mainMenu != null) mainMenu.SetActive(true);
            if (playUI != null) playUI.SetActive(false);
            if (levelCompleteUI != null) levelCompleteUI.SetActive(false);
            if (levelFailedUI != null) levelFailedUI.SetActive(false);
            if (levelManager != null) levelManager.levelState = LevelState.NotStarted;
            if (shopUI != null) shopUI.SetActive(false);
        }

        public void MainMenuButtonClicked_New()
        {
            SoundManager.Instance.PlaySound("button");
            levelManager?.ReloadLevel();
            LoadLevel();
            if (mainMenu != null) mainMenu.SetActive(true);
            if (playUI != null) playUI.SetActive(false);
            if (levelCompleteUI != null) levelCompleteUI.SetActive(false);
            if (levelFailedUI != null) levelFailedUI.SetActive(false);
            if (levelManager != null) levelManager.levelState = LevelState.NotStarted;
            if (shopUI != null) shopUI.SetActive(false);
            if (settingsUIGamePlay != null) settingsUIGamePlay.gameObject.SetActive(false);
        }

        public void RestartButtonClicked_New()
        {
            SoundManager.Instance.PlaySound("button");
            levelManager?.ReloadLevel();
            LoadLevel();
            if (mainMenu != null) mainMenu.SetActive(false);
            if (playUI != null) playUI.SetActive(true);
            if (levelCompleteUI != null) levelCompleteUI.SetActive(false);
            if (levelFailedUI != null) levelFailedUI.SetActive(false);
            if (levelManager != null) levelManager.levelState = LevelState.NotStarted;
            if (shopUI != null) shopUI.SetActive(false);
            if (settingsUIGamePlay != null) settingsUIGamePlay.gameObject.SetActive(false);

            UpdateLevelText();
            UpdateCoinsText();
            UpdateLives();
            GridManager.I?.AnimateDotsOnLevelStart();
            levelManager.PlayLevelFormationIntro();
            levelManager.levelState = LevelState.Playing;
        }

        public void LoadLevel(int setLives = -1)
        {
            CancelInvoke(nameof(LevelFailed));
            UpdateLevelText();
            UpdateCoinsText();
            if (confity != null) confity.SetActive(false);
            UpdateLives(setLives);


            if (levelManager != null) levelManager.levelState = LevelState.Playing;
        }

        public void OpenShopUI()
        {
#if MT_IAP
            SoundManager.Instance.PlaySound("button");
            if (shopUI != null) shopUI.SetActive(true);
            if (mainMenu != null) mainMenu.SetActive(false);
            if (playUI != null) playUI.SetActive(false);
            if (levelCompleteUI != null) levelCompleteUI.SetActive(false);
            if (levelFailedUI != null) levelFailedUI.SetActive(false);
#endif

            FirebaseManager.LogEvent("arrow_shopopen");
        }

        private void CloseShopUI()
        {
            SoundManager.Instance.PlaySound("close");
            if (shopUI != null) shopUI.SetActive(false);
            if (mainMenu != null) mainMenu.SetActive(!Convert.ToBoolean(LevelManager.Instance.levelState == LevelState.Playing));
            if (playUI != null) playUI.SetActive(Convert.ToBoolean(LevelManager.Instance.levelState == LevelState.Playing));
            if (levelCompleteUI != null) levelCompleteUI.SetActive(false);
            if (levelFailedUI != null) levelFailedUI.SetActive(false);
        }
        public void SetAdsButtonActive(bool isActive)
        {
            //if (adsButtons != null)
            //{
            //    foreach (var button in adsButtons)
            //    {
            //        if (button != null) button.SetActive(isActive);
            //    }
            //}
        }

        private void StartCoinAnimation(int amount)
        {
            if (startRectTransform == null || coinsEarnedAnim == null || levelCompleteUI == null || coinsText == null)
                return;

            RectTransform targetRectTransform = coinsText.rectTransform;
            Canvas canvas = levelCompleteUI.GetComponentInParent<Canvas>();
            if (canvas == null) return;

            // Get world positions
            Vector3 startWorldPos = startRectTransform.position;
            Vector3 targetWorldPos = targetRectTransform.position;

            for (int i = 0; i < amount; i++)
            {
                // Instantiate coin
                GameObject coinInstance = Instantiate(coinsEarnedAnim, levelCompleteUI.transform);
                coinInstance.SetActive(true);

                RectTransform coinRect = coinInstance.GetComponent<RectTransform>();
                if (coinRect == null) continue;

                // Calculate spread offset
                float angle = (360f / amount) * i * Mathf.Deg2Rad;
                Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * spreadRadius;
                Vector3 spreadPosition = startWorldPos + offset;
                Vector3 scale = coinRect.transform.localScale;
                // coinRect.transform.localScale = Vector3.zero;

                // Set initial position at startWorldPos (no offset)
                coinRect.position = startWorldPos;

                // Add some random delay for staggered effect
                float delay = i * delayBetweenCoins + UnityEngine.Random.Range(0f, 0.1f);

                // First: Move from startWorldPos to spread position
                // Then: Continue to target position
#if MT_DOTWEEN
                Sequence coinSequence = DOTween.Sequence();
                coinSequence.AppendInterval(delay);
                coinSequence.Append(coinRect.DOMove(spreadPosition, animationDuration * 0.3f).SetEase(Ease.OutQuad)).Join(
                    coinRect.DOScale(scale, animationDuration * 0.3f).From(Vector3.zero)
                        .SetEase(Ease.OutQuad));
                coinSequence.Append(coinRect.DOMove(targetWorldPos, animationDuration).SetEase(Ease.InBack));
                coinSequence.OnComplete(() =>
                {
                    // Destroy coin after reaching target
                    if (coinInstance != null)
                        Destroy(coinInstance);
                });
#else
                // Fallback: simple instant move without tween
                coinRect.position = targetWorldPos;
                coinRect.localScale = scale;
                StartCoroutine(DestroyCoinAfterDelay(coinInstance, delay + animationDuration));
#endif
            }
        }

        private Color GetDifficultyColor(LevelDifficulty difficulty)
        {
            return difficulty switch
            {
                //LevelDifficulty.Easy => new Color(0.2f, 0.8f, 0.2f),      // Green
                //LevelDifficulty.Medium => new Color(1f, 0.8f, 0f),        // Yellow/Orange
                //LevelDifficulty.Hard => new Color(1f, 0.2f, 0.2f),        // Red
                //LevelDifficulty.VeryHard => new Color(0.8f, 0f, 0f),      // Dark Red
                _ => Color.white
            };
        }

#if !MT_DOTWEEN
        private System.Collections.IEnumerator DestroyCoinAfterDelay(GameObject coin, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (coin != null)
                Destroy(coin);
        }
#endif

        public void OnRemoveAds()
        {
            SoundManager.Instance.PlaySound("button");
            AdsAdapter.showRewardedVideoWithDelay(() =>
            {
                rewardPanel.SetActive(true);
                //AddCoins(20);
                //UpdateCoinsText();
                // PlayButtonClicked();
            });
        }

        public void CollectReward()
        {
            rewardPanel.SetActive(false);
            AddCoins(20);
            UpdateCoinsText();
            //PlayButtonClicked();
        }

        public void CloseNotEnoughPanel()
        {
            SoundManager.Instance.PlaySound("button");
            NotEnoughCoins.SetActive(false);
        }

        public void ShowStorePanel()
        {
            SoundManager.Instance.PlaySound("button");
            storePanel.SetActive(true);
        }

        public void CloseStorePanel()
        {
            SoundManager.Instance.PlaySound("button");
            storePanel.SetActive(false);
            AdsAdapter.showBanner();
        }

        public void OnClickRemoveAds()
        {
            // InAppManager.Instance.Buy_RemoveAds();
        }

        public void OnPrivacyPolicyBtn()
        {
            SoundManager.Instance.PlaySound("button");
#if UNITY_ANDROID
            Application.OpenURL("https://sites.google.com/view/cybrongamesstudio/home");
#elif UNITY_IOS
            Application.OpenURL("https://sites.google.com/view/cybrongamesstudio/home");
#endif
        }

        public void GameSelection()
        {
            SceneManager.LoadScene("GameSelectionScene");
        }
    }
}
