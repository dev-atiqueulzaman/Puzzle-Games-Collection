using System;
using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    [Serializable]
    [BrickRegisterReward(typeof(BrickNoAdsRewardView))]
    public sealed class BrickNoAdsReward : BrickReward
    {
        private const int PREVIEW_SORTING_ORDER = 15;

        [SerializeField] bool disableAdsForever = true;
        public bool DisableAdsForever => disableAdsForever;

        [BrickHideIf("disableAdsForever")]
        [SerializeField] int disableSeconds = 0;
        public int DisableSeconds => disableSeconds;

        [Space]
        [SerializeField] bool disableOfferIfNoAdsPurchased;
        public bool DisableOfferIfNoAdsPurchased => disableOfferIfNoAdsPurchased;

        public BrickNoAdsReward() { }
        public BrickNoAdsReward(bool disableAdsForever, int disableSeconds = 0, bool disableOfferIfNoAdsPurchased = false)
        {
            this.disableAdsForever = disableAdsForever;
            this.disableSeconds = disableSeconds;
            this.disableOfferIfNoAdsPurchased = disableOfferIfNoAdsPurchased;
        }

        public override void ApplyReward()
        {
            if (disableAdsForever)
            {
                Debug.Log("++++++++++ Remove Ad purchased +++++++++++");
                AdsAdapter.hideBanner();
                AdsAdapter._remove_ads = true;
                PlayerPrefs.SetInt("no_ad", 1);
                PlayerPrefs.SetInt("RemoveAds", 1);
                Prefs.RemoveAds = true;
                //AdsManager.DisableForcedAdForever();
            }
            else
            {
                //AdsManager.DisableForcedAd(disableSeconds);
            }
        }

        public override List<BrickIRewardPreview> GetRewardPreviews()
        {
            string text = "";
            if (disableAdsForever)
            {
                text = "Ads Disabled";
            }
            else
            {
                int durationInMinutes = disableSeconds / 60;

                string durationFormat = "{mm}mins";
                if (durationInMinutes > 60)
                    durationFormat = "{hh}hrs"; 

                text = BrickTimeUtils.GetFormatedTime(durationInMinutes, durationFormat);
            }

            return new List<BrickIRewardPreview>()
            {
               // new BrickRewardPreview(AdsManager.Settings.NoAdsRewardSprite, text, PREVIEW_SORTING_ORDER)
            };
        }

        public override bool CheckDisableState()
        {
            if (disableOfferIfNoAdsPurchased)
                return AdsAdapter._remove_ads/*AdsManager.IsForcedAdEnabled()*/;

            return false;
        }
    }
}
