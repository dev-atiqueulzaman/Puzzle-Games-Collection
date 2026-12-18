using System;
using UnityEngine;

/// <summary>
/// Booster stock shared by every game. Counts live in PlayerPrefs under new "boosters_*" keys,
/// so no existing save key changes. Games call Count/TryUse; the store and ads call Add.
/// </summary>
public static class BoosterWallet
{
    public enum Type { Hint, Undo, Shuffle, Hammer, Magnet, Freeze, ExtraSlot }

    private const string KeyPrefix = "boosters_";

    // Raised whenever any count changes so booster buttons can refresh their badge
    public static event Action Changed;

    public static int Count(Type type) => PlayerPrefs.GetInt(KeyPrefix + type, 0);

    public static void Add(Type type, int amount)
    {
        if (amount <= 0) return;
        PlayerPrefs.SetInt(KeyPrefix + type, Count(type) + amount);
        PlayerPrefs.Save();
        Changed?.Invoke();
    }

    /// <summary>Adds the same amount of every booster type, used by packs and bundles.</summary>
    public static void AddAll(int amountEach)
    {
        foreach (Type type in Enum.GetValues(typeof(Type)))
            PlayerPrefs.SetInt(KeyPrefix + type, Count(type) + amountEach);
        PlayerPrefs.Save();
        Changed?.Invoke();
    }

    /// <summary>Spends one booster. Returns false when none are left.</summary>
    public static bool TryUse(Type type)
    {
        int count = Count(type);
        if (count <= 0) return false;
        PlayerPrefs.SetInt(KeyPrefix + type, count - 1);
        PlayerPrefs.Save();
        Changed?.Invoke();
        return true;
    }

    public static string DisplayName(Type type)
    {
        return type == Type.ExtraSlot ? "Extra Slot" : type.ToString();
    }

    /// <summary>
    /// Call when a player needs a booster and has none. Opens the Get More popup
    /// (ad, coins or a pack). onGranted runs if the player gets one and should use it now.
    /// </summary>
    public static void RequestMore(Type type, Action onGranted = null)
    {
        StorePanel.ShowGetMore(type, onGranted);
    }
}
