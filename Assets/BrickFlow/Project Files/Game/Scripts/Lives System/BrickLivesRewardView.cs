using TMPro;
using UnityEngine;

namespace BrickFlow
{
    public sealed class BrickLivesRewardView : BrickRewardView
    {
        [SerializeField] TextMeshProUGUI amountText;

        public BrickLivesRewardView() { }
        public BrickLivesRewardView(TextMeshProUGUI amountText)
        {
            this.amountText = amountText;
        }

        protected override void OnInitialized()
        {
            BrickLivesReward livesReward = (BrickLivesReward)reward;
            if (livesReward != null)
            {
                amountText.text = $"x{livesReward.LivesAmount}";
            }
        }

        public override void OnPurchased()
        {

        }
    }
}
