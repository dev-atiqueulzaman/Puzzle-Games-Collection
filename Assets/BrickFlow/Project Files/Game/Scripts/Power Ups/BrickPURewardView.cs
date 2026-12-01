using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow
{
    public sealed class BrickPURewardView : BrickRewardView
    {
        [SerializeField] PUData[] powerUpViews;
        public PUData[] PowerUpViews => powerUpViews;

        public BrickPURewardView() { }
        public BrickPURewardView(PUData[] powerUpViews)
        {
            this.powerUpViews = powerUpViews;
        }

        protected override void OnInitialized()
        {
            BrickPUReward puReward = (BrickPUReward)reward;
            if (puReward != null)
            {
                BrickPUReward.PUData[] powerUps = puReward.PowerUps;
                foreach (BrickPUReward.PUData powerUp in powerUps)
                {
                    PUData view = GetView(powerUp.PowerUpType);
                    if (view != null)
                    {
                        if (view.IconImage != null)
                        {
                            BrickPUBehavior powerUpBehavior = BrickPUController.GetPowerUpBehavior(powerUp.PowerUpType);
                            if (powerUpBehavior != null)
                            {
                                BrickPUSettings settings = powerUpBehavior.Settings;
                                if (settings != null)
                                {
                                    view.IconImage.sprite = settings.Icon;
                                }
                            }
                        }

                        if (view.AmountText != null)
                        {
                            view.AmountText.text = string.Format(string.IsNullOrEmpty(view.TextFormating) ? powerUp.Amount.ToString() : string.Format(view.TextFormating, powerUp.Amount));
                        }
                    }
                }
            }
        }

        public override void Fill(BrickReward reward)
        {
            BrickPUReward puReward = (BrickPUReward)reward;
            if (puReward != null)
            {
                BrickPUReward.PUData[] powerUps = puReward.PowerUps;

                powerUpViews = new PUData[powerUps.Length];
                for(int i = 0; i < powerUps.Length; i++)
                {
                    powerUpViews[i] = new PUData(powerUps[i].PowerUpType);
                }
            }
        }

        public PUData GetView(BrickPUType type)
        {
            foreach (PUData view in powerUpViews)
            {
                if (view == null) continue;

                if (view.PowerUpType == type)
                    return view;
            }

            return null;
        }

        [System.Serializable]
        public class PUData
        {
            [SerializeField] BrickPUType powerUpType;
            public BrickPUType PowerUpType => powerUpType;

            [Space]
            [SerializeField] Image iconImage;
            public Image IconImage => iconImage;

            [SerializeField] TextMeshProUGUI amountText;
            public TextMeshProUGUI AmountText => amountText;

            [SerializeField] string textFormating = "x{0}";
            public string TextFormating => textFormating;

            public PUData() { }
            public PUData(BrickPUType powerUpType)
            {
                this.powerUpType = powerUpType;
            }
        }
    }
}
