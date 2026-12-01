using TMPro;
using UnityEngine;

namespace BrickFlow
{
    public sealed class BrickNoAdsRewardView : BrickRewardView
    {
        [SerializeField] TextMeshProUGUI durationText;

        public BrickNoAdsRewardView() { }
        public BrickNoAdsRewardView(TextMeshProUGUI durationText)
        {
            this.durationText = durationText;
        }

        protected override void OnInitialized()
        {
            BrickNoAdsReward noAdsReward = (BrickNoAdsReward)reward;
            if (noAdsReward != null)
            {
                if(durationText != null)
                {
                    if (!noAdsReward.DisableAdsForever)
                    {
                        int durationInMinutes = noAdsReward.DisableSeconds / 60;

                        string durationFormat = "{mm}mins";
                        if (durationInMinutes > 60)
                            durationFormat = "{hh}hrs";

                        durationText.text = BrickTimeUtils.GetFormatedTime(durationInMinutes, durationFormat);
                    }
                    else
                    {
                        durationText.text = "Disable Ads";
                    }
                }
            }

            //AdsManager.ForcedAdDisabled += OnForcedAdDisabled;
        }

        public override void OnDestroy()
        {
            //AdsManager.ForcedAdDisabled -= OnForcedAdDisabled;
        }

        private void OnForcedAdDisabled()
        {
            MarkAsDirty();
        }

        public override void OnPurchased()
        {

        }
    }
}
