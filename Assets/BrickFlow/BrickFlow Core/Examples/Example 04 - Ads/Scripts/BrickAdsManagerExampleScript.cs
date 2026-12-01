//#pragma warning disable 0649

//using System;
//using UnityEngine;
//using UnityEngine.UI;

//namespace BrickFlow
//{
//    public class AdsManagerExampleScript : MonoBehaviour
//    {
//        private Vector2 scrollView;

//        [BrickBoxGroup("Refs")]
//        [SerializeField] BrickNotchSaveArea saveArea;

//        [BrickBoxGroup("Log")]
//        [SerializeField] GameObject logPanelObject;
//        [BrickBoxGroup("Log")]
//        [SerializeField] Button logOpenButton;
//        [BrickBoxGroup("Log")]
//        [SerializeField] Button logCloseButton;
//        [BrickBoxGroup("Log")]
//        [SerializeField] Text logText;

//        [BrickBoxGroup("LevelPlay")]
//        [SerializeField] GameObject levelPlayObject;
//        [BrickBoxGroup("LevelPlay")]
//        [SerializeField] Button levelPlayTestSuiteButton;

//        [BrickBoxGroup("Banner")]
//        [SerializeField] Text bannerTitleText;
//        [BrickBoxGroup("Banner")]
//        [SerializeField] Button[] bannerButtons;

//        [BrickBoxGroup("Interstitial")]
//        [SerializeField] Text interstitialTitleText;
//        [BrickBoxGroup("Interstitial")]
//        [SerializeField] Button[] interstitialButtons;

//        [BrickBoxGroup("RV")]
//        [SerializeField] Text rewardVideoTitleText;
//        [BrickBoxGroup("RV")]
//        [SerializeField] Button[] rewardVideoButtons;

//        private BrickAdsSettings settings;

//        private void Awake()
//        {
//            saveArea.Init(new Vector2(1080, 1920));

//            // Prepare components
//            logOpenButton.onClick.AddListener(() => OnLogOpenButtonClicked());
//            logCloseButton.onClick.AddListener(() => OnLogCloseButtonClicked());

//            if(AdsManager.IsModuleActive(BrickAdProvider.LevelPlay))
//            {
//                levelPlayObject.SetActive(true);

//                levelPlayTestSuiteButton.onClick.AddListener(() => OnLevelPlayTestSuiteButtonClicked());
//            }
//            else
//            {
//                levelPlayObject.SetActive(false);
//            }

//            Application.logMessageReceived += Log;
//        }

//        private void OnLevelPlayTestSuiteButtonClicked()
//        {
//#if MODULE_LEVELPLAY
//            AdProviderHandler levelPlayProvider = AdsManager.GetAdProvider(BrickAdProvider.LevelPlay);
//            if(levelPlayProvider != null)
//            {
//                ((LevelPlayHandler)levelPlayProvider).OpenTestSuite();
//            }
//#endif
//        }

//        private void OnDestroy()
//        {
//            Application.logMessageReceived -= Log;
//        }

//        private void Start()
//        {
//            if (!BrickMonetization.IsActive) return;

//            settings = AdsManager.Settings;

//            logText.text = string.Empty;

//            bannerTitleText.text = string.Format("Banner ({0})", settings.BannerType.ToString());
//            if(settings.BannerType == BrickAdProvider.Disable)
//            {
//                for(int i = 0; i < bannerButtons.Length; i++)
//                {
//                    bannerButtons[i].interactable = false; 
//                }
//            }

//            interstitialTitleText.text = string.Format("Interstitial ({0})", settings.InterstitialType.ToString());
//            if (settings.InterstitialType == BrickAdProvider.Disable)
//            {
//                for (int i = 0; i < interstitialButtons.Length; i++)
//                {
//                    interstitialButtons[i].interactable = false;
//                }
//            }

//            rewardVideoTitleText.text = string.Format("Rewarded Video ({0})", settings.RewardedVideoType.ToString());
//            if (settings.RewardedVideoType == BrickAdProvider.Disable)
//            {
//                for (int i = 0; i < rewardVideoButtons.Length; i++)
//                {
//                    rewardVideoButtons[i].interactable = false;
//                }
//            }

//            BrickGameLoading.MarkAsReadyToHide();
//        }

//        #region Log
//        private void Log(string condition, string stackTrace, LogType type)
//        {
//            if(logText != null)
//                logText.text = logText.text.Insert(0, condition + "\n");
//        }

//        private void Log(string condition)
//        {
//            if(logText != null)
//                logText.text = logText.text.Insert(0, condition + "\n");
//        }

//        public void OnLogOpenButtonClicked()
//        {
//            logPanelObject.SetActive(true);
//        }

//        public void OnLogCloseButtonClicked()
//        {
//            logPanelObject.SetActive(false);
//        }
//        #endregion

//        #region Buttons
//        public void ShowBannerButton()
//        {
//            AdsManager.ShowBanner();
//        }

//        public void HideBannerButton()
//        {
//            AdsManager.HideBanner();
//        }

//        public void DestroyBannerButton()
//        {
//            AdsManager.DestroyBanner();
//        }

//        public void InterstitialStatusButton()
//        {
//            string message = "Interstitial " + (AdsManager.IsInterstitialLoaded() ? "is loaded" : "isn't loaded");

//            BrickSystemMessage.ShowMessage(message, 5.0f);

//            Log("[AdsManager]: " + message);
//        }

//        public void RequestInterstitialButton()
//        {
//            AdsManager.RequestInterstitial();
//        }

//        public void ShowInterstitialButton()
//        {
//            AdsManager.ShowInterstitial( (isDisplayed) =>
//            {
//                Debug.Log("[AdsManager]: Interstitial " + (isDisplayed ? "is" : "isn't") + " displayed!");
//            }, "Default", true);
//        }

//        public void RewardedVideoStatusButton()
//        {
//            string message = "RV " + (AdsManager.IsRewardBasedVideoLoaded() ? "is loaded" : "isn't loaded");

//            BrickSystemMessage.ShowMessage(message, 5.0f);

//            Log("[AdsManager]: " + message);
//        }

//        public void RequestRewardedVideoButton()
//        {
//            AdsManager.RequestRewardBasedVideo();
//        }

//        public void ShowRewardedVideoButton()
//        {
//            AdsManager.ShowRewardBasedVideo( (hasReward) =>
//            {
//                if(hasReward)
//                {
//                    Log("[AdsManager]: BrickReward is received");
//                }
//                else
//                {
//                    Log("[AdsManager]: BrickReward isn't received");
//                }
//            });
//        }
//        #endregion
//    }
//}