#pragma warning disable 0649

using System;
using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow
{
    public class BrickIAPExampleScript : MonoBehaviour
    {
        [SerializeField] Text logText;
        [SerializeField] GameObject itemPrefab;
        [SerializeField] RectTransform contentParent;

        private void Start()
        {
            logText.text = string.Empty;

            BrickGameLoading.MarkAsReadyToHide();

            InitItems();
        }

        private void InitItems()
        {
#if MODULE_IAP
            BrickProductKeyType[] values = (BrickProductKeyType[])Enum.GetValues(typeof(BrickProductKeyType));
            BrickItemPanelScript itemPanelScript;
            BrickProductData product;
            GameObject itemGameObject;

            for (int i = 0; i < values.Length; i++)
            {
                product = BrickIAPManager.GetProductData(values[i]);

                if (product == null)
                {
                    Debug.Log("Null product :" + values[i]);
                    continue;
                }

                itemGameObject = Instantiate(itemPrefab, contentParent);
                itemGameObject.transform.position = new Vector3(0, -200 * i);
                itemPanelScript = itemGameObject.GetComponent<BrickItemPanelScript>();
                itemPanelScript.Item = values[i];
                itemPanelScript.Type = product.BrickProductType.ToString();
                itemPanelScript.Name =  values[i].ToString();
                itemPanelScript.Price = string.Format("({0} {1})", product.Price, product.ISOCurrencyCode);

                itemPanelScript.SetPurchasedTextActive(BrickIAPManager.IsPurchased(values[i]));
                
                if((product.BrickProductType == BrickProductType.Subscription) && (BrickIAPManager.IsSubscribed(values[i])))
                {
                    itemPanelScript.Purchased = "(subscribed)";
                }

            }
            contentParent.sizeDelta = new Vector2(contentParent.sizeDelta.x, values.Length * 200);
#else
            Log("IAP Define is disabled!");
#endif
        }

        public void RestoreButton()
        {
            BrickIAPManager.RestorePurchases();
        }

        #region Handle logs
        private void OnEnable()
        {
            Application.logMessageReceived += Log;
        }

        private void OnDisable()
        {
            Application.logMessageReceived -= Log;
        }

        private void Log(string condition, string stackTrace, LogType type)
        {
            logText.text = logText.text.Insert(0, condition + "\n");
        }

        private void Log(string condition)
        {
            logText.text = logText.text.Insert(0, condition + "\n");
        }
        #endregion
    }
}
