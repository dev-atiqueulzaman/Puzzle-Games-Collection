//#pragma warning disable 0618

//using System.Threading.Tasks;
//using UnityEngine;

//#if MODULE_LEVELPLAY
//using Unity.Services.LevelPlay;
//#endif

//namespace BrickFlow
//{
//#if MODULE_LEVELPLAY
//    public class LevelPlayHandler : AdProviderHandler
//    {
//        private LevelPlayBannerAd bannerAd;
//        private LevelPlayInterstitialAd interstitialAd;
//        private LevelPlayRewardedAd rewardedVideoAd;

//        protected TaskCompletionSource<bool> loadingTask;

//        public LevelPlayHandler(BrickAdProvider moduleType) : base(moduleType) { }

//        protected override async Task<bool> InitProviderAsync()
//        {
//            if (BrickMonetization.BrickVerboseLogging)
//            {
//                Debug.Log("[AdsManager]: LevelPlay is trying to initialize!", adsSettings);

//                LevelPlay.ValidateIntegration();
//            }

//            loadingTask = new TaskCompletionSource<bool>();

//            LevelPlay.OnInitSuccess += OnInitSucces;
//            LevelPlay.OnInitFailed += OnInitFailed;

//            LevelPlay.SetConsent(BrickConsentData.IsConsentGiven);

//            if (BrickMonetization.DebugMode)
//                LevelPlay.SetMetaData("is_test_suite", "enable");

//            LevelPlay.Init(GetAppKey());

//            return await loadingTask.Task;
//        }

//        private void OnInitFailed(LevelPlayInitError error)
//        {
//            Debug.LogError($"[AdsManager]: LevelPlay failed to initialized! Error: #{error.ErrorCode} {error.ErrorMessage}");

//            loadingTask?.SetResult(false);
//        }

//        private void OnInitSucces(LevelPlayConfiguration configuration)
//        {
//            if (BrickMonetization.BrickVerboseLogging)
//                Debug.Log("[AdsManager]: LevelPlay is initialized!");

//            OnInitCompleted();

//            loadingTask?.SetResult(true);

//            LevelPlay.OnInitSuccess -= OnInitSucces;
//            LevelPlay.OnInitFailed -= OnInitFailed;
//        }


//        private void OnInitCompleted()
//        {
//            // Banner
//            LevelPlayAdSize bannerSize = LevelPlayAdSize.BANNER;
//            switch (adsSettings.BrickLevelPlayContainer.BannerType)
//            {
//                case BrickLevelPlayContainer.BannerPlacementType.Large:
//                    bannerSize = LevelPlayAdSize.LARGE;
//                    break;
//                case BrickLevelPlayContainer.BannerPlacementType.Rectangle:
//                    bannerSize = LevelPlayAdSize.MEDIUM_RECTANGLE;
//                    break;
//                case BrickLevelPlayContainer.BannerPlacementType.Leaderboard:
//                    bannerSize = LevelPlayAdSize.LEADERBOARD;
//                    break;
//            }

//            LevelPlayBannerPosition bannerPosition = LevelPlayBannerPosition.BottomCenter;
//            if (adsSettings.BrickLevelPlayContainer.BrickBannerPosition == BrickBannerPosition.Top)
//                bannerPosition = LevelPlayBannerPosition.TopCenter;

//            LevelPlayBannerAd.Config bannerConfig = new LevelPlayBannerAd.Config.Builder().SetPosition(bannerPosition).SetSize(bannerSize).Build();

//            bannerAd = new LevelPlayBannerAd(GetBannerID(), bannerConfig);
//            bannerAd.OnAdLoaded += BannerOnAdLoadedEvent;
//            bannerAd.OnAdDisplayed += BannerOnAdDisplayedEvent;

//            // Interstitial
//            interstitialAd = new LevelPlayInterstitialAd(GetInterstitialID());

//            // Register to events
//            interstitialAd.OnAdLoaded += InterstitialOnAdLoadedEvent;
//            interstitialAd.OnAdLoadFailed += InterstitialOnAdLoadFailedEvent;
//            interstitialAd.OnAdDisplayed += InterstitialOnAdDisplayedEvent;
//            interstitialAd.OnAdDisplayFailed += InterstitialOnAdDisplayFailedEvent;
//            interstitialAd.OnAdClosed += InterstitialOnAdClosedEvent;

//            // Create Rewarded Video object
//            rewardedVideoAd = new LevelPlayRewardedAd(GetRewardedVideoID());

//            // Register to Rewarded Video events
//            rewardedVideoAd.OnAdDisplayed += RewardedVideoOnAdOpenedEvent;
//            rewardedVideoAd.OnAdDisplayFailed += RewardedVideoOnAdShowFailedEvent;
//            rewardedVideoAd.OnAdRewarded += RewardedVideoOnAdRewardedEvent;
//            rewardedVideoAd.OnAdClosed += RewardedVideoOnAdClosedEvent;

//            if (BrickMonetization.DebugMode)
//                OpenTestSuite();
//        }

//        #region Rewarded Ad
//        public override void RequestRewardedVideo()
//        {
//            if (rewardedVideoAd != null)
//                rewardedVideoAd.LoadAd();
//        }

//        public override void ShowRewardedVideo(AdvertisementCallback callback)
//        {
//            if (rewardedVideoAd != null)
//                rewardedVideoAd.ShowAd();
//        }

//        public override bool IsRewardedVideoLoaded()
//        {
//            return rewardedVideoAd != null && rewardedVideoAd.IsAdReady();
//        }

//        // The Rewarded Video ad view has opened. Your activity will loose focus.
//        private void RewardedVideoOnAdOpenedEvent(LevelPlayAdInfo adInfo)
//        {
//            AdsManager.CallEventInMainThread(delegate
//            {
//                AudioListener.pause = true;

//                if (BrickMonetization.BrickVerboseLogging)
//                    Debug.Log("[AdsManager]: RewardedVideoOnAdOpenedEvent event received");

//                AdsManager.OnProviderAdDisplayed(BrickAdProvider.LevelPlay, BrickAdType.RewardedVideo);
//            });
//        }

//        // The Rewarded Video ad view is about to be closed. Your activity will regain its focus.
//        private void RewardedVideoOnAdClosedEvent(LevelPlayAdInfo info)
//        {
//            AdsManager.CallEventInMainThread(delegate
//            {
//                AudioListener.pause = false;

//                if (BrickMonetization.BrickVerboseLogging)
//                    Debug.Log("[AdsManager]: RewardedVideoOnAdClosedEvent event received");

//                AdsManager.OnProviderAdClosed(BrickAdProvider.LevelPlay, BrickAdType.RewardedVideo);
//            });
//        }

//        // The user completed to watch the video, and should be rewarded.
//        // The placement parameter will include the reward data.
//        // When using server-to-server callbacks, you may ignore this event and wait for the ironSource server callback.
//        private void RewardedVideoOnAdRewardedEvent(LevelPlayAdInfo info, LevelPlayReward reward)
//        {
//            AdsManager.CallEventInMainThread(delegate
//            {
//                AdsManager.ExecuteRewardVideoCallback(true);

//                if (BrickMonetization.BrickVerboseLogging)
//                    Debug.Log("[AdsManager]: RewardedVideoOnAdRewardedEvent event received");

//                AdsManager.ResetInterstitialDelayTime();
//                AdsManager.RequestRewardBasedVideo();
//            });
//        }

//        // The rewarded video ad was failed to show.
//        private void RewardedVideoOnAdShowFailedEvent(LevelPlayAdInfo info, LevelPlayAdError error)
//        {
//            AdsManager.CallEventInMainThread(delegate
//            {
//                AdsManager.ExecuteRewardVideoCallback(false);

//                if (BrickMonetization.BrickVerboseLogging)
//                    Debug.Log("[AdsManager]: RewardedVideoOnAdShowFailedEvent event received with message: " + error);

//                HandleAdLoadFailure(BrickAdType.RewardedVideo, error.ErrorMessage, ref rewardedRetryAttempt, () => RequestRewardedVideo());
//            });
//        }

//        /// <summary>
//        /// Retrieves the Rewarded Video ID based on the platform
//        /// </summary>
//        public string GetRewardedVideoID()
//        {
//#if UNITY_EDITOR
//            return "unused";
//#elif UNITY_ANDROID
//            return adsSettings.BrickLevelPlayContainer.AndroidRVID;
//#elif UNITY_IOS
//            return adsSettings.BrickLevelPlayContainer.IOSRVID;
//#else
//            return "unexpected_platform";
//#endif
//        }
//        #endregion

//        #region Interstitial
//        public override void RequestInterstitial()
//        {
//            if (interstitialAd != null)
//                interstitialAd.LoadAd();
//        }

//        public override void ShowInterstitial(AdvertisementCallback callback)
//        {
//            if(interstitialAd != null)
//                interstitialAd.ShowAd();
//        }

//        public override bool IsInterstitialLoaded()
//        {
//            return interstitialAd != null && interstitialAd.IsAdReady();
//        }

//        private void InterstitialOnAdClosedEvent(LevelPlayAdInfo info)
//        {
//            AdsManager.CallEventInMainThread(delegate
//            {
//                AudioListener.pause = false;

//                if (BrickMonetization.BrickVerboseLogging)
//                    Debug.Log("[AdsManager]: InterstitialOnAdClosedEvent event received");

//                AdsManager.OnProviderAdClosed(BrickAdProvider.LevelPlay, BrickAdType.Interstitial);

//                AdsManager.ExecuteInterstitialCallback(true);

//                AdsManager.ResetInterstitialDelayTime();
//                AdsManager.RequestInterstitial();
//            });
//        }

//        private void InterstitialOnAdDisplayFailedEvent(LevelPlayAdInfo info, LevelPlayAdError error)
//        {
//            AdsManager.CallEventInMainThread(delegate
//            {
//                if (BrickMonetization.BrickVerboseLogging)
//                    Debug.Log("[AdsManager]: Interstitial ad failed to load an ad with error: " + error.ErrorMessage);

//                HandleAdLoadFailure(BrickAdType.Interstitial, error.ErrorMessage, ref interstitialRetryAttempt, () => RequestInterstitial());
//            });
//        }

//        private void InterstitialOnAdDisplayedEvent(LevelPlayAdInfo info)
//        {
//            AdsManager.CallEventInMainThread(delegate
//            {
//                AudioListener.pause = true;

//                if (BrickMonetization.BrickVerboseLogging)
//                    Debug.Log("[AdsManager]: InterstitialOnAdDisplayedEvent event received");

//                AdsManager.OnProviderAdDisplayed(BrickAdProvider.LevelPlay, BrickAdType.Interstitial);
//            });
//        }

//        private void InterstitialOnAdLoadFailedEvent(LevelPlayAdError error)
//        {
//            AdsManager.CallEventInMainThread(delegate
//            {
//                if (BrickMonetization.BrickVerboseLogging)
//                    Debug.Log("[AdsManager]: Interstitial ad failed to load an ad with error: " + error.ErrorMessage);

//                HandleAdLoadFailure(BrickAdType.Interstitial, error.ErrorMessage, ref interstitialRetryAttempt, () => RequestInterstitial());
//            });
//        }

//        private void InterstitialOnAdLoadedEvent(LevelPlayAdInfo info)
//        {
//            AdsManager.CallEventInMainThread(delegate
//            {
//                if (BrickMonetization.BrickVerboseLogging)
//                    Debug.Log("[AdsManager]: Interstitial ad loaded");

//                interstitialRetryAttempt = RETRY_ATTEMPT_DEFAULT_VALUE;

//                AdsManager.OnProviderAdLoaded(BrickAdProvider.LevelPlay, BrickAdType.Interstitial);
//            });
//        }

//        /// <summary>
//        /// Retrieves the interstitial ID based on the platform
//        /// </summary>
//        public string GetInterstitialID()
//        {
//#if UNITY_EDITOR
//            return "unused";
//#elif UNITY_ANDROID
//            return adsSettings.BrickLevelPlayContainer.AndroidInterstitialID;
//#elif UNITY_IOS
//            return adsSettings.BrickLevelPlayContainer.IOSInterstitialID;
//#else
//            return "unexpected_platform";
//#endif
//        }
//        #endregion

//        #region Banner
//        public override void DestroyBanner()
//        {
//            if(bannerAd != null)
//            {
//                bannerAd.DestroyAd();
//                bannerAd = null;
//            }

//            AdsManager.OnProviderAdClosed(BrickAdProvider.LevelPlay, BrickAdType.Banner);
//        }

//        public override void HideBanner()
//        {
//            if (bannerAd != null)
//            {
//                bannerAd.HideAd();
//            }

//            AdsManager.OnProviderAdClosed(BrickAdProvider.LevelPlay, BrickAdType.Banner);
//        }

//        public override void ShowBanner()
//        {
//            if(bannerAd != null)
//            {
//                bannerAd.ShowAd();
//            }

//            AdsManager.OnProviderAdDisplayed(BrickAdProvider.LevelPlay, BrickAdType.Banner);
//        }

//        private void BannerOnAdLoadedEvent(LevelPlayAdInfo info)
//        {
//            AdsManager.CallEventInMainThread(delegate
//            {
//                if (BrickMonetization.BrickVerboseLogging)
//                    Debug.Log("[AdsManager]: BannerOnAdLoadedEvent event received");

//                AdsManager.OnProviderAdLoaded(BrickAdProvider.LevelPlay, BrickAdType.Banner);
//            });
//        }

//        private void BannerOnAdDisplayedEvent(LevelPlayAdInfo info)
//        {
//            AdsManager.OnProviderAdDisplayed(BrickAdProvider.LevelPlay, BrickAdType.Banner);
//        }

//        /// <summary>
//        /// Retrieves the banner ID based on the platform
//        /// </summary>
//        public string GetBannerID()
//        {
//#if UNITY_EDITOR
//            return "unused";
//#elif UNITY_ANDROID
//            return adsSettings.BrickLevelPlayContainer.AndroidBannerID;
//#elif UNITY_IOS
//            return adsSettings.BrickLevelPlayContainer.IOSBannerID;
//#else
//            return "unexpected_platform";
//#endif
//        }
//        #endregion

//        public void OpenTestSuite()
//        {
//            LevelPlay.LaunchTestSuite();
//        }

//        public string GetAppKey()
//        {
//#if UNITY_EDITOR
//            return "unused";
//#elif UNITY_ANDROID
//            return adsSettings.BrickLevelPlayContainer.AndroidAppKey;
//#elif UNITY_IOS
//            return adsSettings.BrickLevelPlayContainer.IOSAppKey;
//#else
//            return "unexpected_platform";
//#endif
//        }
//    }
//#endif
//}