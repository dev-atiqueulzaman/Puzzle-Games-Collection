using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    [BrickStaticUnload]
    public static class BrickCurrencyController
    {
        private static BrickCurrency[] currencies;
        public static BrickCurrency[] Currencies => currencies;

        private static Dictionary<BrickCurrencyType, int> currenciesLink;

        private static bool isInitialized;

        public static void Init(BrickCurrencyDatabase currenciesDatabase)
        {
            if (isInitialized) return;

            // Store active currencies
            currencies = currenciesDatabase.Currencies;

            // Initialize currencies
            foreach (BrickCurrency currency in currencies)
            {
                currency.Init();
            }

            // Load currencies from remote config
            BrickCurrencyRemoteConfigData remoteConfigData = BrickRemoteConfigController.TryGetConfig<BrickCurrencyRemoteConfigData>("currencies");

            // Link currencies by the type
            currenciesLink = new Dictionary<BrickCurrencyType, int>();
            for (int i = 0; i < currencies.Length; i++)
            {
                if (!currenciesLink.ContainsKey(currencies[i].BrickCurrencyType))
                {
                    currenciesLink.Add(currencies[i].BrickCurrencyType, i);
                }
                else
                {
                    Debug.LogError(string.Format("[BrickCurrency Syste]: BrickCurrency with type {0} added to database twice!", currencies[i].BrickCurrencyType));
                }

                BrickCurrency.Save save;

                if (currencies[i].BrickCurrencyType == BrickCurrencyType.Coins)
                {
                    // Coins are shared across every minigame in the project, so they are
                    // always sourced from the central DataSaver instead of BrickFlow's own save file.
                    save = new BrickCurrency.Save { Amount = DataSaver.GetCoins() };
                }
                else
                {
                    save = BrickSaveController.GetSaveObject<BrickCurrency.Save>("currency" + ":" + (int)currencies[i].BrickCurrencyType);
                    if (save.Amount == -1)
                    {
                        int defaultAmount = currencies[i].DefaultAmount;

                        if (remoteConfigData != null)
                        {
                            BrickCurrencyRemoteConfigData.BrickCurrency currencyOverride = remoteConfigData.GetCurrencyOverride(currencies[i].BrickCurrencyType);
                            if (currencyOverride != null)
                            {
                                defaultAmount = currencyOverride.defaultCount;
                            }
                        }

                        save.Amount = defaultAmount;
                    }
                }

                currencies[i].SetSave(save);
            }

            isInitialized = true;
        }

        public static bool HasAmount(BrickCurrencyType currencyType, int amount)
        {
            if (currencyType == BrickCurrencyType.Coins)
                return DataSaver.GetCoins() >= amount;

            return currencies[currenciesLink[currencyType]].Amount >= amount;
        }

        public static int Get(BrickCurrencyType currencyType)
        {
            if (currencyType == BrickCurrencyType.Coins)
            {
                int coins = DataSaver.GetCoins();
                currencies[currenciesLink[currencyType]].Amount = coins;
                return coins;
            }

            return currencies[currenciesLink[currencyType]].Amount;
        }

        public static BrickCurrency GetCurrency(BrickCurrencyType currencyType)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                BrickProjectInitSettings projectInitSettings = BrickRuntimeEditorUtils.GetAsset<BrickProjectInitSettings>();
                if (projectInitSettings != null)
                {
                    BrickCurrencyInitModule currencyInitModule = projectInitSettings.GetModule<BrickCurrencyInitModule>();
                    if (currencyInitModule != null)
                    {
                        BrickCurrencyDatabase currencyDatabase = currencyInitModule.Database;
                        if (currencyDatabase != null)
                        {
                            return currencyDatabase.Currencies.Find(x => x.BrickCurrencyType.Equals(currencyType));
                        }
                    }
                }

                return null;
            }
#endif

            return currencies[currenciesLink[currencyType]];
        }

        public static void Set(BrickCurrencyType currencyType, int amount)
        {
            BrickCurrency currency = currencies[currenciesLink[currencyType]];

            if (currencyType == BrickCurrencyType.Coins)
            {
                DataSaver.SetCoins(amount);
                currency.Amount = DataSaver.GetCoins();
            }
            else
            {
                currency.Amount = amount;
            }

            // Change save state to required
            BrickSaveController.MarkAsSaveIsRequired();

            // Invoke currency change event
            currency.InvokeChangeEvent(0);
        }

        public static void Add(BrickCurrencyType currencyType, int amount, string analyticsEvent = "")
        {
            BrickCurrency currency = currencies[currenciesLink[currencyType]];

            if (currencyType == BrickCurrencyType.Coins)
            {
                DataSaver.AddCoins(amount);
                currency.Amount = DataSaver.GetCoins();
            }
            else
            {
                currency.Amount += amount;
            }

            // Change save state to required
            BrickSaveController.MarkAsSaveIsRequired();

            // Invoke currency change event;
            currency.InvokeChangeEvent(amount);

            if(!string.IsNullOrEmpty(analyticsEvent))
                BrickAnalyticsController.OnCurrencySource(analyticsEvent, new Dictionary<BrickCurrencyType, int>() { { currencyType, amount } });
        }

        public static void Substract(BrickCurrencyType currencyType, int amount, string analyticsEvent = "")
        {
            BrickCurrency currency = currencies[currenciesLink[currencyType]];

            if (currencyType == BrickCurrencyType.Coins)
            {
                DataSaver.SetCoins(DataSaver.GetCoins() - amount);
                currency.Amount = DataSaver.GetCoins();
            }
            else
            {
                currency.Amount -= amount;
            }

            // Change save state to required
            BrickSaveController.MarkAsSaveIsRequired();

            // Invoke currency change event
            currency.InvokeChangeEvent(-amount);

            if (!string.IsNullOrEmpty(analyticsEvent))
                BrickAnalyticsController.OnCurrencySink(analyticsEvent, new Dictionary<BrickCurrencyType, int>() { { currencyType, amount } });
        }

        public static void SubscribeGlobalCallback(BrickCurrencyCallback currencyChange)
        {
            for (int i = 0; i < currencies.Length; i++)
            {
                currencies[i].OnCurrencyChanged += currencyChange;
            }
        }

        public static void UnsubscribeGlobalCallback(BrickCurrencyCallback currencyChange)
        {
            if (!currencies.IsNullOrEmpty())
            {
                for (int i = 0; i < currencies.Length; i++)
                {
                    currencies[i].OnCurrencyChanged -= currencyChange;
                }
            }
        }

        private static void UnloadStatic()
        {
            currencies = null;

            currenciesLink = null;

            isInitialized = false;
        }
    }

    public delegate void BrickCurrencyCallback(BrickCurrency currency, int difference);
}