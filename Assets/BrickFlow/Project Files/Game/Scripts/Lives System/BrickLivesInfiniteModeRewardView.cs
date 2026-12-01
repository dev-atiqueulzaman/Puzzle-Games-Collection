using TMPro;
using UnityEngine;

namespace BrickFlow
{
    public sealed class BrickLivesInfiniteModeRewardView : BrickRewardView
    {
        [SerializeField] TextMeshProUGUI durationText;
        [SerializeField] string durationFormat = "{hh}hrs";

        public BrickLivesInfiniteModeRewardView() { }
        public BrickLivesInfiniteModeRewardView(TextMeshProUGUI durationText, string durationFormat = "{hh}hrs")
        {
            this.durationText = durationText;
            this.durationFormat = durationFormat;
        }

        protected override void OnInitialized()
        {
            BrickLivesInfiniteModeReward livesReward = (BrickLivesInfiniteModeReward)reward;
            if (livesReward != null)
            {
                if (durationText != null)
                {
                    durationText.text = BrickTimeUtils.GetFormatedTime(livesReward.DurationInMinutes, durationFormat);
                }
            }
        }

        public override void OnPurchased()
        {

        }
    }
}
