using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;

/// <summary>
/// Remove Ads purchase and restore for the main menu. Handles only the "no_ads" product.
/// </summary>
public static class HubStore
{
    private const string NoAdsId = "no_ads";

    private static StoreController store;
    private static bool connected;
    private static bool connecting;

    public static event Action Changed;

    public static bool OwnsNoAds => Prefs.RemoveAds;

    // Localised price once the store has answered, otherwise empty
    public static string Price
    {
        get
        {
            var product = connected ? store.GetProductById(NoAdsId) : null;
            return product != null ? product.metadata.localizedPriceString : "";
        }
    }

    public static async void Connect()
    {
        if (connected || connecting) return;
        connecting = true;

        try
        {
            if (store == null)
            {
                store = UnityIAPServices.StoreController();
                store.OnPurchasePending += OnPending;
                store.OnPurchaseConfirmed += _ => { };
                store.OnPurchaseFailed += order => Debug.LogWarning("Purchase failed: " + order.Details);
                store.OnProductsFetched += _ =>
                {
                    Changed?.Invoke();
                    store.FetchPurchases();
                };
                store.OnProductsFetchFailed += failure => Debug.LogWarning("Products not fetched: " + failure.FailureReason);
                store.OnPurchasesFetched += OnPurchases;
                store.OnPurchasesFetchFailed += failure => Debug.LogWarning("Purchases not fetched: " + failure.Message);
                store.OnStoreDisconnected += _ => connected = false;
            }

            await store.Connect();
            connected = true;
            store.FetchProducts(new List<ProductDefinition> { new ProductDefinition(NoAdsId, ProductType.NonConsumable) });
        }
        catch (Exception e)
        {
            Debug.LogWarning("Store unavailable: " + e.Message);
        }
        finally
        {
            connecting = false;
        }
    }

    public static void BuyNoAds()
    {
        if (OwnsNoAds) return;
        if (!connected)
        {
            Connect();
            return;
        }
        store.PurchaseProduct(NoAdsId);
    }

    public static void Restore()
    {
        if (!connected)
        {
            Connect();
            return;
        }
        store.RestoreTransactions((success, error) =>
        {
            if (success) store.FetchPurchases();
            else Debug.LogWarning("Restore failed: " + error);
        });
    }

    private static bool IsNoAds(Order order)
    {
        foreach (var item in order.CartOrdered.Items())
            if (item.Product.definition.id == NoAdsId) return true;
        return false;
    }

    private static void OnPending(PendingOrder order)
    {
        if (!IsNoAds(order)) return;
        Grant();
        store.ConfirmPurchase(order);
    }

    private static void OnPurchases(Orders orders)
    {
        foreach (var order in orders.ConfirmedOrders)
            if (IsNoAds(order)) Grant();
        foreach (var order in orders.PendingOrders)
            OnPending(order);
    }

    private static void Grant()
    {
        Prefs.RemoveAds = true;
        PlayerPrefs.SetInt("RemoveAds", 1);
        PlayerPrefs.Save();
        AdsAdapter._remove_ads = true;
        if (AdsAdapter._self != null) AdsAdapter.hideBanner();
        Changed?.Invoke();
    }
}
