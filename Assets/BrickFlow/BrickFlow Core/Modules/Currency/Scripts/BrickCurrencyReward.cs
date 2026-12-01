using System;
using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    [Serializable]
    [BrickRegisterReward(typeof(BrickCurrencyRewardView))]
    public sealed class BrickCurrencyReward : BrickReward
    {
        [SerializeField] BrickCurrencyAmount[] currencies;
        public BrickCurrencyAmount[] Currencies => currencies;

        [Space]
        [SerializeField] string analyticsSource;

        public BrickCurrencyReward() { }
        public BrickCurrencyReward(BrickCurrencyAmount[] currencies, string analyticsSource = "")
        {
            this.currencies = currencies;
            this.analyticsSource = analyticsSource;
        }

        public override void ApplyReward()
        {
            Dictionary<BrickCurrencyType, int> analyticsDictionary = new Dictionary<BrickCurrencyType, int>();

            foreach (BrickCurrencyAmount currency in currencies)
            {
                BrickCurrencyController.Add(currency.BrickCurrencyType, currency.Amount);

                analyticsDictionary.TryAdd(currency.BrickCurrencyType, currency.Amount);
            }

            if (!string.IsNullOrEmpty(analyticsSource))
            {
                BrickAnalyticsController.OnCurrencySource(analyticsSource, analyticsDictionary);
            }
        }

        public int GetAmount(BrickCurrencyType currencyType)
        {
            foreach (BrickCurrencyAmount currency in currencies)
            {
                if (currency.BrickCurrencyType == currencyType)
                    return currency.Amount;
            }

            return 0;
        }

        public override List<BrickIRewardPreview> GetRewardPreviews()
        {
            if(!currencies.IsNullOrEmpty())
            {
                List<BrickIRewardPreview> previews = new List<BrickIRewardPreview>();
                foreach (BrickCurrencyAmount currencyAmount in currencies)
                {
                    BrickCurrency currency = currencyAmount.BrickCurrency;

                    BrickCurrencyRewardPreviewSettings previewSettings = currency.PreviewSettings;
                    if (previewSettings != null)
                    {
                        previews.Add(previewSettings.GetPreview(currencyAmount));
                    }
                    else
                    {
                        previews.Add(new BrickRewardPreview(currency.Icon, $"{BrickCurrencyHelper.Format(currencyAmount.Amount)}", BrickCurrencyRewardPreviewSettings.DEFAULT_SORING_ORDER));
                    }
                }

                return previews;
            }

            return null;
        }
    }
}
