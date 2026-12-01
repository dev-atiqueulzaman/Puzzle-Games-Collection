#pragma warning disable 0414

using UnityEngine;

namespace BrickFlow
{
    [HelpURL("https://www.notion.so/wmelongames/Advertisement-221053e32d4047bb880275027daba9f0?pvs=4")]
    public class BrickAdsSettings : ScriptableObject
    {
        [BrickBoxGroup("Advertisement", "Advertisement")]
        [SerializeField] BrickAdProvider bannerType = BrickAdProvider.Dummy;
        public BrickAdProvider BannerType => bannerType;

        [BrickBoxGroup("Advertisement")]
        [SerializeField] BrickAdProvider interstitialType = BrickAdProvider.Dummy;
        public BrickAdProvider InterstitialType => interstitialType;

        [BrickBoxGroup("Advertisement")]
        [SerializeField] BrickAdProvider rewardedVideoType = BrickAdProvider.Dummy;
        public BrickAdProvider RewardedVideoType => rewardedVideoType;

        [BrickBoxGroup("Settings", "Settings")]
        [SerializeField] bool loadAdsOnStart = true;
        public bool LoadAdsOnStart => loadAdsOnStart;

        [BrickBoxGroup("BrickReward", "BrickReward")]
        [SerializeField] Sprite noAdsRewardSprite;
        public Sprite NoAdsRewardSprite => noAdsRewardSprite;

        [Space]
        [BrickBoxGroup("Settings/Interstitial")]
        [Tooltip("Delay in seconds before interstitial appearings on first game launch.")]
        [SerializeField] float interstitialFirstStartDelay = 40f;
        public float InterstitialFirstStartDelay => interstitialFirstStartDelay;

        [BrickBoxGroup("Settings/Interstitial")]
        [Tooltip("Delay in seconds before interstitial appearings.")]
        [SerializeField] float interstitialStartDelay = 40f;
        public float InterstitialStartDelay => interstitialStartDelay;

        [BrickBoxGroup("Settings/Interstitial")]
        [Tooltip("Delay in seconds between interstitial appearings.")]
        [SerializeField] float interstitialShowingDelay = 30f;
        public float InterstitialShowingDelay => interstitialShowingDelay;

        [BrickBoxGroup("Settings/Delay")]
        [SerializeField] float loadingAdDuration = 0f;
        public float LoadingAdDuration => loadingAdDuration;

        [BrickBoxGroup("Settings/Delay")]
        [SerializeField] string loadingMessage = "Ad is loading..";
        public string LoadingMessage => loadingMessage;

        // Providers
        [SerializeField, BrickHide] BrickAdMobContainer adMobContainer;
        public BrickAdMobContainer BrickAdMobContainer => adMobContainer;

        [SerializeField, BrickHide] BrickUnityAdsLegacyContainer unityAdsContainer;
        public BrickUnityAdsLegacyContainer UnityAdsContainer => unityAdsContainer;

        [SerializeField, BrickHide] BrickLevelPlayContainer levelPlayContainer;
        public BrickLevelPlayContainer BrickLevelPlayContainer => levelPlayContainer;

        [SerializeField, BrickHide] BrickAdDummyContainer dummyContainer;
        public BrickAdDummyContainer DummyContainer => dummyContainer;

        [SerializeField, BrickHide] BrickApplovinContainer applovinContainer;
        public BrickApplovinContainer BrickApplovinContainer => applovinContainer;

        public bool IsDummyEnabled()
        {
            if (bannerType == BrickAdProvider.Dummy)
                return true;

            if (interstitialType == BrickAdProvider.Dummy)
                return true;

            if (rewardedVideoType == BrickAdProvider.Dummy)
                return true;

            return false;
        }

        public void DisableBanner()
        {
            bannerType = BrickAdProvider.Disable;
        }
    }
}