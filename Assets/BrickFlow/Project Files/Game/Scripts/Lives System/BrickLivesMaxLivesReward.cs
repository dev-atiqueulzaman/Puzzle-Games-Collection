using System;
using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    [Serializable]
    [BrickRegisterReward(typeof(BrickLivesRewardView))]
    public sealed class BrickLivesMaxLivesReward : BrickReward
    {
        private const int PREVIEW_SORTING_ORDER = 0;

        [SerializeField] int maxLivesAmount = 5;
        public int MaxLivesAmount => maxLivesAmount;

        public BrickLivesMaxLivesReward() { }
        public BrickLivesMaxLivesReward(int maxLivesAmount)
        {
            this.maxLivesAmount = maxLivesAmount;
        }

        public override void ApplyReward()
        {
            BrickLivesSystem.OverrideMaxLivesCount(maxLivesAmount);
        }

        public override List<BrickIRewardPreview> GetRewardPreviews()
        {
            return new List<BrickIRewardPreview>()
            {
                new BrickRewardPreview(BrickLivesSystem.Data.RewardPreviewSprite, maxLivesAmount.ToString(), PREVIEW_SORTING_ORDER, BrickLivesSystem.Data.RewardMaxLivesPreviewPrefab)
            };
        }
    }
}
