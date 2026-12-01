//using UnityEngine;
//using System.Collections.Generic;
//using System.Collections;

//namespace BrickFlow
//{
//    //[BrickStaticUnload]
//    //[BrickDefine("MODULE_ADMOB", "GoogleMobileAds.Api.MobileAds", "GoogleMobileAds.Unity.dll")]
//    //[BrickDefine("MODULE_UNITYADS", "UnityEngine.Advertisements.Advertisement", "Packages/com.unity.ads")]
//    //[BrickDefine("MODULE_LEVELPLAY", "Unity.Services.LevelPlay.LevelPlay", "Packages/com.unity.services.levelplay")]
//    public static class AdsManager
//    {
//        private const int INIT_ATTEMPTS_AMOUNT = 30;

//        private const double FORCED_AD_DISABLED_FOREVER = -1;
//        private const string FIRST_LAUNCH_PREFS = "FIRST_LAUNCH";

//        //private static AdProviderHandler[] AD_PROVIDERS;

//        private static bool isModuleInitialized;

//        private static BrickAdsSettings settings;
//        public static BrickAdsSettings Settings => settings;

//        private static double lastInterstitialTime;

//        //private static AdProviderHandler.AdvertisementCallback rewardedVideoCallback;
//        //private static AdProviderHandler.AdvertisementCallback interstitalCallback;

//        private static List<SimpleCallback> mainThreadEvents = new List<SimpleCallback>();

//        private static bool isFirstAdLoaded = false;
//        private static bool waitingForRewardVideoCallback;

//        private static bool isBannerActive = true;
//        public static bool IsBannerActive => isBannerActive;

//        private static Coroutine loadingCoroutine;
//        private static BrickTweenCase delayTweenCase;

//        //private static Dictionary<BrickAdProvider, AdProviderHandler> advertisingActiveModules = new Dictionary<BrickAdProvider, AdProviderHandler>();

//        private static float intFirstStartDelay;
//        private static float intStartDelay;
//        private static float intShowingDelay;

//        // Events
//        public static event SimpleCallback ForcedAdDisabled;

//        public static event AdsModuleCallback AdProviderInitialized;
//        public static event AdsEventsCallback AdLoaded;
//        public static event AdsEventsCallback AdDisplayed;
//        public static event AdsEventsCallback AdClosed;

//        public static AdsBoolCallback InterstitialConditions;

//        private static BrickAdSave save;

//        #region Initialize
//        public static void Init(BrickMonetizationSettings monetizationSettings)
//        {
//            if (isModuleInitialized)
//            {
//                Debug.LogWarning("[AdsManager]: Module already exists!");

//                return;
//            }

//            isModuleInitialized = true;
//            isFirstAdLoaded = false;

//            settings = monetizationSettings.BrickAdsSettings;

//            intFirstStartDelay = settings.InterstitialFirstStartDelay;
//            intStartDelay = settings.InterstitialStartDelay;
//            intShowingDelay = settings.InterstitialShowingDelay;

//            //BrickAdsRemoteConfigData remoteConfigData = BrickRemoteConfigController.TryGetConfig<BrickAdsRemoteConfigData>("ads");
//            //if (remoteConfigData != null)
//            //{
//            //    intFirstStartDelay = remoteConfigData.intFSDelay;
//            //    intStartDelay = remoteConfigData.intSDelay;
//            //    intShowingDelay = remoteConfigData.intDelay;

//            //    if (!remoteConfigData.useBanner)
//            //        settings.DisableBanner();
//            //}

//            save = BrickSaveController.GetSaveObject<BrickAdSave>("advertisement_forced_ad");

//            if (settings == null)
//            {
//                Debug.LogError("[AdsManager]: Settings don't exist!");

//                return;
//            }

//            //AD_PROVIDERS = GetProviders();

//            if (!PlayerPrefs.HasKey(FIRST_LAUNCH_PREFS))
//            {
//                lastInterstitialTime = Time.time + intFirstStartDelay;

//                PlayerPrefs.SetInt(FIRST_LAUNCH_PREFS, 1);
//            }
//            else
//            {
//                lastInterstitialTime = Time.time + intStartDelay;
//            }

//            // Check if ad-free period has expired and send analytics event only once
//            if (save.ForcedAdDisabledUntil != 0 && save.ForcedAdDisabledUntil != FORCED_AD_DISABLED_FOREVER && IsForcedAdEnabled())
//            {
//                BrickAnalyticsController.TrackEvent(BrickAnalyticsEventType.AdFreePeriodExpired);

//                save.ForcedAdDisabledUntil = 0;
//            }

//            BrickInitializer.GameObject.AddComponent<AdsManager.AdEventExecutor>();

//            advertisingActiveModules = new Dictionary<BrickAdProvider, AdProviderHandler>();
//            for (int i = 0; i < AD_PROVIDERS.Length; i++)
//            {
//                if (IsModuleEnabled(AD_PROVIDERS[i].ProviderType))
//                {
//                    AD_PROVIDERS[i].LinkSettings(BrickMonetization.Settings);

//                    advertisingActiveModules.Add(AD_PROVIDERS[i].ProviderType, AD_PROVIDERS[i]);
//                }
//            }

//            if (BrickMonetization.BrickVerboseLogging)
//            {
//                if (settings.BannerType != BrickAdProvider.Disable && !advertisingActiveModules.ContainsKey(settings.BannerType))
//                    Debug.LogWarning("[AdsManager]: Banner type (" + settings.BannerType + ") is selected, but isn't active!");

//                if (settings.InterstitialType != BrickAdProvider.Disable && !advertisingActiveModules.ContainsKey(settings.InterstitialType))
//                    Debug.LogWarning("[AdsManager]: Interstitial type (" + settings.InterstitialType + ") is selected, but isn't active!");

//                if (settings.RewardedVideoType != BrickAdProvider.Disable && !advertisingActiveModules.ContainsKey(settings.RewardedVideoType))
//                    Debug.LogWarning("[AdsManager]: Rewarded Video type (" + settings.RewardedVideoType + ") is selected, but isn't active!");
//            }

//            InitializeModules(settings.LoadAdsOnStart);
//        }

//        private static async void InitializeModules(bool loadAds)
//        {
//            // Loop through all the providers and initialize them asynchronously
//            foreach (AdProviderHandler providerHandler in advertisingActiveModules.Values)
//            {
//                Debug.Log($"[AdsManager]: {providerHandler.ProviderType} is trying to initialize!");

//                bool isInitialized = await providerHandler.InitAsync();

//                if (isInitialized)
//                {
//                    if (BrickMonetization.BrickVerboseLogging)
//                        Debug.Log($"[AdsManager]: {providerHandler.ProviderType} initialized successfully.");
//                }
//                else
//                {
//                    Debug.LogError($"[AdsManager]: {providerHandler.ProviderType} failed to initialize.");
//                }
//            }

//            if (loadAds)
//            {
//                TryToLoadFirstAds();
//            }
//        }
//        #endregion

//        private static void Update()
//        {
//            if (!isModuleInitialized)
//                return;

//            if (mainThreadEvents.Count > 0)
//            {
//                for (int i = 0; i < mainThreadEvents.Count; i++)
//                {
//                    mainThreadEvents[i]?.Invoke();
//                }

//                mainThreadEvents.Clear();
//            }
//        }

//        public static void TryToLoadFirstAds()
//        {
//            if (loadingCoroutine == null)
//            {
//                Debug.Log("[AdsManager]: Loading first ads..");

//                loadingCoroutine = BrickTween.InvokeCoroutine(TryToLoadAdsCoroutine());
//            }
//        }

//        private static IEnumerator TryToLoadAdsCoroutine()
//        {
//            int initAttemps = 0;

//            yield return new WaitForSeconds(1.0f);

//            while (!isFirstAdLoaded && initAttemps < INIT_ATTEMPTS_AMOUNT)
//            {
//                if (LoadFirstAds())
//                    break;

//                yield return new WaitForSeconds(1.0f * (initAttemps + 1));

//                initAttemps++;
//            }

//            if (BrickMonetization.BrickVerboseLogging)
//                Debug.Log("[AdsManager]: First ads have loaded!");
//        }

//        private static bool LoadFirstAds()
//        {
//            if (!isModuleInitialized)
//                return false;

//            if (isFirstAdLoaded)
//                return true;

//            bool isRewardedVideoModuleInititalized = AdsManager.IsModuleInititalized(AdsManager.Settings.RewardedVideoType);
//            bool isInterstitialModuleInitialized = AdsManager.IsModuleInititalized(AdsManager.Settings.InterstitialType);
//            bool isBannerModuleInitialized = AdsManager.IsModuleInititalized(AdsManager.Settings.BannerType);

//            bool isRewardedVideoActive = AdsManager.Settings.RewardedVideoType != BrickAdProvider.Disable;
//            bool isInterstitialActive = AdsManager.Settings.InterstitialType != BrickAdProvider.Disable;
//            bool isBannerActive = AdsManager.Settings.BannerType != BrickAdProvider.Disable;

//            if ((!isRewardedVideoActive || isRewardedVideoModuleInititalized) && (!isInterstitialActive || isInterstitialModuleInitialized) && (!isBannerActive || isBannerModuleInitialized))
//            {
//                if (isRewardedVideoActive)
//                    AdsManager.RequestRewardBasedVideo();

//                bool isForcedAdEnabled = AdsManager.IsForcedAdEnabled();
//                if (isInterstitialActive && isForcedAdEnabled)
//                    AdsManager.RequestInterstitial();

//                if (isBannerActive && isForcedAdEnabled)
//                    AdsManager.ShowBanner();

//                isFirstAdLoaded = true;

//                return true;
//            }

//            return false;
//        }

//        public static void CallEventInMainThread(SimpleCallback callback)
//        {
//            if (callback != null)
//            {
//                mainThreadEvents.Add(callback);
//            }
//        }

//        public static void ShowErrorMessage()
//        {
//            BrickSystemMessage.ShowMessage("Network error. Please try again later");
//        }

//        public static bool IsModuleEnabled(BrickAdProvider advertisingModule)
//        {
//            if (!BrickMonetization.IsActive || !isModuleInitialized)
//                return false;

//            if (advertisingModule == BrickAdProvider.Disable)
//                return false;

//            return (Settings.BannerType == advertisingModule || Settings.InterstitialType == advertisingModule || Settings.RewardedVideoType == advertisingModule);
//        }

//        public static AdProviderHandler GetAdProvider(BrickAdProvider adProvider)
//        {
//            if (advertisingActiveModules.ContainsKey(adProvider))
//            {
//                return advertisingActiveModules[adProvider];
//            }

//            return null;
//        }

//        public static bool IsModuleActive(BrickAdProvider advertisingModule)
//        {
//            return advertisingActiveModules.ContainsKey(advertisingModule);
//        }

//        public static bool IsModuleInititalized(BrickAdProvider advertisingModule)
//        {
//            if (advertisingActiveModules.ContainsKey(advertisingModule))
//            {
//                return advertisingActiveModules[advertisingModule].IsInitialized;
//            }

//            return false;
//        }

//        #region Interstitial
//        public static bool IsInterstitialLoaded()
//        {
//            if (!BrickMonetization.IsActive || !isModuleInitialized)
//            {
//                Debug.LogWarning("[IAP Manager]: Mobile monetization is disabled!");

//                return false;
//            }

//            BrickAdProvider advertisingModules = settings.InterstitialType;

//            if (!IsForcedAdEnabled() || !IsModuleActive(advertisingModules))
//                return false;

//            return advertisingActiveModules[advertisingModules].IsInterstitialLoaded();
//        }

//        public static void RequestInterstitial()
//        {
//            if (!BrickMonetization.IsActive || !isModuleInitialized)
//            {
//                Debug.LogWarning("[IAP Manager]: Mobile monetization is disabled!");

//                return;
//            }

//            BrickAdProvider advertisingModules = settings.InterstitialType;

//            if (!IsForcedAdEnabled() || !IsModuleActive(advertisingModules) || !advertisingActiveModules[advertisingModules].IsInitialized || advertisingActiveModules[advertisingModules].IsInterstitialLoaded())
//                return;

//            advertisingActiveModules[advertisingModules].RequestInterstitial();
//        }

//        public static void ShowInterstitial(AdProviderHandler.AdvertisementCallback callback, string analyticsEvent = "Default", bool ignoreConditions = false)
//        {
//            BrickAdProvider advertisingModules = settings.InterstitialType;

//            interstitalCallback = callback;
//            interstitalCallback += (result) =>
//            {
//                if (string.IsNullOrEmpty(analyticsEvent))
//                    analyticsEvent = "Default";

//                BrickAnalyticsController.OnInterstitialDisplayed(analyticsEvent);
//            };

//            if (!BrickMonetization.IsActive || !isModuleInitialized)
//            {
//                Debug.LogWarning("[IAP Manager]: Mobile monetization is disabled!");

//                ExecuteInterstitialCallback(false);

//                return;
//            }

//            if (!IsForcedAdEnabled() || !IsModuleActive(advertisingModules) || (!ignoreConditions && (!CheckInterstitialTime() || !CheckExtraInterstitialCondition())) || !advertisingActiveModules[advertisingModules].IsInitialized || !advertisingActiveModules[advertisingModules].IsInterstitialLoaded())
//            {
//                ExecuteInterstitialCallback(false);

//                return;
//            }

//            delayTweenCase.KillActive();

//            if (settings.LoadingAdDuration > 0)
//            {
//                BrickSystemMessage.ShowLoadingPanel();
//                BrickSystemMessage.ChangeLoadingMessage(settings.LoadingMessage);

//                delayTweenCase.KillActive();
//                delayTweenCase = BrickTween.DelayedCall(settings.LoadingAdDuration, () =>
//                {
//                    advertisingActiveModules[advertisingModules].ShowInterstitial(callback);

//                    BrickSystemMessage.HideLoadingPanel();
//                }, unscaledTime: true);
//            }
//            else
//            {
//                advertisingActiveModules[advertisingModules].ShowInterstitial(callback);
//            }
//        }

//        public static void ExecuteInterstitialCallback(bool result)
//        {
//            if (interstitalCallback != null)
//            {
//                CallEventInMainThread(() => interstitalCallback.Invoke(result));
//            }
//        }

//        public static void SetInterstitialDelayTime(float time)
//        {
//            lastInterstitialTime = Time.time + time;
//        }

//        public static void ResetInterstitialDelayTime()
//        {
//            lastInterstitialTime = Time.time + intShowingDelay;
//        }

//        private static bool CheckInterstitialTime()
//        {
//            if (BrickMonetization.BrickVerboseLogging)
//                Debug.Log("[AdsManager]: Interstitial Time: " + lastInterstitialTime + "; Time: " + Time.time);

//            return lastInterstitialTime < Time.time;
//        }

//        public static bool CheckExtraInterstitialCondition()
//        {
//            if (InterstitialConditions != null)
//            {
//                bool state = true;

//                System.Delegate[] listDelegates = InterstitialConditions.GetInvocationList();
//                for (int i = 0; i < listDelegates.Length; i++)
//                {
//                    if (!(bool)listDelegates[i].DynamicInvoke())
//                    {
//                        state = false;

//                        break;
//                    }
//                }

//                if (BrickMonetization.BrickVerboseLogging)
//                    Debug.Log("[AdsManager]: Extra condition interstitial state: " + state);

//                return state;
//            }

//            return true;
//        }
//        #endregion

//        #region Rewarded Video
//        public static bool IsRewardBasedVideoLoaded()
//        {
//            if (!BrickMonetization.IsActive || !isModuleInitialized)
//            {
//                Debug.LogWarning("[IAP Manager]: Mobile monetization is disabled!");

//                return false;
//            }

//            BrickAdProvider advertisingModule = settings.RewardedVideoType;

//            if (!IsModuleActive(advertisingModule) || !advertisingActiveModules[advertisingModule].IsInitialized)
//                return false;

//            return advertisingActiveModules[advertisingModule].IsRewardedVideoLoaded();
//        }

//        public static void RequestRewardBasedVideo()
//        {
//            if (!BrickMonetization.IsActive || !isModuleInitialized)
//            {
//                Debug.LogWarning("[IAP Manager]: Mobile monetization is disabled!");

//                return;
//            }

//            BrickAdProvider advertisingModule = settings.RewardedVideoType;

//            if (!IsModuleActive(advertisingModule) || !advertisingActiveModules[advertisingModule].IsInitialized || advertisingActiveModules[advertisingModule].IsRewardedVideoLoaded())
//                return;

//            advertisingActiveModules[advertisingModule].RequestRewardedVideo();
//        }

//        public static void ShowRewardBasedVideo(AdProviderHandler.AdvertisementCallback callback, string analyticsEvent = "Default", bool showErrorMessage = true)
//        {
//            rewardedVideoCallback = callback;
//            waitingForRewardVideoCallback = true;

//            if (!BrickMonetization.IsActive || !isModuleInitialized)
//            {
//                Debug.LogWarning("[IAP Manager]: Mobile monetization is disabled!");

//                ExecuteRewardVideoCallback(false);

//                return;
//            }

//            BrickAdProvider advertisingModule = settings.RewardedVideoType;

//            if (!IsModuleActive(advertisingModule) || !advertisingActiveModules[advertisingModule].IsInitialized || !advertisingActiveModules[advertisingModule].IsRewardedVideoLoaded())
//            {
//                ExecuteRewardVideoCallback(false);

//                if (showErrorMessage)
//                    ShowErrorMessage();

//                return;
//            }

//            if (string.IsNullOrEmpty(analyticsEvent))
//                analyticsEvent = "Default";

//            BrickAnalyticsController.OnRVClicked(analyticsEvent);

//            delayTweenCase.KillActive();

//            if (settings.LoadingAdDuration > 0)
//            {
//                BrickSystemMessage.ShowLoadingPanel();
//                BrickSystemMessage.ChangeLoadingMessage(settings.LoadingMessage);

//                delayTweenCase.KillActive();
//                delayTweenCase = BrickTween.DelayedCall(settings.LoadingAdDuration, () =>
//                {
//                    advertisingActiveModules[advertisingModule].ShowRewardedVideo(callback);

//                    BrickSystemMessage.HideLoadingPanel();
//                }, unscaledTime: true);
//            }
//            else
//            {
//                advertisingActiveModules[advertisingModule].ShowRewardedVideo(callback);
//            }
//        }

//        public static void ExecuteRewardVideoCallback(bool result)
//        {
//            if (rewardedVideoCallback != null && waitingForRewardVideoCallback)
//            {
//                CallEventInMainThread(() => rewardedVideoCallback.Invoke(result));

//                waitingForRewardVideoCallback = false;

//                if (BrickMonetization.BrickVerboseLogging)
//                {
//                    Debug.Log("[AdsManager]: BrickReward received: " + result);
//                }
//            }
//        }
//        #endregion

//        #region Banner
//        public static void ShowBanner()
//        {
//            AdsAdapter.showBanner();
//            //if (!BrickMonetization.IsActive || !isModuleInitialized)
//            //{
//            //    Debug.LogWarning("[AdsManager]: Mobile monetization is disabled!");

//            //    return;
//            //}

//            //if (!isBannerActive) return;

//            //BrickAdProvider advertisingModule = settings.BannerType;

//            //if (!IsForcedAdEnabled() || !IsModuleActive(advertisingModule) || !advertisingActiveModules[advertisingModule].IsInitialized)
//            //    return;

//            //advertisingActiveModules[advertisingModule].ShowBanner();
//        }

//        public static void DestroyBanner()
//        {
//            if (!BrickMonetization.IsActive || !isModuleInitialized)
//            {
//                Debug.LogWarning("[AdsManager]: Mobile monetization is disabled!");

//                return;
//            }

//            BrickAdProvider advertisingModule = settings.BannerType;

//            if (!IsModuleActive(advertisingModule) || !advertisingActiveModules[advertisingModule].IsInitialized)
//                return;

//            advertisingActiveModules[advertisingModule].DestroyBanner();
//        }

//        public static void HideBanner()
//        {
//            //if (!BrickMonetization.IsActive || !isModuleInitialized)
//            //{
//            //    Debug.LogWarning("[AdsManager]: Mobile monetization is disabled!");

//            //    return;
//            //}

//            AdsAdapter.hideBanner();
//            //BrickAdProvider advertisingModule = settings.BannerType;

//            //if (!IsModuleActive(advertisingModule) || !advertisingActiveModules[advertisingModule].IsInitialized)
//            //    return;

//            //advertisingActiveModules[advertisingModule].HideBanner();
//        }

//        public static void EnableBanner()
//        {
//            if (!BrickMonetization.IsActive || !isModuleInitialized)
//            {
//                Debug.LogWarning("[AdsManager]: Mobile monetization is disabled!");

//                return;
//            }

//            isBannerActive = true;

//            BrickNotchSaveArea.Refresh(true);

//            ShowBanner();
//        }

//        public static void DisableBanner()
//        {
//            if (!BrickMonetization.IsActive || !isModuleInitialized)
//            {
//                Debug.LogWarning("[AdsManager]: Mobile monetization is disabled!");

//                return;
//            }

//            isBannerActive = false;

//            BrickNotchSaveArea.Refresh(true);

//            HideBanner();
//        }
//        #endregion

//        #region Forced Ad
//        public static bool IsForcedAdEnabled()
//        {
//            if (save.ForcedAdDisabledUntil == FORCED_AD_DISABLED_FOREVER)
//                return false;

//            return BrickTimeUtils.GetCurrentUnixTimestamp() >= save.ForcedAdDisabledUntil;
//        }

//        public static void DisableForcedAdForever()
//        {
//            DisableForcedAdInternal(FORCED_AD_DISABLED_FOREVER);
//        }

//        public static void DisableForcedAd(int durationSeconds)
//        {
//            if (durationSeconds < 0)
//            {
//                Debug.LogWarning("[AdsManager]: Invalid duration for ad disable: " + durationSeconds);

//                return;
//            }

//            double targetTime = BrickTimeUtils.GetCurrentUnixTimestamp() + durationSeconds;
//            if (targetTime <= save.ForcedAdDisabledUntil)
//                return;

//            DisableForcedAdInternal(targetTime);
//        }

//        private static void DisableForcedAdInternal(double targetTime)
//        {
//            Debug.Log("[AdsManager]: Banners and interstitials are disabled!");

//            save.ForcedAdDisabledUntil = targetTime;

//            BrickSaveController.MarkAsSaveIsRequired();

//            BrickNotchSaveArea.Refresh(true);

//            ForcedAdDisabled?.Invoke();

//            DestroyBanner();
//        }
//        #endregion

//        public static void OnProviderInitialized(BrickAdProvider advertisingModule)
//        {
//            AdProviderInitialized?.Invoke(advertisingModule);
//        }

//        public static void OnProviderAdLoaded(BrickAdProvider advertisingModule, BrickAdType advertisingType)
//        {
//            AdLoaded?.Invoke(advertisingModule, advertisingType);
//        }

//        public static void OnProviderAdDisplayed(BrickAdProvider advertisingModule, BrickAdType advertisingType)
//        {
//            AdDisplayed?.Invoke(advertisingModule, advertisingType);

//            if (advertisingType == BrickAdType.Interstitial || advertisingType == BrickAdType.RewardedVideo)
//            {
//                ResetInterstitialDelayTime();
//            }
//        }

//        public static void OnProviderAdClosed(BrickAdProvider advertisingModule, BrickAdType advertisingType)
//        {
//            AdClosed?.Invoke(advertisingModule, advertisingType);

//            if (advertisingType == BrickAdType.Interstitial || advertisingType == BrickAdType.RewardedVideo)
//            {
//                ResetInterstitialDelayTime();
//            }
//        }

//        private static AdProviderHandler[] GetProviders()
//        {
//            return new AdProviderHandler[]
//            {
//                //new AdDummyHandler(BrickAdProvider.Dummy),

//#if MODULE_ADMOB
//                //new AdMobHandler(BrickAdProvider.AdMob), 
//#endif

//#if MODULE_UNITYADS
//                new BrickUnityAdsLegacyHandler(BrickAdProvider.UnityAdsLegacy), 
//#endif

//#if MODULE_LEVELPLAY
//                new LevelPlayHandler(BrickAdProvider.LevelPlay),
//#endif

//#if MODULE_APPLOVIN
//                new BrickApplovinHandler(BrickAdProvider.Applovin),
//#endif
//            };
//        }

//        private static void UnloadStatic()
//        {
//            isModuleInitialized = false;

//            settings = null;
//            lastInterstitialTime = 0;

//            rewardedVideoCallback = null;
//            interstitalCallback = null;

//            mainThreadEvents.Clear();

//            isFirstAdLoaded = false;
//            waitingForRewardVideoCallback = false;

//            isBannerActive = true;

//            loadingCoroutine = null;

//            advertisingActiveModules.Clear();

//            ForcedAdDisabled = null;

//            AdProviderInitialized = null;
//            AdLoaded = null;
//            AdDisplayed = null;
//            AdClosed = null;

//            InterstitialConditions = null;

//            save = null;

//            AD_PROVIDERS = null;
//        }

//        public delegate void AdsModuleCallback(BrickAdProvider advertisingModules);
//        public delegate void AdsEventsCallback(BrickAdProvider advertisingModules, BrickAdType advertisingType);
//        public delegate bool AdsBoolCallback();

//        private class AdEventExecutor : MonoBehaviour
//        {
//            private void Update()
//            {
//                AdsManager.Update();
//            }
//        }
//    }
//}

//// -----------------
//// Advertisement v1.4.2
//// -----------------

//// Changelog
//// v1.4.2
//// • Added EnableBanner, DisableBanner methods
//// v1.4.1
//// • Added ironSource (Unity LevelPlay) ad provider
//// v1.4
//// • Admob v9.0.0 support
//// • Better naming and code cleanup
//// • Ads callbacks replaced with simplified ones (AdLoaded, AdDisplayed, AdClosed)
//// • Removed ShowInterstitial, ShowRewardedVideo, ShowBanner methods with provider type parameter
//// • Added optional bool parameter to ShowInterstitial method. Allows to show interstitial even if conditions aren't met
//// v1.3
//// • Admob v8.1.0 support
//// • Removed IronSource provider
//// v1.2.1
//// • Some fixes in IronSourse provider
//// • Some fixes in Admob provider
//// • New interface in Admob provider
//// • Added Build Preprocessing for Admob 
//// v1.2
//// • Added IronSource provider
//// v1.1f3
//// • GDPR style rework
//// • Rewarded video error message
//// • Removed GDPR check in AdMob module
//// v1.1f2
//// • GDPR init bug fixed
//// v1.1
//// • Added first ad loader
//// • Moved IAP check to AdsManager script
//// v1.0
//// • Added documentation
//// v0.3
//// • Unity Ads fixed
//// v0.2
//// • Bug fix
//// v0.1
//// • Added basic version