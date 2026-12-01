using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow
{
    public sealed class BrickCurrencyRewardView : BrickRewardView
    {
        [SerializeField] BrickCurrencyData[] currencies;

        [SerializeField] bool spawnCurrencyCloud;

        [BrickShowIf("spawnCurrencyCloud")]
        [SerializeField] BrickCurrencyType currencyCloudType;
        [BrickShowIf("spawnCurrencyCloud")]
        [SerializeField] int cloudElementsAmount = 10;
        [BrickShowIf("spawnCurrencyCloud")]
        [SerializeField] RectTransform currencyCloudSpawnPoint;
        [BrickShowIf("spawnCurrencyCloud")]
        [SerializeField] RectTransform currencyCloudTargetPoint;

        public BrickCurrencyRewardView() { }
        public BrickCurrencyRewardView(BrickCurrencyData[] currencies, bool spawnCurrencyCloud, BrickCurrencyType currencyCloudType, int cloudElementsAmount, RectTransform currencyCloudSpawnPoint, RectTransform currencyCloudTargetPoint)
        {
            this.currencies = currencies;
            this.spawnCurrencyCloud = spawnCurrencyCloud;
            this.currencyCloudType = currencyCloudType;
            this.cloudElementsAmount = cloudElementsAmount;
            this.currencyCloudSpawnPoint = currencyCloudSpawnPoint;
            this.currencyCloudTargetPoint = currencyCloudTargetPoint;
        }

        protected override void OnInitialized()
        {
            BrickCurrencyReward currencyReward = (BrickCurrencyReward)reward;
            if (currencyReward != null)
            {
                foreach (BrickCurrencyData currencyData in currencies)
                {
                    BrickCurrency currency = BrickCurrencyController.GetCurrency(currencyData.BrickCurrencyType);

                    if (currencyData.CurrencyImage != null)
                        currencyData.CurrencyImage.sprite = currency.Icon;

                    if (currencyData.AmountText != null)
                    {
                        int amount = currencyReward.GetAmount(currency.BrickCurrencyType);

                        string numberText = currencyData.FormatTheNumber ? BrickCurrencyHelper.Format(amount) : amount.ToString();
                        currencyData.AmountText.text = string.IsNullOrEmpty(currencyData.TextFormating) ? numberText : string.Format(currencyData.TextFormating == "" ? "{0}" : currencyData.TextFormating, numberText);
                    }
                }
            }
        }

        public override void OnPurchased()
        {
            if (spawnCurrencyCloud)
                BrickFloatingCloud.SpawnCurrency(currencyCloudType.ToString(), currencyCloudSpawnPoint, currencyCloudTargetPoint, cloudElementsAmount, "", null);
        }

        public override void Fill(BrickReward reward)
        {
            BrickCurrencyReward currencyReward = (BrickCurrencyReward)reward;
            if (currencyReward != null)
            {
                BrickCurrencyAmount[] amounts = currencyReward.Currencies;

                currencies = new BrickCurrencyData[amounts.Length];
                for (int i = 0; i < currencies.Length; i++)
                {
                    currencies[i] = new BrickCurrencyData(amounts[i].BrickCurrencyType);
                }
            }
        }

        [System.Serializable]
        public class BrickCurrencyData
        {
            [SerializeField] BrickCurrencyType currencyType;
            public BrickCurrencyType BrickCurrencyType => currencyType;

            [Space]
            [SerializeField] Image currencyImage;
            public Image CurrencyImage => currencyImage;

            [SerializeField] TextMeshProUGUI amountText;
            public TextMeshProUGUI AmountText => amountText;

            [SerializeField] string textFormating = "x{0}";
            public string TextFormating => textFormating;

            [SerializeField] bool formatTheNumber;
            public bool FormatTheNumber => formatTheNumber;

            public BrickCurrencyData() { }
            public BrickCurrencyData(BrickCurrencyType currencyType)
            {
                this.currencyType = currencyType;
            }
        }
    }
}
