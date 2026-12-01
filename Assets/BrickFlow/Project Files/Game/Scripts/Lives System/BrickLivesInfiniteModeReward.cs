using System;
using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    [Serializable]
    [BrickRegisterReward(typeof(BrickLivesInfiniteModeRewardView))]
    public sealed class BrickLivesInfiniteModeReward : BrickReward
    {
        private const int PREVIEW_SORTING_ORDER = 0;

        [SerializeField] float durationInMinutes = 60;
        public float DurationInMinutes => durationInMinutes;

        public BrickLivesInfiniteModeReward() { }
        public BrickLivesInfiniteModeReward(float durationInMinutes)
        {
            this.durationInMinutes = durationInMinutes;
        }

        public override void ApplyReward()
        {
            BrickLivesSystem.EnableInfiniteMode(durationInMinutes * 60);
        }

        public override List<BrickIRewardPreview> GetRewardPreviews()
        {
            string durationFormat = "{mm} min";
            if (durationInMinutes > 60)
                durationFormat = "{hh} hr";

            return new List<BrickIRewardPreview>()
            {
                new BrickRewardPreview(BrickLivesSystem.Data.RewardPreviewSprite, BrickTimeUtils.GetFormatedTime(durationInMinutes, durationFormat), PREVIEW_SORTING_ORDER, BrickLivesSystem.Data.RewardInfiniteModePreviewPrefab)
            };
        }
    }
}
