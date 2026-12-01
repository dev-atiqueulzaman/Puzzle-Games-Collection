using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using System;

#if MODULE_IAP && !UNITY_IAP_NEW
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
#endif

namespace BrickFlow
{
    /// <summary>
    /// Wrapper class for Unity IAP functionality.
    /// </summary>
    public class BrickUnityIAPWrapper : BrickIAPWrapper
#if MODULE_IAP && !UNITY_IAP_NEW
        , IDetailedStoreListener
#endif
    {

#if MODULE_IAP && !UNITY_IAP_NEW
        public static IStoreController Controller { get; private set; }
        public static IExtensionProvider Extensions { get; private set; }
        
        private List<PurchaseCallback> purchaseCallbacks = new List<PurchaseCallback>();
#endif

        /// <summary>
        /// Initializes the IAP system with the provided settings.
        /// </summary>
        /// <param name="settings">The IAP settings to use for initialization.</param>
        public override async Task Init(BrickIAPSettings settings)
        {
#if MODULE_IAP && !UNITY_IAP_NEW
            try
            {
                var options = new InitializationOptions().SetEnvironmentName("production");

                await UnityServices.InitializeAsync(options);

                StandardPurchasingModule purchasingModule = StandardPurchasingModule.Instance();

                if (settings.UseFakeStore)
                {
                    purchasingModule.useFakeStoreAlways = true;
                    purchasingModule.useFakeStoreUIMode = (FakeStoreUIMode)settings.BrickFakeStoreMode;
                }

                // Initialize products
                ConfigurationBuilder builder = ConfigurationBuilder.Instance(purchasingModule);

                BrickIAPItem[] items = settings.StoreItems;
                foreach (var item in items)
                {
                    if (!string.IsNullOrEmpty(item.ID))
                    {
                        builder.AddProduct(item.ID, (UnityEngine.Purchasing.BrickProductType)item.BrickProductType);
                    }
                    else
                    {
                        Debug.LogWarning($"[IAP Manager]: Product {item.BrickProductType} does not have configured IDs.");
                    }
                }

                UnityPurchasing.Initialize(this, builder);
            }
            catch (System.Exception exception)
            {
                Debug.LogError($"[IAP Manager]: Initialization failed with exception: {exception}");
            }
#else
            await Task.Run(() => Debug.Log("[IAP Manager]: Define MODULE_IAP is disabled!"));
#endif
        }

#if MODULE_IAP && !UNITY_IAP_NEW
        /// <summary>
        /// Called when Unity IAP is successfully initialized.
        /// </summary>
        /// <param name="controller">The store controller.</param>
        /// <param name="extensions">The extension provider.</param>
        public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
        {
            BrickUnityIAPWrapper.Controller = controller;
            BrickUnityIAPWrapper.Extensions = extensions;

            BrickIAPManager.OnModuleInitialized();
        }

        /// <summary>
        /// Called when Unity IAP initialization fails.
        /// </summary>
        /// <param name="error">The reason for the failure.</param>
        public void OnInitializeFailed(InitializationFailureReason error)
        {
            if (BrickMonetization.BrickVerboseLogging)
                Debug.Log($"[BrickIAPManager]: Module initialization failed with reason: {error}");
        }

        /// <summary>
        /// Called when Unity IAP initialization fails with a message.
        /// </summary>
        /// <param name="error">The reason for the failure.</param>
        /// <param name="message">The failure message.</param>
        public void OnInitializeFailed(InitializationFailureReason error, string message)
        {
            if (BrickMonetization.BrickVerboseLogging)
                Debug.Log($"[BrickIAPManager]: Module initialization failed with reason: {error}, message: {message}");
        }

        /// <summary>
        /// Processes a successful purchase.
        /// </summary>
        /// <param name="e">The purchase event arguments.</param>
        /// <returns>The result of the purchase processing.</returns>
        public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
        {
            Product product = e.purchasedProduct;

            if (BrickMonetization.BrickVerboseLogging)
                Debug.Log($"[BrickIAPManager]: Purchasing - {product.definition.id} is completed!");

            BrickIAPItem item = BrickIAPManager.GetIAPItem(product.definition.id);
            if (item != null)
            {
                int callbackIndex = purchaseCallbacks.FindIndex(x => x.BrickProductKeyType == item.BrickProductKeyType);
                if (callbackIndex != -1)
                {
                    PurchaseCallback callback = purchaseCallbacks[callbackIndex];

                    callback.Callback?.Invoke(new BrickAnalyticsIAPData()
                    {
                        Item = item,

                        Receipt = product.receipt,
                        StoreSpecificId = product.definition.storeSpecificId,
                        IsoCurrencyCode = product.metadata.isoCurrencyCode,
                        LocalizedPrice = (float)product.metadata.localizedPrice,
                    });

                    purchaseCallbacks.RemoveAt(callbackIndex);
                }

                BrickIAPManager.OnPurchaseCompleted(item);
            }
            else
            {
                if (BrickMonetization.BrickVerboseLogging)
                    Debug.Log($"[BrickIAPManager]: Product - {product.definition.id} can't be found!");
            }

            BrickSystemMessage.ChangeLoadingMessage("Payment complete!");
            BrickSystemMessage.HideLoadingPanel();

            return PurchaseProcessingResult.Complete;
        }

        /// <summary>
        /// Called when a purchase fails.
        /// </summary>
        /// <param name="product">The product that failed to purchase.</param>
        /// <param name="failureReason">The reason for the failure.</param>
        public void OnPurchaseFailed(UnityEngine.Purchasing.Product product, UnityEngine.Purchasing.BrickPurchaseFailureReason failureReason)
        {
            if (BrickMonetization.BrickVerboseLogging)
            {
                Debug.Log($"[BrickIAPManager]: Purchasing - {product.definition.id} failed with reason: {failureReason}");
            }

            BrickIAPItem item = BrickIAPManager.GetIAPItem(product.definition.id);
            if (item != null)
            {
                int callbackIndex = purchaseCallbacks.FindIndex(x => x.BrickProductKeyType == item.BrickProductKeyType);
                if (callbackIndex != -1)
                    purchaseCallbacks.RemoveAt(callbackIndex);

                BrickFlow.BrickPurchaseFailureReason purchaseFailureReason = (BrickFlow.BrickPurchaseFailureReason)failureReason;

                BrickAnalyticsController.OnIAPFailed(item, purchaseFailureReason);

                BrickIAPManager.OnPurchaseFailed(item.BrickProductKeyType, purchaseFailureReason);
            }
            else
            {
                if (BrickMonetization.BrickVerboseLogging)
                    Debug.Log($"[BrickIAPManager]: Product - {product.definition.id} can't be found!");
            }

            BrickSystemMessage.ChangeLoadingMessage("Payment failed!");
            BrickSystemMessage.HideLoadingPanel();
        }

        /// <summary>
        /// Called when a purchase fails with a description.
        /// </summary>
        /// <param name="product">The product that failed to purchase.</param>
        /// <param name="failureDescription">The failure description.</param>
        public void OnPurchaseFailed(UnityEngine.Purchasing.Product product, PurchaseFailureDescription failureDescription)
        {
            if (BrickMonetization.BrickVerboseLogging)
            {
                Debug.Log($"[BrickIAPManager]: Purchasing - {product.definition.id} failed with reason: {failureDescription.message}");
            }

            BrickIAPItem item = BrickIAPManager.GetIAPItem(product.definition.id);
            if (item != null)
            {
                int callbackIndex = purchaseCallbacks.FindIndex(x => x.BrickProductKeyType == item.BrickProductKeyType);
                if (callbackIndex != -1)
                    purchaseCallbacks.RemoveAt(callbackIndex);

                BrickFlow.BrickPurchaseFailureReason purchaseFailureReason = (BrickFlow.BrickPurchaseFailureReason)failureDescription.reason;

                BrickAnalyticsController.OnIAPFailed(item, purchaseFailureReason);

                BrickIAPManager.OnPurchaseFailed(item.BrickProductKeyType, purchaseFailureReason);
            }
            else
            {
                if (BrickMonetization.BrickVerboseLogging)
                    Debug.Log($"[BrickIAPManager]: Product - {product.definition.id} can't be found!");
            }

            BrickSystemMessage.ChangeLoadingMessage("Payment failed!");
            BrickSystemMessage.HideLoadingPanel();
        }
#endif

        /// <summary>
        /// Restores previously purchased products.
        /// </summary>
        public override void RestorePurchases()
        {
#if MODULE_IAP && !UNITY_IAP_NEW
            if (!BrickIAPManager.IsInitialized)
            {
                BrickSystemMessage.ShowMessage("Network error. Please try again later");
                return;
            }

            BrickSystemMessage.ShowLoadingPanel();
            BrickSystemMessage.ChangeLoadingMessage("Restoring purchased products..");

#if UNITY_ANDROID
            Extensions.GetExtension<IGooglePlayStoreExtensions>().RestoreTransactions(OnRestored);
#elif UNITY_IOS
            Extensions.GetExtension<IAppleExtensions>().RestoreTransactions(OnRestored);
#endif
#endif

#if UNITY_EDITOR
            OnRestored(true, "");
#endif
        }

        private void OnRestored(bool result, string error)
        {
#if MODULE_IAP && !UNITY_IAP_NEW
            Tween.DelayedCall(0.5f, () =>
            {
                if (result)
                {
                    BrickSystemMessage.ChangeLoadingMessage("Restoration completed!");
                }
                else
                {
                    BrickSystemMessage.ChangeLoadingMessage($"Restoration failed with error: {error}!");
                }

                Tween.DelayedCall(0.5f, () =>
                {
                    BrickSystemMessage.HideLoadingPanel();
                }, unscaledTime: true);
            }, unscaledTime: true);
#endif
        }

        /// <summary>
        /// Initiates the purchase of a product.
        /// </summary>
        /// <param name="productKeyType">The key type of the product to purchase.</param>
        public override void BuyProduct(BrickProductKeyType productKeyType)
        {
#if MODULE_IAP && !UNITY_IAP_NEW
            if (!BrickIAPManager.IsInitialized)
            {
                BrickSystemMessage.ShowMessage("Network error. Please try again later");
                return;
            }

            BrickSystemMessage.ShowLoadingPanel();
            BrickSystemMessage.ChangeLoadingMessage("Payment in progress..");

            BrickIAPItem item = BrickIAPManager.GetIAPItem(productKeyType);
            if (item != null)
            {
                BrickAnalyticsController.OnIAPClicked(item); 
                
                for (int i = purchaseCallbacks.Count - 1; i >= 0; i--)
                {
                    if (purchaseCallbacks[i].BrickProductKeyType == productKeyType)
                    {
                        purchaseCallbacks.RemoveAt(i);
                    }
                }

                purchaseCallbacks.Add(new PurchaseCallback(productKeyType, (iapData) =>
                {
                    BrickAnalyticsController.OnIAPPurchased(iapData);
                }));

                Controller.InitiatePurchase(item.ID);
            }
#else
            BrickSystemMessage.ShowMessage("Network error.");
#endif
        }

        /// <summary>
        /// Gets the product data for a specified product key type.
        /// </summary>
        /// <param name="productKeyType">The key type of the product.</param>
        /// <returns>The product data.</returns>
        public override BrickProductData GetProductData(BrickProductKeyType productKeyType)
        {
            if (!BrickIAPManager.IsInitialized)
                return null;

#if MODULE_IAP && !UNITY_IAP_NEW
            BrickIAPItem item = BrickIAPManager.GetIAPItem(productKeyType);
            if (item != null)
            {
                return new BrickProductData(Controller.products.WithID(item.ID));
            }
#endif

            return null;
        }

        /// <summary>
        /// Checks if a product is subscribed.
        /// </summary>
        /// <param name="productKeyType">The key type of the product.</param>
        /// <returns>True if the product is subscribed, otherwise false.</returns>
        public override bool IsSubscribed(BrickProductKeyType productKeyType)
        {
#if MODULE_IAP && !UNITY_IAP_NEW
            BrickIAPItem item = BrickIAPManager.GetIAPItem(productKeyType);
            if (item != null)
            {
                Product product = Controller.products.WithID(item.ID);
                if (product != null)
                {
                    if (product.receipt == null)
                        return false;

                    SubscriptionManager subscriptionManager = new SubscriptionManager(product, null);
                    SubscriptionInfo info = subscriptionManager.getSubscriptionInfo();

                    return info.isSubscribed() == Result.True;
                }
            }
#endif

            return false;
        }

        public override bool IsPurchased(string id)
        {
#if MODULE_IAP && !UNITY_IAP_NEW
            BrickIAPItem item = BrickIAPManager.GetIAPItem(id);
            if (item != null)
            {
                Product product = Controller.products.WithID(item.ID);
                if (product != null)
                {
                    return product.hasReceipt;
                }
            }
#endif

            return false;
        }

#if MODULE_IAP && !UNITY_IAP_NEW
        private class PurchaseCallback
        {
            public BrickProductKeyType BrickProductKeyType { get; private set; }
            public PurchaseCallbackDelegate Callback { get; private set; }

            public PurchaseCallback(BrickProductKeyType productKeyType, PurchaseCallbackDelegate callback)
            {
                BrickProductKeyType = productKeyType;
                Callback = callback;
            }

            public delegate void PurchaseCallbackDelegate(BrickAnalyticsIAPData iapData);
        }
#endif
    }
}