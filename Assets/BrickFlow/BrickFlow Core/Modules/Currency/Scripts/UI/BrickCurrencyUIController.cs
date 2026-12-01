using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    public class BrickCurrencyUIController : MonoBehaviour
    {
        private const float DISALBE_PANEL_IN_SECONDS = 5.0f;

        [SerializeField] StaticCurrencyUI[] staticPanels;

        [SerializeField] GameObject panelObject;
        [SerializeField] Transform parentTrasnform;
        public Transform PanelsParent => parentTrasnform;

        private BrickPool panelPool;

        private Dictionary<BrickCurrencyType, BrickCurrencyUI> activePanelsUI;
        private List<BrickCurrencyType> currenciesToHide = new List<BrickCurrencyType>();

        public void Init(BrickCurrency[] currencies)
        {
            panelPool = new BrickPool(panelObject, parentTrasnform);

            activePanelsUI = new Dictionary<BrickCurrencyType, BrickCurrencyUI>();

            for(int i = 0; i < staticPanels.Length; i++)
            {
                BrickCurrency currency = BrickCurrencyController.GetCurrency(staticPanels[i].BrickCurrencyType);

                BrickCurrencyUI currencyUI = staticPanels[i].CurrencyPanel;
                currencyUI.Init(currency);
                currencyUI.Show();

                activePanelsUI.Add(staticPanels[i].BrickCurrencyType, staticPanels[i].CurrencyPanel);
            }

            for (int i = 0; i < currencies.Length; i++)
            {
                if (!activePanelsUI.ContainsKey(currencies[i].BrickCurrencyType) && (currencies[i].Data.DisplayAlways || currencies[i].Amount > 0))
                {
                    GameObject currencyObject = panelPool.GetPooledObject();
                    currencyObject.transform.SetParent(parentTrasnform);
                    currencyObject.transform.ResetLocal();
                    currencyObject.transform.SetAsLastSibling();
                    currencyObject.SetActive(true);

                    BrickCurrencyUI currencyUI = currencyObject.GetComponent<BrickCurrencyUI>();
                    currencyUI.Init(currencies[i]);
                    currencyUI.Show();

                    activePanelsUI.Add(currencies[i].BrickCurrencyType, currencyUI);
                }

                currencies[i].OnCurrencyChanged += RedrawCurrency;
            }
        }

        private void OnDestroy()
        {
            BrickCurrencyController.UnsubscribeGlobalCallback(RedrawCurrency);

            activePanelsUI = null;

            panelPool?.Destroy();
        }

        public BrickCurrencyUI GetCurrencyUI(BrickCurrencyType type)
        {
            if (activePanelsUI.ContainsKey(type))
            {
                return activePanelsUI[type];
            }
            else
            {
                return ActivateCurrency(type);
            }
        }

        public void ActivateAllExistingCurrencies()
        {
            BrickCurrency[] activeCurrencies = BrickCurrencyController.Currencies;
            for (int i = 0; i < activeCurrencies.Length; i++)
            {
                if (activeCurrencies[i].Amount > 0)
                    ActivateCurrency(activeCurrencies[i].BrickCurrencyType);
            }
        }

        public void RedrawCurrency(BrickCurrency currency, int amount)
        {
            BrickCurrencyType type = currency.BrickCurrencyType;

            if (activePanelsUI.ContainsKey(type))
            {
                activePanelsUI[type].Redraw();

                if(currency.Amount == 0)
                {
                    if (!currency.Data.DisplayAlways)
                    {
                        activePanelsUI[type].DisableAfter(DISALBE_PANEL_IN_SECONDS, delegate
                        {
                            if (activePanelsUI.ContainsKey(type))
                                activePanelsUI.Remove(type);
                        });
                    }
                }
                else
                {
                    activePanelsUI[type].KillDisable();
                }
            }
            else
            {
                ActivateCurrency(type);
            }
        }

        public BrickCurrencyUI ActivateCurrency(BrickCurrencyType type)
        {
            // Check if panel is disabled
            if (!activePanelsUI.ContainsKey(type))
            {
                if (currenciesToHide.Contains(type))
                    return null;

                // Get object from pool
                GameObject currencyObject = panelPool.GetPooledObject();
                currencyObject.transform.SetParent(parentTrasnform);
                currencyObject.transform.ResetLocal();
                currencyObject.transform.SetAsLastSibling();
                currencyObject.SetActive(true);

                // Get currency from database
                BrickCurrency currency = BrickCurrencyController.GetCurrency(type);

                // Get UI panel component
                BrickCurrencyUI currencyUI = currencyObject.GetComponent<BrickCurrencyUI>();
                currencyUI.Init(currency);
                currencyUI.Show();

                activePanelsUI.Add(type, currencyUI);

                return currencyUI;
            }
            // Rewrite panel state
            else
            {
                BrickCurrencyUI currencyUI = activePanelsUI[type];

                // Check if panel require disable reset
                if (!currencyUI.BrickCurrency.Data.DisplayAlways)
                {
                    currencyUI.KillDisable();
                    currencyUI.ShowImmediately();
                }

                // Redraw
                currencyUI.Redraw();

                return currencyUI;
            }
        }

        public void DisableCurrency(BrickCurrencyType type)
        {
            if(!currenciesToHide.Contains(type))
            {
                currenciesToHide.Add(type);
            }

            // check if panel is active state
            if (activePanelsUI.ContainsKey(type) && !BrickCurrencyController.GetCurrency(type).Data.DisplayAlways)
            {
                activePanelsUI[type].Hide();
                activePanelsUI.Remove(type);
            }
        }


        [System.Serializable]
        private class StaticCurrencyUI
        {
            public BrickCurrencyType BrickCurrencyType;
            public BrickCurrencyUI CurrencyPanel;
        }
    }
}