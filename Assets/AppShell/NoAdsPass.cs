using System;
using UnityEngine;

// A temporary "no ads" reward: banner, interstitial and app-open ads are off until it runs out.
// Rewarded ads are not affected, and it is separate from the Remove Ads purchase.
public static class NoAdsPass
{
    private const string UntilKey = "no_ads_until";
    private const int MaxDays = 1;

    public static bool Active
    {
        get
        {
            if (!long.TryParse(PlayerPrefs.GetString(UntilKey, ""), out long until)) return false;
            long left = until - DateTime.UtcNow.Ticks;
            // More time left than was ever granted means the device clock was moved back
            return left > 0 && left <= TimeSpan.FromDays(MaxDays).Ticks;
        }
    }

    public static void Grant()
    {
        PlayerPrefs.SetString(UntilKey, DateTime.UtcNow.AddDays(MaxDays).Ticks.ToString());
        PlayerPrefs.Save();
        if (AdsAdapter._self != null) AdsAdapter.hideBanner();
    }
}
