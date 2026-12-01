using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickCurrencyAmount
    {
        private const string TEXT_FORMAT = "<sprite name={0}>{1}";

        [SerializeField] BrickCurrencyType currencyType;
        public BrickCurrencyType BrickCurrencyType => currencyType;

        [SerializeField] int amount;
        public int Amount => amount;

        public BrickCurrency BrickCurrency => BrickCurrencyController.GetCurrency(currencyType);
        public string FormattedPrice => BrickCurrencyHelper.Format(amount);

        public BrickCurrencyAmount(BrickCurrencyType currencyType, int amount)
        {
            this.currencyType = currencyType;
            this.amount = amount;
        }

        public bool EnoughMoneyOnBalance()
        {
            return BrickCurrencyController.HasAmount(currencyType, amount);
        }

        public void SubstractFromBalance(string sink = "")
        {
            BrickCurrencyController.Substract(currencyType, amount, sink);
        }

        public void AddToBalance(string source = "")
        {
            BrickCurrencyController.Add(currencyType, amount, source);
        }

        public string GetTextWithIcon()
        {
            return string.Format(TEXT_FORMAT, currencyType, amount);
        }
    }
}
