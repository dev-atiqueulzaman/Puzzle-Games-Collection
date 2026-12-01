#pragma warning disable 0414

using System.Threading.Tasks;
using UnityEngine;

#if MODULE_UNITYADS
using UnityEngine.Advertisements;
#endif

namespace BrickFlow
{
#if MODULE_UNITYADS
    /// <summary>
    /// Handles Unity Ads integration for legacy Unity Ads implementation. 
    /// Manages initialization, ad loading, and display logic for banner, interstitial, and rewarded video ads.
    /// </summary>
    public class BrickUnityAdsLegacyHandler : AdProviderHandler
    {
        private const int INIT_CHECK_MAX_ATTEMPT_AMOUNT = 5;

        private static string placementBannerID;
        private static string placementInterstitialID;
        private static string placementRewardedVideoID;
        private static string appId;

        private BannerLoadOptions bannerLoadOptions;

        private bool interstitialIsLoaded;
        private bool rewardVideoIsLoaded;
        private bool isBannerLoaded;

        private int initializationAttemptCount = 0;

        private UnityAdvertismentListener unityAdvertisment;

        /// <summary>
        /// Constructor that initializes the handler with the specified ad provider type.
        /// </summary>
        public BrickUnityAdsLegacyHandler(BrickAdProvider moduleType) : base(moduleType) { }

        /// <summary>
        /// Asynchronously initializes Unity Ads. 
        /// Ensures GDPR compliance by setting meta-data for user consent. 
        /// </summary>
        protected override async Task<bool> InitProviderAsync()
        {
            TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();

            if (!Advertisement.isSupported)
            {
                Debug.LogError("[AdsManager]: Unity Ads Legacy isn't supported!");

                tcs.SetResult(false);

                return await tcs.Task;
            }

            if (IsInitialized)
            {
                Debug.LogError("[AdsManager]: Unity Ads Legacy is already initialized!");

                tcs.SetResult(true);

                return await tcs.Task;
            }

            placementBannerID = GetBannerID();
            placementInterstitialID = GetInterstitialID();
            placementRewardedVideoID = GetRewardedVideoID();
            appId = GetUnityAdsAppID();

            bannerLoadOptions = new BannerLoadOptions
            {
                loadCallback = OnBannerLoaded,
                errorCallback = OnBannerLoadedError
            };

            InitGDPR();

            unityAdvertisment = BrickInitializer.GameObject.AddComponent<UnityAdvertismentListener>();
            unityAdvertisment.Init(adsSettings, this, tcs);

            Advertisement.Initialize(appId, BrickMonetization.DebugMode, unityAdvertisment);

            if (BrickMonetization.BrickVerboseLogging)
            {
                Debug.Log("[AdsManager]: Unity Ads is supported: " + Advertisement.isSupported);
                Debug.Log("[AdsManager]: Unity Ads version: " + Advertisement.version);
            }

            return await tcs.Task;
        }

        private void OnBannerLoadedError(string message)
        {
            isBannerLoaded = false;
        }

        private void OnBannerLoaded()
        {
            isBannerLoaded = true;

            Advertisement.Banner.Show(placementBannerID);
        }

        /// <summary>
        /// Destroys the currently loaded banner ad by hiding it permanently.
        /// </summary>
        public override void DestroyBanner()
        {
            Advertisement.Banner.Hide(true);
        }

        /// <summary>
        /// Hides the currently loaded banner ad without destroying it.
        /// </summary>
        public override void HideBanner()
        {
            Advertisement.Banner.Hide(false);
        }

        /// <summary>
        /// Requests an interstitial ad from Unity Ads.
        /// </summary>
        public override void RequestInterstitial()
        {
            Advertisement.Load(placementInterstitialID, unityAdvertisment);
        }

        /// <summary>
        /// Requests a rewarded video ad from Unity Ads.
        /// </summary>
        public override void RequestRewardedVideo()
        {
            Advertisement.Load(placementRewardedVideoID, unityAdvertisment);
        }

        /// <summary>
        /// Displays the banner ad.
        /// </summary>
        public override void ShowBanner()
        {
            Advertisement.Banner.SetPosition((UnityEngine.Advertisements.BrickBannerPosition)adsSettings.UnityAdsContainer.BrickBannerPosition);

            if (!isBannerLoaded)
            {
                Advertisement.Banner.Load(placementBannerID, bannerLoadOptions);
            }
            else
            {
                Advertisement.Banner.Show(placementBannerID);
            }
        }

        /// <summary>
        /// Displays an interstitial ad. Invokes the provided callback after the ad finishes.
        /// </summary>
        /// <param name="callback">Callback to execute after the interstitial ad is shown.</param>
        public override void ShowInterstitial(AdvertisementCallback callback)
        {
            Advertisement.Show(placementInterstitialID, unityAdvertisment);
        }

        /// <summary>
        /// Displays a rewarded video ad. Invokes the provided callback after the ad finishes.
        /// </summary>
        /// <param name="callback">Callback to execute after the rewarded video ad is shown.</param>
        public override void ShowRewardedVideo(AdvertisementCallback callback)
        {
            Advertisement.Show(placementRewardedVideoID, unityAdvertisment);
        }

        /// <summary>
        /// Checks if an interstitial ad is loaded and ready to be shown.
        /// </summary>
        /// <returns>True if an interstitial ad is loaded; otherwise, false.</returns>
        public override bool IsInterstitialLoaded()
        {
            return interstitialIsLoaded;
        }

        /// <summary>
        /// Checks if a rewarded video ad is loaded and ready to be shown.
        /// </summary>
        /// <returns>True if a rewarded video ad is loaded; otherwise, false.</returns>
        public override bool IsRewardedVideoLoaded()
        {
            return rewardVideoIsLoaded;
        }

        /// <summary>
        /// Retrieves the Unity Ads App ID based on the platform (Android or iOS).
        /// </summary>
        /// <returns>The Unity Ads App ID for the platform, or an empty string if the platform is unsupported.</returns>
        public string GetUnityAdsAppID()
        {
#if UNITY_ANDROID
            return adsSettings.UnityAdsContainer.AndroidAppID;
#elif UNITY_IOS
            return adsSettings.UnityAdsContainer.IOSAppID;
#else
            return string.Empty;
#endif
        }

        /// <summary>
        /// Initializes GDPR compliance for Unity Ads by setting user consent via MetaData.
        /// </summary>
        private void InitGDPR()
        {
            string gdprState = BrickConsentData.IsConsentGiven ? "true" : "false";

            MetaData gdprMetaData = new MetaData("gdpr");
            gdprMetaData.Set("consent", gdprState);

            Advertisement.SetMetaData(gdprMetaData);
        }

        /// <summary>
        /// Retrieves the banner placement ID based on the platform.
        /// </summary>
        /// <returns>The banner placement ID, or an empty string if the platform is unsupported.</returns>
        public string GetBannerID()
        {
#if UNITY_ANDROID
            return adsSettings.UnityAdsContainer.AndroidBannerID;
#elif UNITY_IOS
            return adsSettings.UnityAdsContainer.IOSBannerID;
#else
            return string.Empty;
#endif
        }

        /// <summary>
        /// Retrieves the interstitial placement ID based on the platform.
        /// </summary>
        /// <returns>The interstitial placement ID, or an empty string if the platform is unsupported.</returns>
        public string GetInterstitialID()
        {
#if UNITY_ANDROID
            return adsSettings.UnityAdsContainer.AndroidInterstitialID;
#elif UNITY_IOS
            return adsSettings.UnityAdsContainer.IOSInterstitialID;
#else
            return string.Empty;
#endif
        }

        /// <summary>
        /// Retrieves the rewarded video placement ID based on the platform.
        /// </summary>
        /// <returns>The rewarded video placement ID, or an empty string if the platform is unsupported.</returns>
        public string GetRewardedVideoID()
        {
#if UNITY_ANDROID
            return adsSettings.UnityAdsContainer.AndroidRewardedVideoID;
#elif UNITY_IOS
            return adsSettings.UnityAdsContainer.IOSRewardedVideoID;
#else
            return string.Empty;
#endif
        }

        /// <summary>
        /// Handles Unity Ads events for loading, showing, and initialization.
        /// Implements necessary listeners for Unity Ads lifecycle.
        /// </summary>
        private class UnityAdvertismentListener : MonoBehaviour, IUnityAdsLoadListener, IUnityAdsShowListener, IUnityAdsInitializationListener
        {
            private BrickUnityAdsLegacyHandler adsHandler;
            private BrickAdsSettings adsSettings;
            private TaskCompletionSource<bool> initTask;

            /// <summary>
            /// Initializes the UnityAds listener with necessary settings.
            /// </summary>
            public void Init(BrickAdsSettings adsSettings, BrickUnityAdsLegacyHandler adsHandler, TaskCompletionSource<bool> initTask)
            {
                this.adsSettings = adsSettings;
                this.adsHandler = adsHandler;
                this.initTask = initTask;
            }

            /// <summary>
            /// Called when Unity Ads initialization is complete.
            /// </summary>
            public void OnInitializationComplete()
            {
                initTask.SetResult(true);
            }

            /// <summary>
            /// Called when Unity Ads initialization fails.
            /// Retries initialization up to the defined max attempt limit.
            /// </summary>
            public void OnInitializationFailed(UnityAdsInitializationError error, string message)
            {
                adsHandler.initializationAttemptCount++;

                if (BrickMonetization.BrickVerboseLogging)
                    Debug.Log("[AdsManager]: OnInitializationFailed event error:" + error.ToString() + " message: " + message);

                if (adsHandler.initializationAttemptCount <= INIT_CHECK_MAX_ATTEMPT_AMOUNT)
                {
                    Advertisement.Initialize(appId, BrickMonetization.DebugMode, this);
                }
                else
                {
                    if (BrickMonetization.BrickVerboseLogging)
                        Debug.Log("[AdsManager]: OnInitializationFailed in every attempt");

                    initTask.SetResult(false);
                }
            }

            /// <summary>
            /// Called when an ad is successfully loaded.
            /// </summary>
            public void OnUnityAdsAdLoaded(string placementId)
            {
                if (placementId.Equals(placementBannerID))
                {
                    Advertisement.Banner.Show(placementBannerID);

                    if (BrickMonetization.BrickVerboseLogging)
                        Debug.Log("[AdsManager]: OnUnityAdsAdLoaded - banner loaded");
                }
                else if (placementId.Equals(placementInterstitialID))
                {
                    adsHandler.interstitialIsLoaded = true;

                    if (BrickMonetization.BrickVerboseLogging)
                        Debug.Log("[AdsManager]: OnUnityAdsAdLoaded - interstitial loaded");
                }
                else if (placementId.Equals(placementRewardedVideoID))
                {
                    adsHandler.rewardVideoIsLoaded = true;

                    if (BrickMonetization.BrickVerboseLogging)
                        Debug.Log("[AdsManager]: OnUnityAdsAdLoaded - rewardVideo loaded");
                }
            }

            /// <summary>
            /// Called when Unity Ads encounters an error.
            /// </summary>
            public void OnUnityAdsDidError(string message)
            {
                if (BrickMonetization.BrickVerboseLogging)
                    Debug.Log("[AdsManager]: OnUnityAdsDidError - " + message);
            }

            /// <summary>
            /// Called when an ad finishes displaying.
            /// Handles callbacks based on ad type (Interstitial or Rewarded).
            /// </summary>
            public void OnUnityAdsDidFinish(string placementId, ShowResult showResult)
            {
                if (placementId == placementInterstitialID)
                {
                    AdsManager.OnProviderAdClosed(BrickAdProvider.UnityAdsLegacy, BrickAdType.Interstitial);

                    AdsManager.ExecuteInterstitialCallback(showResult == ShowResult.Finished);

                    AdsManager.ResetInterstitialDelayTime();
                }
                else if (placementId == placementRewardedVideoID)
                {
                    bool state = showResult == ShowResult.Finished;

                    // BrickReward the player
                    AdsManager.ExecuteRewardVideoCallback(state);

                    AdsManager.OnProviderAdClosed(BrickAdProvider.UnityAdsLegacy, BrickAdType.RewardedVideo);

                    AdsManager.ResetInterstitialDelayTime();
                }

                if (BrickMonetization.BrickVerboseLogging)
                    Debug.Log("[AdsManager]: OnUnityAdsDidFinish - " + placementId + ". Result - " + showResult);
            }

            /// <summary>
            /// Called when an ad starts being displayed.
            /// </summary>
            public void OnUnityAdsDidStart(string placementId)
            {
                if (placementId == placementInterstitialID)
                {
                    AdsManager.OnProviderAdDisplayed(BrickAdProvider.UnityAdsLegacy, BrickAdType.Interstitial);
                }
                else if (placementId == placementRewardedVideoID)
                {
                    AdsManager.OnProviderAdDisplayed(BrickAdProvider.UnityAdsLegacy, BrickAdType.RewardedVideo);
                }

                if (BrickMonetization.BrickVerboseLogging)
                    Debug.Log("[AdsManager]: OnUnityAdsDidStart - " + placementId);
            }

            /// <summary>
            /// Called when an ad fails to load.
            /// </summary>
            public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
            {
                if (placementId == placementInterstitialID)
                {
                    adsHandler.interstitialIsLoaded = false;
                }
                else if (placementId == placementRewardedVideoID)
                {
                    adsHandler.rewardVideoIsLoaded = false;
                }

                if (BrickMonetization.BrickVerboseLogging)
                    Debug.Log("[AdsManager]: OnUnityAdsFailedToLoad - " + placementId + ". Error - " + error + " .Message: " + message);
            }

            /// <summary>
            /// Called when Unity Ads is ready to show an ad.
            /// </summary>
            public void OnUnityAdsReady(string placementId)
            {
                if (placementId == placementBannerID)
                {
                    AdsManager.OnProviderAdLoaded(BrickAdProvider.UnityAdsLegacy, BrickAdType.Banner);
                }
                else if (placementId == placementInterstitialID)
                {
                    AdsManager.OnProviderAdLoaded(BrickAdProvider.UnityAdsLegacy, BrickAdType.Interstitial);
                }
                else if (placementId == placementRewardedVideoID)
                {
                    AdsManager.OnProviderAdLoaded(BrickAdProvider.UnityAdsLegacy, BrickAdType.RewardedVideo);
                }

                if (BrickMonetization.BrickVerboseLogging)
                    Debug.Log("[AdsManager]: OnUnityAdsReady - " + placementId);
            }

            /// <summary>
            /// Called when the ad is clicked.
            /// </summary>
            public void OnUnityAdsShowClick(string placementId)
            {
                if (BrickMonetization.BrickVerboseLogging)
                    Debug.Log("[AdsManager]: OnUnityAdsFailedToLoad - " + placementId);
            }

            /// <summary>
            /// Called when an ad is shown completely.
            /// Responsible for resetting load flags and requesting new ads after completion.
            /// </summary>
            public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
            {
                if (placementId == placementInterstitialID)
                {
                    adsHandler.interstitialIsLoaded = false;

                    AdsManager.OnProviderAdClosed(BrickAdProvider.UnityAdsLegacy, BrickAdType.Interstitial);

                    AdsManager.ExecuteInterstitialCallback(showCompletionState == UnityAdsShowCompletionState.COMPLETED);

                    AdsManager.ResetInterstitialDelayTime();

                    AdsManager.RequestInterstitial();
                }
                else if (placementId == placementRewardedVideoID)
                {
                    adsHandler.rewardVideoIsLoaded = false;

                    bool state = showCompletionState == UnityAdsShowCompletionState.COMPLETED;

                    // BrickReward the player
                    AdsManager.ExecuteRewardVideoCallback(state);

                    AdsManager.OnProviderAdClosed(BrickAdProvider.UnityAdsLegacy, BrickAdType.RewardedVideo);

                    AdsManager.ResetInterstitialDelayTime();

                    AdsManager.RequestRewardBasedVideo();
                }

                if (BrickMonetization.BrickVerboseLogging)
                    Debug.Log("[AdsManager]: OnUnityAdsDidFinish - " + placementId + ". Result - " + showCompletionState);
            }

            /// <summary>
            /// Called when there is an error in showing the ad.
            /// If the ad is not ready, requests a new ad.
            /// </summary>
            public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
            {
                if (BrickMonetization.BrickVerboseLogging)
                    Debug.Log("[AdsManager]: OnUnityAdsShowFailure - " + placementId + " - " + message);

                if (error == UnityAdsShowError.NOT_READY)
                {
                    if (placementId == placementInterstitialID)
                    {
                        AdsManager.RequestInterstitial();
                    }
                    else if (placementId == placementRewardedVideoID)
                    {
                        AdsManager.RequestRewardBasedVideo();
                    }
                }
            }

            /// <summary>
            /// Called when an ad starts showing.
            /// </summary>
            public void OnUnityAdsShowStart(string placementId)
            {
                if (placementId == placementInterstitialID)
                {
                    AdsManager.OnProviderAdLoaded(BrickAdProvider.UnityAdsLegacy, BrickAdType.Interstitial);
                }
                else if (placementId == placementRewardedVideoID)
                {
                    AdsManager.OnProviderAdLoaded(BrickAdProvider.UnityAdsLegacy, BrickAdType.RewardedVideo);
                }

                if (BrickMonetization.BrickVerboseLogging)
                    Debug.Log("[AdsManager]: OnUnityAdsShowStart - " + placementId);
            }
        }
    }
#endif
}
