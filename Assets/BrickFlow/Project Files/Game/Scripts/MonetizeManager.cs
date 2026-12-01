//using SolarEngine;
using CoppraGames;
using Firebase.Analytics;
using System;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Security;


public class MonetizeManager : MonoBehaviour/*, IDetailedStoreListener*/
{
	//public static MonetizeManager Instance;
	//private static IStoreController m_StoreController;
	//private static IExtensionProvider m_StoreExtensionProvider;
	//public string environment = "production";

	//public static string No_AD = "no_ads";
	//public static string Coin_1K = "coins_1k";
	//public static string Coin_5K = "coins_5k";
	//public static string Coin_10K = "coins_10k";
	//public static string Starter_Pack = "starter_pack";
	//public static string PU_Pack = "pu_pack";
	//public static string RoyalPassOffer = "rp_offer";

	//public string coin_1kPrice = string.Empty;
	//public string coin_5kPrice = string.Empty;
	//public string coin_10kPrice = string.Empty;
	//public string starter_packPrice = string.Empty;
	//public string pu_packPrice = string.Empty;
	//public string noAdPrice = string.Empty;
	//public string royalPassPrice = string.Empty;


	async void Awake()
	{
		//if (Instance == null)
		//{
		//	Instance = this;
		//	DontDestroyOnLoad(this);
		//}
		//var options = new InitializationOptions().SetEnvironmentName(environment);
		//await UnityServices.InitializeAsync(options);
		//InitializePurchasing();
	}

	public void InitializePurchasing()
	{
		if (!IsInitialized())
		{
			//ConfigurationBuilder configurationBuilder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
			//configurationBuilder.AddProduct(Coin_1K, BrickProductType.Consumable);
			//configurationBuilder.AddProduct(Coin_5K, BrickProductType.Consumable);
			//configurationBuilder.AddProduct(Coin_10K, BrickProductType.Consumable);
			//configurationBuilder.AddProduct(Starter_Pack, BrickProductType.NonConsumable);
			//configurationBuilder.AddProduct(PU_Pack, BrickProductType.Consumable);
			//configurationBuilder.AddProduct(No_AD, BrickProductType.NonConsumable);
			//configurationBuilder.AddProduct(RoyalPassOffer, BrickProductType.Subscription);
			//UnityPurchasing.Initialize(this, configurationBuilder);
		}
	}

	private bool IsInitialized()
	{
		//return m_StoreController != null && m_StoreExtensionProvider != null;
		return false;
	}

	/// <summary>
	/// Returns the localized price string for a product as set in the store dashboard
	/// (e.g. "$2.99", "£1.99", "₩3,300"). Returns an empty string when the store
	/// is not yet initialized or the product cannot be found.
	/// Called by VIPOfferPanel.BuildSubscribeLabel() so no price is ever hardcoded in UI.
	/// </summary>
	public string GetLocalizedPrice(string productId)
	{
		//if (m_StoreController == null) return string.Empty;

		//Product product = m_StoreController.products.WithID(productId);
		//if (product == null) return string.Empty;

		//return product.metadata.localizedPriceString ?? string.Empty;
		return string.Empty;
    }

	public void Buy1KCoins()
	{
		//BuyProductID(Coin_1K);
	}

	public void Buy5KCoins()
	{
		//BuyProductID(Coin_5K);
	}

	public void Buy10KCoins()
	{
		//(Coin_10K);
	}

	public void BuyStarterPack()
	{
		//BuyProductID(Starter_Pack);
	}

	public void BuyPuPack()
	{
		//BuyProductID(PU_Pack);
	}

	public void BuyNoAd()
	{
		//BuyProductID(No_AD);
	}

	public void BuyRoyalPass()
	{
		//BuyProductID(RoyalPassOffer);
	}

	private void BuyProductID(string productId)
	{
		//if (IsInitialized())
		//{
		//	Product product = m_StoreController.products.WithID(productId);
		//	if (product != null && product.availableToPurchase)
		//	{
		//		Debug.Log($"Purchasing product asychronously: '{product.definition.id}'");
		//		m_StoreController.InitiatePurchase(product);
		//	}
		//	else
		//	{
		//		Debug.Log("BuyProductID: FAIL. Not purchasing product, either is not found or is not available for purchase");
		//	}
		//}
		//else
		//{
		//	Debug.Log("BuyProductID FAIL. Not initialized.");
		//}
	}

	public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
	{
		//Debug.Log("OnInitialized: PASS InApp");
		//m_StoreController = controller;
		//m_StoreExtensionProvider = extensions;

		//coin_1kPrice = GetLocalizedPrice(Coin_1K);
		//coin_5kPrice = GetLocalizedPrice(Coin_5K);
		//coin_10kPrice = GetLocalizedPrice(Coin_10K);
		//starter_packPrice = GetLocalizedPrice(Starter_Pack);
		//pu_packPrice = GetLocalizedPrice(PU_Pack);
		//noAdPrice = GetLocalizedPrice(No_AD);
		//royalPassPrice = GetLocalizedPrice(RoyalPassOffer);
	}

	public void OnInitializeFailed(InitializationFailureReason error)
	{
		//Debug.Log("OnInitializeFailed InitializationFailureReason:" + error);
	}

	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
	{
		Debug.Log("ProcessPurchase");
		Product purchasedProduct = args.purchasedProduct;

		if (!IsPurchaseReceiptValid(purchasedProduct))
		{
			//Debug.Log("Purchase rejected. Invalid receipt: " + purchasedProduct.definition.id);
			//FirebaseManager.LogEvent("purchase_receipt_failed");
			//SolarEngineAdsManager.Instance.TrackIapPurchase(
			//    orderId: string.IsNullOrEmpty(purchasedProduct.transactionID)
			//        ? Guid.NewGuid().ToString()
			//        : purchasedProduct.transactionID,
			//    productId: purchasedProduct.definition.id,
			//    productName: purchasedProduct.metadata.localizedTitle,
			//    payAmount: (double)purchasedProduct.metadata.localizedPrice,
			//    currencyCode: string.IsNullOrEmpty(purchasedProduct.metadata.isoCurrencyCode)
			//        ? "USD"
			//        : purchasedProduct.metadata.isoCurrencyCode,
			//    quantity: 1,
			//    payType: "googleplay",
			//    success: false
			//);

			return PurchaseProcessingResult.Complete;
		}

		//Debug.Log("Purchase Successful. Valid receipt: " + purchasedProduct.definition.id);
		//if (string.Equals(args.purchasedProduct.definition.id, Coin_1K, StringComparison.Ordinal))
		//{
		//	Debug.Log($"ProcessPurchase: PASS. Product: '{args.purchasedProduct.definition.id}'");
		//	addCoins(1000);
		//	FirebaseManager.LogEvent("purchased_1k_coin");
		//}
		//else if (string.Equals(args.purchasedProduct.definition.id, Coin_5K, StringComparison.Ordinal))
		//{
		//	addCoins(5000);
		//	FirebaseManager.LogEvent("purchased_5k_coin");
		//}
		//else if (string.Equals(args.purchasedProduct.definition.id, Coin_10K, StringComparison.Ordinal))
		//{
		//	addCoins(10000);
		//	FirebaseManager.LogEvent("purchased_10k_coin");
		//}
		//else if (string.Equals(args.purchasedProduct.definition.id, Starter_Pack, StringComparison.Ordinal))
		//{
		//	BrickFlow.BrickPUController.AddPowerUp(BrickFlow.BrickPUType.FreezeTimer, 5);
		//	BrickFlow.BrickPUController.AddPowerUp(BrickFlow.BrickPUType.Hammer, 5);
		//	BrickFlow.BrickPUController.AddPowerUp(BrickFlow.BrickPUType.Magnet, 5);
		//	addCoins(400);
		//	BrickFlow.BrickLivesSystem.EnableInfiniteMode(120 * 60);
		//	PlayerPrefs.SetInt("RemoveAds", 1);
		//	AdsAdapter._remove_ads = true;
		//	Prefs.RemoveAds = true;
		//	AdsAdapter.hideBanner();
		//	FirebaseManager.LogEvent("purchased_st_pack");
		//}
		//else if (string.Equals(args.purchasedProduct.definition.id, PU_Pack, StringComparison.Ordinal))
		//{
		//	BrickFlow.BrickPUController.AddPowerUp(BrickFlow.BrickPUType.FreezeTimer, 5);
		//	BrickFlow.BrickPUController.AddPowerUp(BrickFlow.BrickPUType.Hammer, 5);
		//	BrickFlow.BrickPUController.AddPowerUp(BrickFlow.BrickPUType.Magnet, 5);
		//	FirebaseManager.LogEvent("purchased_pu_pack");
		//}
		//else if (string.Equals(args.purchasedProduct.definition.id, No_AD, StringComparison.Ordinal))
		//{
		//	BrickFlow.BrickLivesSystem.RefillLifes();
		//	addCoins(400);
		//	PlayerPrefs.SetInt("RemoveAds", 1);
		//	AdsAdapter._remove_ads = true;
		//	Prefs.RemoveAds = true;
		//	AdsAdapter.hideBanner();
		//	BrickFlow.BrickIAPManager.OnPurchaseCompleted(BrickFlow.BrickIAPManager.GetIAPItem(args.purchasedProduct.definition.id));

		//	FirebaseManager.LogEvent("purchased_no_ads");
		//}
		//else if (string.Equals(args.purchasedProduct.definition.id, RoyalPassOffer, StringComparison.Ordinal))
		//{
		//	BrickFlow.BrickPUController.AddPowerUp(BrickFlow.BrickPUType.FreezeTimer, 50);
		//	BrickFlow.BrickPUController.AddPowerUp(BrickFlow.BrickPUType.Hammer, 50);
		//	BrickFlow.BrickPUController.AddPowerUp(BrickFlow.BrickPUType.Magnet, 50);
		//	BrickFlow.BrickLivesSystem.RefillLifes();
		//	addCoins(50000);
		//	PlayerPrefs.SetInt("RemoveAds", 1);
		//	AdsAdapter._remove_ads = true;
		//	Prefs.RemoveAds = true;
		//	AdsAdapter.hideBanner();
		//	Main.instance.HideRoyalePassPanel();
		//	FirebaseManager.LogEvent("purchased_royal_pass");
		//}
		//else
		//{
		//	Debug.Log($"ProcessPurchase: FAIL. Unrecognized product: '{args.purchasedProduct.definition.id}'");
		//}

		//// ⭐ SolarEngine tracking (single place)
		//var p = args.purchasedProduct;

		//string orderId = string.IsNullOrEmpty(p.transactionID)
		//	? Guid.NewGuid().ToString()
		//	: p.transactionID;

		//double price = (double)p.metadata.localizedPrice;

		//string currency = string.IsNullOrEmpty(p.metadata.isoCurrencyCode)
		//	? "USD"
		//	: p.metadata.isoCurrencyCode;

		//// THIS is what makes Firebase show Purchase revenue
		//Firebase.Analytics.FirebaseAnalytics.LogEvent(Firebase.Analytics.FirebaseAnalytics.EventPurchase,
		//	new Parameter(Firebase.Analytics.FirebaseAnalytics.ParameterTransactionID, orderId),
		//	new Parameter(Firebase.Analytics.FirebaseAnalytics.ParameterCurrency, currency),
		//	new Parameter(Firebase.Analytics.FirebaseAnalytics.ParameterValue, price),

		//	// optional but useful
		//	new Parameter("item_id", p.definition.id),
		//	new Parameter("item_name", p.metadata.localizedTitle)
		//);

		//// This tracks the purchase in SolarEngine.
		////SolarEngineAdsManager.Instance.TrackIapPurchase(
		////	orderId: orderId,
		////	productId: p.definition.id,
		////	productName: p.metadata.localizedTitle,
		////	payAmount: (double)p.metadata.localizedPrice,
		////	currencyCode: currency,
		////	quantity: 1,
		////	payType: "googleplay",
		////	success: true
		////);

		return PurchaseProcessingResult.Complete;
	}

	private void addCoins(int rewardCoins)
	{
		BrickFlow.BrickCurrencyController.Add(BrickFlow.BrickCurrencyType.Coins, rewardCoins);
	}

	// Purchase Validation Method
	private bool IsPurchaseReceiptValid(Product product)
	{
		//#if UNITY_ANDROID && !UNITY_EDITOR
		//		try
		//		{
		//			var validator = new CrossPlatformValidator(
		//				GooglePlayTangle.Data(),
		//				null,
		//				Application.identifier
		//			);

		//			var receipts = validator.Validate(product.receipt);

		//			foreach (var receipt in receipts)
		//			{
		//				if (receipt.productID == product.definition.id)
		//				{
		//					Debug.Log("IAP receipt valid: " + receipt.productID);
		//					return true;
		//				}
		//			}

		//			Debug.LogError("IAP receipt valid but product id mismatch: " + product.definition.id);
		//			return false;
		//		}
		//		catch (IAPSecurityException ex)
		//		{
		//			Debug.LogError("Invalid IAP receipt: " + ex.Message);
		//			return false;
		//		}
		//#else
		//		// For Editor testing only.
		//		Debug.Log("Skipping receipt validation outside Android device build.");
		//		return true;
		//#endif
		return false;
	}

	public void OnPurchaseFailed(Product product/*, BrickPurchaseFailureReason failureReason*/)
	{
	//	Debug.Log($"OnPurchaseFailed: FAIL. Product: '{product.definition.storeSpecificId}', BrickPurchaseFailureReason: {failureReason}");
	}

	public void OnInitializeFailed(InitializationFailureReason error, string message)
	{
		//ignore
	}

	public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
	{
		//ignore
	}
}
