using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public sealed class BrickSimpleReward
    {
        [SerializeReference] BrickReward reward;
        public BrickReward BrickReward => reward;

        public void ApplyReward()
        {
            reward?.ApplyReward();
        }

        public BrickIRewardPreview GetPreview()
        {
            if (reward == null) return null;

            List<BrickIRewardPreview> previews = reward.GetRewardPreviews();
            if(previews.IsNullOrEmpty()) return null;

            return previews[0];
        }
    }
}
