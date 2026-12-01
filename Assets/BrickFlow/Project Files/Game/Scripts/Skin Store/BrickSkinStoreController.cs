using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow.SkinStore
{
    public class BrickSkinStoreController : MonoBehaviour
    {
        private static BrickSkinStoreController instance;
        public static BrickSkinStoreController Instance => instance;

        [SerializeField] BrickSkinStoreDatabase database;
        public BrickSkinStoreDatabase Database => instance.database;

        private Dictionary<BrickTabData, List<BrickSkinStoreProductContainer>> products;

        public int TabsCount => Database.Tabs.Length;
        public int CoinsForAdsAmount => Database.CoinsForAds;
        public BrickCurrencyType CoinsForAdsCurrency => Database.CurrencyForAds;

        public BrickTabData SelectedTabData { get; private set; }

        private BrickUISkinStore storeUI;

        public BrickISkinsProvider SkinsProvider { get; private set; }

        public void Init(BrickISkinsProvider skinsProvider)
        {
            instance = this;

            SkinsProvider = skinsProvider;

            Dictionary<BrickTabData, List<BrickSkinStoreProductData>> rawProducts = Database.Init();
            products = new Dictionary<BrickTabData, List<BrickSkinStoreProductContainer>>();

            foreach (BrickTabData tab in rawProducts.Keys)
            {
                List<BrickSkinStoreProductData> productsList = rawProducts[tab];

                List<BrickSkinStoreProductContainer> containersInsideTab = new List<BrickSkinStoreProductContainer>();
                for(int i = 0; i < productsList.Count; i++)
                {
                    BrickSkinStoreProductData product = productsList[i];

                    BrickISkinData skinData = null;
                    if (!product.IsDummy)
                    {
                        skinData = SkinsProvider.GetSkinData(product.SkinId);
                    }

                    var container = new BrickSkinStoreProductContainer(product, skinData);

                    containersInsideTab.Add(container);
                }

                products.Add(tab, containersInsideTab);
            }

            storeUI = BrickUIController.GetPage<BrickUISkinStore>();
            storeUI.InitTabs(OnTabClicked);

            InitDefaultProducts();

            SelectedTabData = Database.Tabs[0];
        }

        private void InitDefaultProducts()
        {
            var visitedTypes = new List<BrickSkinTab>();

            foreach (var tab in products.Keys)
            {
                if (visitedTypes.Contains(tab.Type))
                    continue;
                visitedTypes.Add(tab.Type);

                var page = products[tab];

                if (page.Count > 0)
                {
                    var defaultContainer = page[0];
                    SkinsProvider.UnlockSkin(defaultContainer.SkinData);
                }
            }
        }

        public BrickTabData GetTab(int tabId)
        {
            return Database.Tabs[tabId];
        }

        public List<BrickSkinStoreProductContainer> GetProducts(BrickTabData tab)
        {
            return products[tab];
        }

        public int PagesCount(BrickTabData tab)
        {
            return products[tab].Count;
        }

        private void OnTabClicked(BrickTabData data)
        {
            SelectedTabData = data;

            storeUI.SetSelectedTab(data);
        }

        private void UnlockAndSelect(BrickSkinStoreProductContainer container, bool select = true)
        {
            SkinsProvider.UnlockSkin(container.SkinData);
            if (select) SelectProduct(container);
        }

        public bool SelectProduct(BrickSkinStoreProductContainer container)
        {
            if (!container.IsUnlocked)
                return false;

            SkinsProvider.SelectSkin(container.SkinData);

            storeUI.InitStoreUI();

            return true;
        }

        public bool BuyProduct(BrickSkinStoreProductContainer container, bool select = true, bool free = false)
        {
            if (container.IsUnlocked)
                return SelectProduct(container);

            if (free)
            {
                UnlockAndSelect(container, select);
                return true;
            }
            else if (container.BrickProductData.PurchType == BrickSkinStoreProductData.PurchaseType.InGameCurrency && BrickCurrencyController.HasAmount(container.BrickProductData.BrickCurrency, container.BrickProductData.Cost))
            {
                BrickCurrencyController.Substract(container.BrickProductData.BrickCurrency, container.BrickProductData.Cost);
                UnlockAndSelect(container, select);
                return true;
            }
            // note | this type can't return true or false because result is not defined during execution of this code
            // right now result of this method is not used, but otherwise this logic needs to be improved
            else if(container.BrickProductData.PurchType == BrickSkinStoreProductData.PurchaseType.RewardedVideo)
            {
                AdsAdapter.showRewardedVideoWithDelay(() => 
                {
                    container.BrickProductData.RewardedVideoWatchedAmount++;

                    if (container.BrickProductData.RewardedVideoWatchedAmount >= container.BrickProductData.Cost)
                    {
                        UnlockAndSelect(container, select);
                    }

                    storeUI.InitStoreUI();
                });

                //AdsManager.ShowRewardBasedVideo((success) =>
                //{
                //    if(success)
                //    {
                //        container.BrickProductData.RewardedVideoWatchedAmount++;

                //        if(container.BrickProductData.RewardedVideoWatchedAmount >= container.BrickProductData.Cost)
                //        {
                //            UnlockAndSelect(container, select);
                //        }

                //        storeUI.InitStoreUI();
                //    }
                //});
            }

            return false;
        }

        public BrickSkinStoreProductData GetRandomLockedProduct()
        {
            BrickSkinStoreProductData lockedProduct = null;

            Database.Tabs.FindRandomOrder(tab =>
            {
                var product = products[tab].FindRandomOrder(product =>
                {
                    return !product.IsUnlocked && !product.BrickProductData.IsDummy;
                });

                if (product != null)
                {
                    lockedProduct = product.BrickProductData;
                    return true;
                }

                return false;
            });

            return lockedProduct;
        }

        public BrickSkinStoreProductData GetRandomUnlockedProduct(BrickSkinTab tab)
        {
            return products[GetTab((int)tab)].FindRandomOrder(product =>
            {
                return product.IsUnlocked && !product.BrickProductData.IsDummy;
            }).BrickProductData;
        }

        public BrickSkinStoreProductData GetRandomProduct(BrickSkinTab tab)
        {
            return products[GetTab((int)tab)].GetRandomItem().BrickProductData;
        }

        public BrickSkinStoreProductContainer GetSelectedProductContainer()
        {
            List<BrickSkinStoreProductContainer> selectedTabContainers = products[SelectedTabData];

            for(int i = 0; i < selectedTabContainers.Count; i++)
            {
                BrickSkinStoreProductContainer container = selectedTabContainers[i];

                if(SkinsProvider.IsSkinSelected(container.SkinData)) return container;
            }

            return null;
        }
    }
}