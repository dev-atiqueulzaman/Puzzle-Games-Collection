using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow.SkinStore
{
    public class BrickUISkinItemsGrid : MonoBehaviour
    {
        [SerializeField] GridLayoutGroup gridLayourGroup;

        private List<BrickUISkinItem> storeItemsList = new List<BrickUISkinItem>();
        public List<BrickUISkinItem> StoreItemsList => storeItemsList;

        private BrickIPool storeItemPool;

        public void Init(BrickSkinStoreController Controller, List<BrickSkinStoreProductContainer> products, string selectedProductId)
        {
            BrickUISkinStore uiStore = BrickUIController.GetPage<BrickUISkinStore>();

            storeItemPool = BrickPoolManager.GetPoolByName(uiStore.STORE_ITEM_POOL_NAME);
            storeItemsList.Clear();

            for (int i = 0; i < products.Count; i++)
            {
                BrickUISkinItem item = storeItemPool.GetPooledObject().SetParent(transform).GetComponent<BrickUISkinItem>();
                storeItemsList.Add(item);

                item.transform.localScale = Vector3.one;
                item.transform.SetParent(transform);
                item.transform.localPosition = Vector3.zero;
                item.transform.localRotation = Quaternion.identity;

                bool isSelected = (products[i].BrickProductData.UniqueId == selectedProductId) && !products[i].BrickProductData.IsDummy;

                item.Init(Controller, products[i], isSelected);
            }

            bool isEven = products.Count % 2 == 0;
            int widthCount = isEven ? products.Count / gridLayourGroup.constraintCount : products.Count / gridLayourGroup.constraintCount + 1;

            var width = gridLayourGroup.padding.left + gridLayourGroup.cellSize.x * widthCount + gridLayourGroup.spacing.x * (widthCount - 1) + gridLayourGroup.padding.right;

            var rect = GetComponent<RectTransform>();

            rect.sizeDelta = rect.sizeDelta.SetX(width);
        }

        public void UpdateItems(string selectedProductId)
        {
            for (int i = 0; i < storeItemsList.Count; i++)
            {
                storeItemsList[i].SetSelectedStatus(storeItemsList[i].Data.BrickProductData.UniqueId == selectedProductId);
                storeItemsList[i].UpdatePriceText();
            }
        }
    }
}

