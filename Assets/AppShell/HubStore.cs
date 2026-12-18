using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;

/// <summary>
/// The single in-app store for the hub and every game: Remove Ads, coin packs and subscriptions.
/// Product IDs must match Play Console exactly. "no_ads" is the live product and must never change.
/// </summary>
public static class HubStore
{
    public const string NoAdsId = "no_ads";
    public const string Coins1kId = "coins_1k";
    public const string Coins5kId = "coins_5k";
    public const string Coins10kId = "coins_10k";
    public const string SubWeeklyId = "sub_weekly";
    public const string SubMonthlyId = "sub_monthly";
    public const string SubYearlyId = "sub_yearly";

    public const string Coins25kId = "coins_25k";
    public const string Coins60kId = "coins_60k";
    public const string BoostersSmallId = "boosters_small";
    public const string BoostersLargeId = "boosters_large";
    // One-time offers (non-consumable so the store itself enforces "once")
    public const string StarterPackId = "pack_starter";
    public const string NoAdsPlusId = "noads_plus";

    public const int StarterCoins = 3000;
    public const int StarterBoosters = 3;
    public const int NoAdsPlusCoins = 5000;
    public const int SmallBoosters = 5;
    public const int LargeBoosters = 15;

    private const string StarterGrantedKey = "starter_granted";
    private const string NoAdsPlusGrantedKey = "noads_plus_granted";
    private const string SubActiveKey = "sub_active";
    private const string SubVerifiedKey = "sub_verified_ticks";
    // A subscriber stays ad-free this long without the store confirming (offline play)
    private const int OfflineGraceDays = 7;

    private static readonly string[] SubIds = { SubWeeklyId, SubMonthlyId, SubYearlyId };

    private static readonly Dictionary<string, int> CoinPacks = new Dictionary<string, int>
    {
        { Coins1kId, 1000 },
        { Coins5kId, 5000 },
        { Coins10kId, 10000 },
        { Coins25kId, 25000 },
        { Coins60kId, 60000 },
    };

    private static StoreController store;
    private static bool connected;
    private static bool connecting;
    private static readonly HashSet<string> handledTransactions = new HashSet<string>();

    public static event Action Changed;
    // Short player-facing result such as "Purchase complete"
    public static event Action<string> Message;

    public static bool OwnsNoAds => Prefs.RemoveAds;

    public static bool StarterPackBought => PlayerPrefs.GetInt(StarterGrantedKey, 0) == 1;

    public static bool IsSubscribed
    {
        get
        {
            if (PlayerPrefs.GetInt(SubActiveKey, 0) != 1) return false;
            if (!long.TryParse(PlayerPrefs.GetString(SubVerifiedKey, ""), out long ticks)) return false;
            long age = DateTime.UtcNow.Ticks - ticks;
            // A negative age means the device clock was moved back
            return age >= 0 && age <= TimeSpan.FromDays(OfflineGraceDays).Ticks;
        }
    }

    // True when the player has paid to remove ads in any way
    public static bool AdFree => OwnsNoAds || IsSubscribed;

    public static bool IsReady => connected;

    public static int CoinsIn(string productId) => CoinPacks.TryGetValue(productId, out int amount) ? amount : 0;

    // Localised price once the store has answered, otherwise empty
    public static string PriceOf(string productId)
    {
        var product = connected ? store.GetProductById(productId) : null;
        return product != null ? product.metadata.localizedPriceString : "";
    }

    public static string Price => PriceOf(NoAdsId);

    /// <summary>Call once at app start so prices and owned products are ready before a panel opens.</summary>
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
                store.OnPurchaseFailed += order =>
                {
                    Debug.LogWarning("Purchase failed: " + order.Details);
                    Message?.Invoke("Purchase not completed");
                };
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

            var products = new List<ProductDefinition>
            {
                new ProductDefinition(NoAdsId, ProductType.NonConsumable),
                new ProductDefinition(NoAdsPlusId, ProductType.NonConsumable),
                new ProductDefinition(StarterPackId, ProductType.NonConsumable),
                new ProductDefinition(BoostersSmallId, ProductType.Consumable),
                new ProductDefinition(BoostersLargeId, ProductType.Consumable),
            };
            foreach (var pack in CoinPacks.Keys)
                products.Add(new ProductDefinition(pack, ProductType.Consumable));
            foreach (var sub in SubIds)
                products.Add(new ProductDefinition(sub, ProductType.Subscription));
            store.FetchProducts(products);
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

    public static void BuyNoAds() => Buy(NoAdsId);

    public static void Buy(string productId)
    {
        if (productId == NoAdsId && OwnsNoAds) return;
        if (productId == StarterPackId && StarterPackBought) return;
        if (!connected)
        {
            Connect();
            Message?.Invoke("Store not ready, try again in a moment");
            return;
        }

        if (store.GetProductById(productId) == null)
        {
            Message?.Invoke("This item is not available yet");
            return;
        }

        store.PurchaseProduct(productId);
    }

    public static void Restore()
    {
        if (!connected)
        {
            Connect();
            Message?.Invoke("Store not ready, try again in a moment");
            return;
        }

        store.RestoreTransactions((success, error) =>
        {
            if (success)
            {
                store.FetchPurchases();
                Message?.Invoke("Purchases restored");
            }
            else
            {
                Debug.LogWarning("Restore failed: " + error);
                Message?.Invoke("Could not restore purchases");
            }
        });
    }

    private const string DripDayKey = "sub_drip_day";

    /// <summary>
    /// Premium perk: one of every booster, once per calendar day (UTC). Safe to call often.
    /// Returns true when boosters were added.
    /// </summary>
    public static bool ClaimDailyDrip()
    {
        if (!IsSubscribed) return false;

        int today = (int)(DateTime.UtcNow.Date - new DateTime(2020, 1, 1)).TotalDays;
        if (PlayerPrefs.GetInt(DripDayKey, -1) == today) return false;

        PlayerPrefs.SetInt(DripDayKey, today);
        PlayerPrefs.Save();
        BoosterWallet.AddAll(1);
        FirebaseManager.LogEvent("premium_daily_boosters");
        Message?.Invoke("Premium: daily boosters added!");
        return true;
    }

    /// <summary>Applies the saved subscription state to the ads switch at app start.</summary>
    public static void ApplySavedState()
    {
        AdsAdapter.isSubscribed = IsSubscribed;
    }

    private static string FirstProduct(Order order)
    {
        foreach (var item in order.CartOrdered.Items())
            return item.Product.definition.id;
        return null;
    }

    private static void OnPending(PendingOrder order)
    {
        string id = FirstProduct(order);
        if (id == null) return;

        // The same pending order can arrive from the event and from a purchase fetch
        string transaction = order.Info.TransactionID;
        if (!string.IsNullOrEmpty(transaction) && !handledTransactions.Add(transaction))
        {
            store.ConfirmPurchase(order);
            return;
        }

        FirebaseManager.LogEvent("iap_" + id);

        if (id == NoAdsId)
        {
            GrantNoAds();
            Message?.Invoke("Ads removed. Thank you!");
        }
        else if (CoinPacks.TryGetValue(id, out int coins))
        {
            DataSaver.AddCoins(coins);
            Message?.Invoke(coins + " coins added!");
            Changed?.Invoke();
        }
        else if (id == BoostersSmallId || id == BoostersLargeId)
        {
            BoosterWallet.AddAll(id == BoostersSmallId ? SmallBoosters : LargeBoosters);
            Message?.Invoke("Boosters added!");
            Changed?.Invoke();
        }
        else if (id == StarterPackId)
        {
            GrantOnce(StarterGrantedKey, () =>
            {
                DataSaver.AddCoins(StarterCoins);
                BoosterWallet.AddAll(StarterBoosters);
            });
            Message?.Invoke("Starter Pack added!");
            Changed?.Invoke();
        }
        else if (id == NoAdsPlusId)
        {
            GrantNoAds();
            GrantOnce(NoAdsPlusGrantedKey, () => DataSaver.AddCoins(NoAdsPlusCoins));
            Message?.Invoke("Ads removed + coins added!");
            Changed?.Invoke();
        }
        else if (Array.IndexOf(SubIds, id) >= 0)
        {
            SetSubscribed(true);
            Message?.Invoke("Premium active. Thank you!");
        }
        else
        {
            return;
        }

        store.ConfirmPurchase(order);
    }

    private static void OnPurchases(Orders orders)
    {
        bool subscribed = false;

        foreach (var order in orders.ConfirmedOrders)
        {
            string id = FirstProduct(order);
            if (id == NoAdsId || id == NoAdsPlusId) GrantNoAds();
            else if (id == StarterPackId) PlayerPrefs.SetInt(StarterGrantedKey, 1);
            else if (Array.IndexOf(SubIds, id) >= 0) subscribed = true;
        }

        foreach (var order in orders.PendingOrders)
        {
            if (Array.IndexOf(SubIds, FirstProduct(order)) >= 0) subscribed = true;
            OnPending(order);
        }

        // The store lists only current subscriptions, so no entry means it has ended
        SetSubscribed(subscribed);
    }

    // Grants a reward only once per install, so restores never pay twice
    private static void GrantOnce(string key, Action grant)
    {
        if (PlayerPrefs.GetInt(key, 0) == 1) return;
        PlayerPrefs.SetInt(key, 1);
        PlayerPrefs.Save();
        grant();
    }

    private static void GrantNoAds()
    {
        Prefs.RemoveAds = true;
        PlayerPrefs.SetInt("RemoveAds", 1);
        PlayerPrefs.Save();
        AdsAdapter._remove_ads = true;
        if (AdsAdapter._self != null) AdsAdapter.hideBanner();
        Changed?.Invoke();
    }

    private static void SetSubscribed(bool active)
    {
        PlayerPrefs.SetInt(SubActiveKey, active ? 1 : 0);
        PlayerPrefs.SetString(SubVerifiedKey, DateTime.UtcNow.Ticks.ToString());
        PlayerPrefs.Save();
        AdsAdapter.isSubscribed = active;
        if (active && AdsAdapter._self != null) AdsAdapter.hideBanner();
        if (active) ClaimDailyDrip();
        Changed?.Invoke();
    }
}
