using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    [CreateAssetMenu(fileName = "Rewards Set", menuName = "Data/Rewards/Rewards Set")]
    public class BrickRewardsSet : ScriptableObject
    {
        [BrickGroup("System")]
        [SerializeReference] List<BrickReward> rewards = new List<BrickReward>();
        public List<BrickReward> Rewards => rewards;

        [BrickGroup("System")]
        [SerializeField] string notes;

        public event SimpleCallback RewardRecieved;

        public void ApplyReward()
        {
            if(!rewards.IsNullOrEmpty())
            {
                for (int i = 0; i < rewards.Count; i++)
                    rewards[i]?.ApplyReward();
            }

            RewardRecieved?.Invoke();
        }

        public List<BrickIRewardPreview> GetPreviews()
        {
            List<BrickIRewardPreview> preview = new List<BrickIRewardPreview>();
            foreach (BrickReward reward in rewards)
            {
                List<BrickIRewardPreview> rewardPreview = reward.GetRewardPreviews();
                if (!rewardPreview.IsNullOrEmpty())
                {
                    preview.AddRange(rewardPreview);
                }
            }

            return preview;
        }
    }
}
