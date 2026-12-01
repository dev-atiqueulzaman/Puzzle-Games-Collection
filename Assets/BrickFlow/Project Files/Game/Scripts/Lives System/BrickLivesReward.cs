using System;
using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    [Serializable]
    [BrickRegisterReward(typeof(BrickLivesRewardView))]
    public sealed class BrickLivesReward : BrickReward
    {
        private const int PREVIEW_SORTING_ORDER = 0;

        [SerializeField] int livesAmount = 1;
        public int LivesAmount => livesAmount;

        public BrickLivesReward() { }
        public BrickLivesReward(int livesAmount)
        {
            this.livesAmount = livesAmount;
        }

        public override void ApplyReward()
        {
            BrickLivesSystem.AddLife(livesAmount, true);
        }

        public override List<BrickIRewardPreview> GetRewardPreviews()
        {
            return new List<BrickIRewardPreview>()
            {
                new BrickRewardPreview(BrickLivesSystem.Data.RewardPreviewSprite, $"+{livesAmount}", PREVIEW_SORTING_ORDER, BrickLivesSystem.Data.RewardPreviewPrefab)
            };
        }
    }
}
