using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public sealed class BrickSingleReward : BrickIRewardHolder
    {
        [SerializeReference] BrickReward reward;
        public BrickReward BrickReward => reward;

        [SerializeReference] BrickRewardView rewardView;
        public BrickRewardView BrickRewardView => rewardView;

        private bool isDirty;
        public bool IsDirty => isDirty;

        public void Init()
        {
            if (reward == null || rewardView == null) return;

            rewardView.Init(reward, this);
        }

        public void ApplyReward()
        {
            reward.ApplyReward();
            rewardView.OnPurchased();
        }

        public void MarkAsDirty()
        {
            isDirty = true;
        }
    }
}
