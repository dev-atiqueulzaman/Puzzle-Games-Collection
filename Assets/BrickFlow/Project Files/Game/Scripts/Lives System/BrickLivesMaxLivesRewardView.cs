using TMPro;
using UnityEngine;

namespace BrickFlow
{
    public sealed class BrickLivesMaxLivesRewardView : BrickRewardView
    {
        [SerializeField] TextMeshProUGUI maxLivesText;
        [SerializeField] string textFormat = "{0}";

        public BrickLivesMaxLivesRewardView() { }
        public BrickLivesMaxLivesRewardView(TextMeshProUGUI maxLivesText)
        {
            this.maxLivesText = maxLivesText;
        }

        protected override void OnInitialized()
        {
            BrickLivesMaxLivesReward livesReward = (BrickLivesMaxLivesReward)reward;
            if (livesReward != null)
            {
                maxLivesText.text = string.Format(textFormat, livesReward.MaxLivesAmount);
            }
        }

        public override void OnPurchased()
        {

        }
    }
}
