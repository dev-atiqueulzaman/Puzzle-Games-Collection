using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow.SkinStore
{
    [CreateAssetMenu(fileName = "Skin Store Database", menuName = "Data/Skins/Store Database")]
    public class BrickSkinStoreDatabase : ScriptableObject
    {
        [SerializeField] BrickTabData[] tabs;
        public BrickTabData[] Tabs => tabs;

        [SerializeField] BrickSkinStoreProductData[] products;

        [SerializeField] int coinsForAdsAmount;
        [SerializeField] BrickCurrencyType currencyForAds;

        public BrickSkinTab[] TabTypes;

        public int CoinsForAds => coinsForAdsAmount;
        public BrickCurrencyType CurrencyForAds => currencyForAds;

        public Dictionary<BrickTabData, List<BrickSkinStoreProductData>> Init()
        {
            var sortedProducts = new Dictionary<BrickTabData, List<BrickSkinStoreProductData>>();

            for(int i = 0; i < products.Length; i++)
            {
                var product = products[i];
                var tab = tabs[product.TabId];

                if (sortedProducts.ContainsKey(tab))
                {
                    sortedProducts[tab].Add(product); ;
                }
                else
                {
                    sortedProducts.Add(tab, new List<BrickSkinStoreProductData> { product });
                }

                product.Init();
            }

            TabTypes = (BrickSkinTab[]) Enum.GetValues(typeof(BrickSkinTab));

            return sortedProducts;
        }
    }

    [System.Serializable]
    public class BrickTabData
    {
        [SerializeField] string uniqueId;
        public string UniqueId => uniqueId;

        [SerializeField] string name;
        public string Name => name;

        [SerializeField] bool spawnTab = true;
        public bool SpawnTab => spawnTab;

        [SerializeField] BrickSkinTab type;
        public BrickSkinTab Type => type;

        [Space]
        [SerializeField] BrickPreviewType previewType;
        public BrickPreviewType BrickPreviewType => previewType;

        [Space]
        [SerializeField] GameObject previewPrefab;
        public GameObject PreviewPrefab => previewPrefab;

        [SerializeField] Sprite backgroundImage;
        public Sprite BackgroundImage => backgroundImage;

        [SerializeField] Color backgroundColor = Color.white;
        public Color BackgroundColor => backgroundColor;

        [SerializeField] Color panelColor = Color.white;
        public Color PanelColor => panelColor;

        [SerializeField] Color tabActiveColor = Color.white;
        public Color TabActiveColor => tabActiveColor;

        [SerializeField] Color tabDisabledColor = Color.white;
        public Color TabDisabledColor => tabDisabledColor;

        [SerializeField] Color productBackgroundColor = Color.white;
        public Color ProductBackgroundColor => productBackgroundColor;

        public delegate void SimpleTabDelegate(BrickTabData tab);
    }

    public enum BrickPreviewType
    {
        Preview_2D,
        Preview_3D
    }
}