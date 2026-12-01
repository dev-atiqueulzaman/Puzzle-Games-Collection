using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    [BrickDefine("MODULE_APPLOVIN", "MaxSdk")]
    public class BrickApplovinContainer
    {
        //Banned ID
        [Header("Banner ID")]
        [SerializeField] string androidBannerID = "banner";
        public string AndroidBannerID => androidBannerID;
        [SerializeField] string iOSBannerID = "banner";
        public string IOSBannerID => iOSBannerID;

        //Interstitial ID
        [Header("Interstitial ID")]
        [SerializeField] string androidInterstitialID = "video";
        public string AndroidInterstitialID => androidInterstitialID;
        [SerializeField] string iOSInterstitialID = "video";
        public string IOSInterstitialID => iOSInterstitialID;

        //Rewarder Video ID
        [Header("Rewarded Video ID")]
        [SerializeField] string androidRewardedVideoID = "rewardedVideo";
        public string AndroidRewardedVideoID => androidRewardedVideoID;
        [SerializeField] string iOSRewardedVideoID = "rewardedVideo";
        public string IOSRewardedVideoID => iOSRewardedVideoID;

        [Space]
        [SerializeField] BannerPositionAL bannerPosition;
        public BannerPositionAL BrickBannerPosition => bannerPosition;

        public enum BannerPositionAL
        {
            TopLeft,
            TopCenter,
            TopRight,
            Centered,
            CenterLeft,
            CenterRight,
            BottomLeft,
            BottomCenter,
            BottomRight
        }
    }
}