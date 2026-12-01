using System.Threading.Tasks;
using UnityEngine;

namespace BrickFlow
{
#if MODULE_APPLOVIN
    public class BrickApplovinHandler : AdProviderHandler
    {
        private bool isBannerLoaded = false;

        public BrickApplovinHandler(BrickAdProvider moduleType) : base(moduleType) { }

        protected override async Task<bool> InitProviderAsync()
        {
            TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();

            if (adsSettings.RewardedVideoType == BrickAdProvider.Applovin)
            {
                //Add AdInfo Rewarded Video Events
                MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += RewardedVideoOnAdOpenedEvent;

                MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += RewardedVideoOnAdClosedEvent;
                MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += RewardedVideoOnAdShowFailedEvent;
                MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += RewardedVideoOnAdRewardedEvent;
            }

            if (adsSettings.InterstitialType == BrickAdProvider.Applovin)
            {
                //Add AdInfo Interstitial Events
                MaxSdkCallbacks.Interstitial.OnAdLoadedEvent += InterstitialOnAdReadyEvent;
                MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent += InterstitialOnAdLoadFailed;
                MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent += InterstitialOnAdOpenedEvent;
                MaxSdkCallbacks.Interstitial.OnAdHiddenEvent += InterstitialOnAdClosedEvent;
                MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += InterstitialOnAdShowFailedEvent;
            }

            if (adsSettings.BannerType == BrickAdProvider.Applovin)
            {
                //Add AdInfo Banner Events
                MaxSdkCallbacks.Banner.OnAdLoadedEvent += BannerOnAdLoadedEvent;
            }

            MaxSdkCallbacks.OnSdkInitializedEvent += (MaxSdkBase.SdkConfiguration sdkConfiguration) =>
            {
                // Mark initialization as successful
                tcs.SetResult(true);
            };

            MaxSdk.InitializeSdk();

            return await tcs.Task;
        }

        #region RewardedAd callback handlers
        private void RewardedVideoOnAdOpenedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            AdsManager.CallEventInMainThread(delegate
            {
                if (BrickMonetization.BrickVerboseLogging)
                    Debug.Log("[AdsManager]: RewardedVideoOnAdOpenedEvent event received");

                AdsManager.OnProviderAdDisplayed(BrickAdProvider.Applovin, BrickAdType.RewardedVideo);
            });
        }

        private void RewardedVideoOnAdClosedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            AdsManager.CallEventInMainThread(delegate
            {
                AdsManager.ExecuteRewardVideoCallback(false);

                if (BrickMonetization.BrickVerboseLogging)
                    Debug.Log("[AdsManager]: RewardedVideoOnAdClosedEvent event received");

                AdsManager.OnProviderAdClosed(BrickAdProvider.Applovin, BrickAdType.RewardedVideo);

                AdsManager.RequestRewardBasedVideo();
            });
        }

        private void RewardedVideoOnAdRewardedEvent(string adUnitId, MaxSdk.BrickReward reward, MaxSdkBase.AdInfo adInfo)
        {
            AdsManager.CallEventInMainThread(delegate
            {
                AdsManager.ExecuteRewardVideoCallback(true);

                if (BrickMonetization.BrickVerboseLogging)
                    Debug.Log("[AdsManager]: RewardedVideoOnAdRewardedEvent event received");

                AdsManager.ResetInterstitialDelayTime();
                AdsManager.RequestRewardBasedVideo();
            });
        }

        private void RewardedVideoOnAdShowFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
        {
            AdsManager.CallEventInMainThread(delegate
            {
                AdsManager.ExecuteRewardVideoCallback(false);

                if (BrickMonetization.BrickVerboseLogging)
                    Debug.Log("[AdsManager]: RewardedVideoOnAdShowFailedEvent event received with message: " + errorInfo);

                rewardedRetryAttempt++;
                float retryDelay = Mathf.Pow(2, rewardedRetryAttempt);

                Tween.DelayedCall(rewardedRetryAttempt, () => AdsManager.RequestRewardBasedVideo(), true, BrickUpdateMethod.Update);
            });
        }
        #endregion

        #region Interstitial callback handlers
        private void InterstitialOnAdReadyEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            AdsManager.CallEventInMainThread(delegate
            {
                if (BrickMonetization.BrickVerboseLogging)
                    Debug.Log("[AdsManager]: Interstitial ad loaded");

                interstitialRetryAttempt = RETRY_ATTEMPT_DEFAULT_VALUE;

                AdsManager.OnProviderAdLoaded(BrickAdProvider.Applovin, BrickAdType.Interstitial);
            });
        }

        private void InterstitialOnAdLoadFailed(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
        {
            AdsManager.CallEventInMainThread(delegate
            {
                if (BrickMonetization.BrickVerboseLogging)
                    Debug.Log("[AdsManager]: Interstitial ad failed to load an ad with error: " + errorInfo);

                interstitialRetryAttempt++;
                float retryDelay = Mathf.Pow(2, interstitialRetryAttempt);

                Tween.DelayedCall(interstitialRetryAttempt, () => AdsManager.RequestInterstitial(), true, BrickUpdateMethod.Update);
            });
        }

        private void InterstitialOnAdOpenedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            AdsManager.CallEventInMainThread(delegate
            {
                if (BrickMonetization.BrickVerboseLogging)
                    Debug.Log("[AdsManager]: InterstitialOnAdOpenedEvent event received");

                AdsManager.OnProviderAdDisplayed(BrickAdProvider.Applovin, BrickAdType.Interstitial);
            });
        }

        private void InterstitialOnAdShowFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
        {
            AdsManager.CallEventInMainThread(delegate
            {
                if (BrickMonetization.BrickVerboseLogging)
                    Debug.Log("[AdsManager]: Interstitial ad failed to load an ad with error: " + errorInfo);

                interstitialRetryAttempt++;
                float retryDelay = Mathf.Pow(2, interstitialRetryAttempt);

                Tween.DelayedCall(interstitialRetryAttempt, () => AdsManager.RequestInterstitial(), true, BrickUpdateMethod.Update);
            });
        }

        private void InterstitialOnAdClosedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            AdsManager.CallEventInMainThread(delegate
            {
                if (BrickMonetization.BrickVerboseLogging)
                    Debug.Log("[AdsManager]: InterstitialOnAdClosedEvent event received");

                AdsManager.OnProviderAdClosed(BrickAdProvider.Applovin, BrickAdType.Interstitial);

                AdsManager.ExecuteInterstitialCallback(true);

                AdsManager.ResetInterstitialDelayTime();
                AdsManager.RequestInterstitial();
            });
        }
        #endregion

        #region Banner callback handlers
        private void BannerOnAdLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            AdsManager.CallEventInMainThread(delegate
            {
                if (BrickMonetization.BrickVerboseLogging)
                    Debug.Log("[AdsManager]: BannerOnAdLoadedEvent event received");

                AdsManager.OnProviderAdLoaded(BrickAdProvider.Applovin, BrickAdType.Banner);
            });
        }
        #endregion

        public override void DestroyBanner()
        {
            MaxSdk.DestroyBanner(GetBannerID());

            isBannerLoaded = false;

            AdsManager.OnProviderAdClosed(BrickAdProvider.Applovin, BrickAdType.Banner);
        }

        public override void HideBanner()
        {
            if (isBannerLoaded)
                MaxSdk.HideBanner(GetBannerID());

            AdsManager.OnProviderAdClosed(BrickAdProvider.Applovin, BrickAdType.Banner);
        }

        public override void ShowBanner()
        {
            if (!isBannerLoaded)
            {
                MaxSdk.CreateBanner(GetBannerID(), new MaxSdkBase.AdViewConfiguration((MaxSdkBase.AdViewPosition)adsSettings.BrickApplovinContainer.BrickBannerPosition));

                // Set background or background color for banners to be fully functional
                MaxSdk.SetBannerBackgroundColor(GetBannerID(), Color.white);

                isBannerLoaded = true;
            }
            else
            {
                MaxSdk.ShowBanner(GetBannerID());

            }

            AdsManager.OnProviderAdDisplayed(BrickAdProvider.Applovin, BrickAdType.Banner);
        }

        public override void RequestInterstitial()
        {
            MaxSdk.LoadInterstitial(GetInterstitialID());
        }

        public override void ShowInterstitial(AdvertisementCallback callback)
        {
            MaxSdk.ShowInterstitial(GetInterstitialID());
        }

        public override void RequestRewardedVideo()
        {
            MaxSdk.LoadRewardedAd(GetRewardedVideoID());
        }

        public override void ShowRewardedVideo(AdvertisementCallback callback)
        {
            MaxSdk.ShowRewardedAd(GetRewardedVideoID());
        }

        public override bool IsInterstitialLoaded()
        {
            return MaxSdk.IsInterstitialReady(GetInterstitialID());
        }

        public override bool IsRewardedVideoLoaded()
        {
            return MaxSdk.IsRewardedAdReady(GetRewardedVideoID());
        }

        public string GetBannerID()
        {
#if UNITY_ANDROID
            return adsSettings.BrickApplovinContainer.AndroidBannerID;
#elif UNITY_IOS
            return adsSettings.BrickApplovinContainer.IOSBannerID;
#else
            return string.Empty;
#endif
        }

        public string GetInterstitialID()
        {
#if UNITY_ANDROID
            return adsSettings.BrickApplovinContainer.AndroidInterstitialID;
#elif UNITY_IOS
            return adsSettings.BrickApplovinContainer.IOSInterstitialID;
#else
            return string.Empty;
#endif
        }

        public string GetRewardedVideoID()
        {
#if UNITY_ANDROID
            return adsSettings.BrickApplovinContainer.AndroidRewardedVideoID;
#elif UNITY_IOS
            return adsSettings.BrickApplovinContainer.IOSRewardedVideoID;
#else
            return string.Empty;
#endif
        }
    }
#endif
}