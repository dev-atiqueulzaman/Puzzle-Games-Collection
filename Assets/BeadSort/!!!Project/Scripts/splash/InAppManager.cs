//using System;
//using UnityEngine;
//using Unity.Services.Core;
//using Unity.Services.Core.Environments;
//using UnityEngine.Purchasing;
//using UnityEngine.Purchasing.Extension;

//public class InAppManager : MonoBehaviour, IDetailedStoreListener
//{
//    public static InAppManager Instance;
//    private static IStoreController m_StoreController;
//    private static IExtensionProvider m_StoreExtensionProvider;
//    public static string AdsRemove = "removeads";
//    public static string UnLockfullBeads = "unlockfullbeads";
//    public string environment = "production";

//    void Start()
//    {
//        Instance = this;
//        try
//        {
//            var options = new InitializationOptions().SetEnvironmentName(environment);
//            UnityServices.InitializeAsync(options);
//            InitializePurchasing();
//        }
//        catch
//        {
//            // An error occurred during services initialization.
//        }
//    }

//    #region initialization

//    public void InitializePurchasing()
//    {
//        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
//        builder.AddProduct(AdsRemove, ProductType.NonConsumable);
//        builder.AddProduct(UnLockfullBeads, ProductType.NonConsumable);
//        UnityPurchasing.Initialize(this, builder);
//    }

//    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
//    {
//        m_StoreController = controller;
//        m_StoreExtensionProvider = extensions;
//    }

//    public void OnInitializeFailed(InitializationFailureReason error)
//    {
//        Debug.Log("OnInitializeFailed InitializationFailureReason:" + error);
//    }
//    public void OnInitializeFailed(InitializationFailureReason error, string message)
//    {
//        Debug.Log("OnInitializeFailed InitializationFailureReason:" + error + message);
//    }

//    #endregion

//    #region Purchasing

//    public void AdsRemovenonconsumable()
//    {
//        BuyProductID(AdsRemove);
//    }

//    public void UnlockFullBeadsnonconsumable()
//    {
//        BuyProductID(UnLockfullBeads);
//    }

//    void BuyProductID(string productId)
//    {
//        Product product = m_StoreController.products.WithID(productId);
//        if (product != null && product.availableToPurchase)
//        {
//            m_StoreController.InitiatePurchase(product);
//        }
//        else
//        {
//            Debug.Log("BuyProductID: FAIL. Not purchasing product, either is not found or is not available for purchase");
//        }
//    }

//    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
//    {
//        if (String.Equals(args.purchasedProduct.definition.id, UnLockfullBeads, StringComparison.Ordinal))
//        {
//            PlayerPrefs.SetInt("ItemUnlocked_0", 1);
//            PlayerPrefs.SetInt("ItemUnlocked_1", 1);
//            PlayerPrefs.SetInt("ItemUnlocked_2", 1);
//            PlayerPrefs.SetInt("ItemUnlocked_3", 1);
//            PlayerPrefs.SetInt("ItemUnlocked_4", 1);
//            PlayerPrefs.SetInt("ItemUnlocked_5", 1);
//            PlayerPrefs.SetInt("ItemUnlocked_6", 1);
//            PlayerPrefs.SetInt("ItemUnlocked_7", 1);
//            PlayerPrefs.SetInt("ItemUnlocked_8", 1);
//            PlayerPrefs.SetInt("ItemUnlocked_9", 1);
//            PlayerPrefs.SetInt("ItemUnlocked_10", 1);
//            PlayerPrefs.SetInt("ItemUnlocked_11", 1);
//            PlayerPrefs.SetInt("ItemUnlocked_12", 1);
//            PlayerPrefs.SetInt("ItemUnlocked_13", 1);
//            PlayerPrefs.SetInt("ItemUnlocked_14", 1);
//            PlayerPrefs.SetInt("ItemUnlocked_15", 1);
//            PlayerPrefs.SetInt("ItemUnlocked_16", 1);
//            MenuManager._instance.UpdateUI();
//        }
//        else if (String.Equals(args.purchasedProduct.definition.id, AdsRemove, StringComparison.Ordinal))
//        {
//            PlayerPrefs.SetInt("RemoveAds", 1);
//           // AdsManager.Instance.HideBanner();
//        }
//        else
//        {
//            Debug.Log(string.Format("ProcessPurchase: FAIL. Unrecognized product: '{0}'", args.purchasedProduct.definition.id));
//        }
//        return PurchaseProcessingResult.Complete;
//    }

//    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
//    {
//        Debug.Log(string.Format("OnPurchaseFailed: FAIL. Product: '{0}', PurchaseFailureReason: {1}", product.definition.storeSpecificId, failureReason));
//    }

//    public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
//    {
//        Debug.Log(string.Format("OnPurchaseFailed: FAIL. Product: '{0}', PurchaseFailureReason: {1}", product.definition.storeSpecificId, failureDescription));
//    }

//    #endregion

//}