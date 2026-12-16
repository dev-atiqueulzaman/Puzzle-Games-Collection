using UnityEngine;

// True for the whole first app launch of a new player, false ever after.
public static class FirstSession
{
    private const string SeenKey = "hub_seen";
    private static bool? isFirst;

    public static bool IsNewPlayer
    {
        get
        {
            if (isFirst == null)
            {
                // Players from before this key existed have saved progress, or an install that was updated
                isFirst = !PlayerPrefs.HasKey(SeenKey) && !PlayerPrefs.HasKey("Coins")
                    && !PlayerPrefs.HasKey("LevelIndex") && !WasUpdated();
                PlayerPrefs.SetInt(SeenKey, 1);
                PlayerPrefs.Save();
            }
            return isFirst.Value;
        }
    }

    private static bool WasUpdated()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
            using var manager = activity.Call<AndroidJavaObject>("getPackageManager");
            using var info = manager.Call<AndroidJavaObject>("getPackageInfo", Application.identifier, 0);
            return info.Get<long>("firstInstallTime") != info.Get<long>("lastUpdateTime");
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("[FirstSession] " + e.Message);
        }
#endif
        return false;
    }
}
