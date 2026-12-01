using System.Collections.Generic;
using UnityEngine;

#if MODULE_IAP
using UnityEngine.Purchasing;
#endif

namespace BrickFlow
{
    [BrickStaticUnload]
    public static class BrickIAPManager
    {
        private static Dictionary<BrickProductKeyType, BrickIAPItem> productsTypeToProductLink;

        public static bool IsInitialized { get; private set; } = false;

        private static BrickIAPWrapper wrapper;

        public static event SimpleCallback Initialized;
        public static event ProductCallback PurchaseCompleted;
        public static event ProductFailCallback PurchaseFailed;

        private static BrickIAPSettings settings;

        private static Save save;

        public static void Init(BrickMonetizationSettings monetizationSettings)
        {
            if (IsInitialized)
            {
                Debug.LogError("[IAP Manager]: Module is already initialized!");
                return;
            }

            settings = monetizationSettings?.BrickIAPSettings;
            if (settings == null)
            {
                Debug.LogError("[IAP Manager]: BrickIAPSettings is null!");
                return;
            }

            save = BrickSaveController.GetSaveObject<Save>("iapGlobalSave");

            productsTypeToProductLink = new Dictionary<BrickProductKeyType, BrickIAPItem>();

            BrickIAPRemoteConfigData remoteConfigData = BrickRemoteConfigController.TryGetConfig<BrickIAPRemoteConfigData>("iaps");

            BrickIAPItem[] items = settings.StoreItems;
            if (items != null)
            {
                foreach (BrickIAPItem item in items)
                {
                    item.Init();

                    BrickIAPRemoteConfigData.IAP remoteConfigItem = remoteConfigData?.GetOverride(item.ID);
                    item.OverrideDefaultPrice(remoteConfigItem);

                    if (!productsTypeToProductLink.ContainsKey(item.BrickProductKeyType))
                    {
                        productsTypeToProductLink.Add(item.BrickProductKeyType, item);
                    }
                    else
                    {
                        Debug.LogError($"[IAP Manager]: Product with the type {item.BrickProductKeyType} has duplicates in the list!", settings);
                    }
                }
            }

            wrapper = GetPlatformWrapper();
            wrapper.Init(settings);
        }

        public static BrickIAPItem GetIAPItem(string productID)
        {
            if (string.IsNullOrEmpty(productID)) return null;

            foreach (BrickIAPItem item in productsTypeToProductLink.Values)
            {
                if (item.ID == productID)
                    return item;
            }

            return null;
        }

        public static BrickIAPItem GetIAPItem(BrickProductKeyType productKeyType)
        {
            productsTypeToProductLink.TryGetValue(productKeyType, out BrickIAPItem item);

            return item;
        }

        public static void RestorePurchases()
        {
            if (!BrickMonetization.IsActive || !IsInitialized) return;

            wrapper.RestorePurchases();
        }

        public static void SubscribeOnPurchaseModuleInitted(SimpleCallback callback)
        {
            if (IsInitialized)
            {
                callback?.Invoke();
            }
            else
            {
                Initialized += callback;
            }
        }

        public static void BuyProduct(BrickProductKeyType productKeyType)
        {
            if (!BrickMonetization.IsActive)
            {
                Debug.LogWarning("[IAP Manager]: Mobile monetization is disabled!", settings);
                return;
            }

            if (!IsInitialized)
            {
                Debug.LogWarning("[IAP Manager]: The module is not initialized!", settings);
                return;
            }

            wrapper.BuyProduct(productKeyType);
        }

        public static BrickProductData GetProductData(BrickProductKeyType productKeyType)
        {
            if (!BrickMonetization.IsActive || !IsInitialized) return new BrickProductData();

            var product = wrapper.GetProductData(productKeyType);

            if (product == null)
            {
                Debug.LogWarning($"[IAP Manager]: Product of type '{productKeyType}' was not found in BrickMonetization Settings. Please ensure it is added to the products list.", settings);
            }

            return product;
        }

        public static bool IsSubscribed(BrickProductKeyType productKeyType)
        {
            if (!BrickMonetization.IsActive || !IsInitialized) return false;

            return wrapper.IsSubscribed(productKeyType);
        }

        public static bool IsPurchased(BrickProductKeyType productKeyType)
        {
#if MODULE_IAP
            BrickIAPItem iapItem = GetIAPItem(productKeyType);
            if(iapItem != null)
            {
                return wrapper.IsPurchased(iapItem.ID);
            }
#endif

            return false;
        }

        public static string GetProductLocalPriceString(BrickProductKeyType productKeyType)
        {
            var product = GetProductData(productKeyType);

            if (product == null)
            {
                Debug.LogWarning($"[IAP Manager]: Product of type '{productKeyType}' was not found in BrickMonetization Settings. Please ensure it is added to the products list.", settings);
                return string.Empty;
            }

            return $"{product.ISOCurrencyCode} {product.Price}";
        }

        public static void OnModuleInitialized()
        {
            IsInitialized = true;

            if (Initialized != null)
            {
                System.Delegate[] listDelegates = Initialized.GetInvocationList();
                foreach (var d in listDelegates)
                {
                    SimpleCallback cb = (SimpleCallback)d; 

                    if (d.Target is UnityEngine.Object uo && uo == null)
                        continue;

                    try
                    {
                        cb?.Invoke();
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogException(e);
                    }
                }
            }

            if (BrickMonetization.BrickVerboseLogging)
                Debug.Log("[BrickIAPManager]: Module is initialized!");
        }

        public static void OnPurchaseCompleted(BrickIAPItem item)
        {
            if(!save.FirstPurchase)
            {
                BrickAnalyticsController.TrackEvent(BrickAnalyticsEventType.IAPFirstPurchase);

                save.FirstPurchase = true;
            }

            item.OnProductPurchased();

            PurchaseCompleted?.Invoke(item.BrickProductKeyType);
        }

        public static bool IsPayableUser()
        {
            if(save != null)
                return save.FirstPurchase;

            return false;
        }

        public static void OnPurchaseFailed(BrickProductKeyType productKey, BrickFlow.BrickPurchaseFailureReason failureReason)
        {
            PurchaseFailed?.Invoke(productKey, failureReason);
        }

        private static BrickIAPWrapper GetPlatformWrapper()
        {
#if MODULE_IAP
#if UNITY_IAP_NEW
            return new BrickUnityIAP5Wrapper();
#else
            return new BrickUnityIAPWrapper();
#endif
#else
            return new BrickDummyIAPWrapper();
#endif
        }

        private static void UnloadStatic()
        {
            IsInitialized = false;

            productsTypeToProductLink = null;
            wrapper = null;
            settings = null;

            Initialized = null;
            PurchaseCompleted = null;
            PurchaseFailed = null;
        }

        public delegate void ProductCallback(BrickProductKeyType productKeyType);
        public delegate void ProductFailCallback(BrickProductKeyType productKeyType, BrickFlow.BrickPurchaseFailureReason failureReason);

        [System.Serializable]
        public class Save : BrickISaveObject
        {
            public bool FirstPurchase = false;

            public void Flush()
            {

            }
        }
    }
}
