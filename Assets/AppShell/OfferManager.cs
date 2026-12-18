using System;
using UnityEngine;

/// <summary>
/// Decides when to offer the Starter Pack, with caps so it never nags:
/// only back at the hub after playing, never for subscribers, not before the 2nd game return,
/// at most 3 times in total and at most once every 24 hours. Needs a store price first.
/// All keys are new, so nothing in existing saves changes.
/// </summary>
public static class OfferManager
{
    private const string ReturnsKey = "offer_hub_returns";
    private const string ShownKey = "offer_starter_shown";
    private const string LastShownKey = "offer_last_shown_ticks";

    private const int MinReturns = 2;
    private const int MaxShown = 3;
    private const int CooldownHours = 24;

    private static bool playedThisSession;

    /// <summary>Call when any game scene loads.</summary>
    public static void NoteGamePlayed()
    {
        playedThisSession = true;
    }

    /// <summary>True while the Starter Pack is still on sale for this player.</summary>
    public static bool StarterAvailable => !HubStore.StarterPackBought && !HubStore.IsSubscribed;

    /// <summary>Call when the hub appears. Opens the Deals tab if an offer is due.</summary>
    public static void OnHubShown()
    {
        if (!playedThisSession) return;
        playedThisSession = false;

        int returns = PlayerPrefs.GetInt(ReturnsKey, 0) + 1;
        PlayerPrefs.SetInt(ReturnsKey, returns);
        PlayerPrefs.Save();

        if (!StarterAvailable) return;
        if (returns < MinReturns) return;
        if (PlayerPrefs.GetInt(ShownKey, 0) >= MaxShown) return;
        if (!CooldownPassed()) return;
        // No price means the store is offline or the product is missing: stay quiet
        if (string.IsNullOrEmpty(HubStore.PriceOf(HubStore.StarterPackId))) return;
        if (StorePanel.IsOpen) return;

        PlayerPrefs.SetInt(ShownKey, PlayerPrefs.GetInt(ShownKey, 0) + 1);
        PlayerPrefs.SetString(LastShownKey, DateTime.UtcNow.Ticks.ToString());
        PlayerPrefs.Save();

        FirebaseManager.LogEvent("offer_starter_shown");
        StorePanel.Show(StorePanel.Tab.Deals);
    }

    private static bool CooldownPassed()
    {
        if (!long.TryParse(PlayerPrefs.GetString(LastShownKey, ""), out long ticks)) return true;
        var elapsed = DateTime.UtcNow - new DateTime(ticks, DateTimeKind.Utc);
        // A negative span means the clock moved back: treat the cooldown as not over
        return elapsed >= TimeSpan.FromHours(CooldownHours);
    }
}
