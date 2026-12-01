using System;
using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    [Serializable]
    [BrickRegisterReward(typeof(BrickPURewardView))]
    public sealed class BrickPUReward : BrickReward
    {
        private const int PREVIEW_SORTING_ORDER = 0;

        [SerializeField] PUData[] powerUps;
        public PUData[] PowerUps => powerUps;

        public BrickPUReward() { }
        public BrickPUReward(PUData[] powerUps)
        {
            this.powerUps = powerUps;
        }

        public override void ApplyReward()
        {
            foreach (PUData powerUp in powerUps)
            {
                BrickPUController.AddPowerUp(powerUp.PowerUpType, powerUp.Amount);
            }
        }

        public override List<BrickIRewardPreview> GetRewardPreviews()
        {
            List<BrickIRewardPreview> rewards = new List<BrickIRewardPreview>();
            foreach (PUData powerUp in powerUps)
            {
                BrickPUBehavior powerUpBehavior = BrickPUController.GetPowerUpBehavior(powerUp.PowerUpType);
                if (powerUpBehavior != null)
                {
                    BrickPUSettings settings = powerUpBehavior.Settings;
                    if(settings != null)
                    {
                        rewards.Add(new BrickRewardPreview(settings.Icon, $"+{powerUp.Amount}", PREVIEW_SORTING_ORDER));
                    }
                }
            }

            return rewards;
        }

        [System.Serializable]
        public class PUData
        {
            [SerializeField] BrickPUType powerUpType;
            public BrickPUType PowerUpType => powerUpType;

            [SerializeField] int amount;
            public int Amount => amount;
        }
    }
}
