using UnityEngine;

public static class DataSaver
{
    private const string CoinsKey = "Coins";
    private const string MusicKey = "CanPlayMusic";
    private const string SoundKey = "CanPlaySounds";
    // Same key the Brick Flow vibration button already uses
    private const string VibrationKey = "HAPTIC_STATE";
    private const string MusicVolumeKey = "MusicVolume";
    private const string SoundVolumeKey = "SoundVolume";

    private const int DefaultCoins = 0;
    private const int Enabled = 1;
    private const int Disabled = 0;

    public static event System.Action<int, int> CoinsChanged;

    public static void SetCoins(int value)
    {
        int previousValue = GetCoins();
        int newValue = Mathf.Max(DefaultCoins, value);

        PlayerPrefs.SetInt(CoinsKey, newValue);
        PlayerPrefs.Save();

        if (previousValue != newValue)
        {
            CoinsChanged?.Invoke(newValue, newValue - previousValue);
        }
    }

    public static int GetCoins()
    {
        return PlayerPrefs.GetInt(CoinsKey, DefaultCoins);
    }

    public static void InitializeCoinsIfUnset(int value)
    {
        if (!PlayerPrefs.HasKey(CoinsKey))
        {
            SetCoins(value);
        }
    }

    public static void AddCoins(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        int currentCoins = GetCoins();
        int updatedCoins = amount > int.MaxValue - currentCoins ? int.MaxValue : currentCoins + amount;

        SetCoins(updatedCoins);
    }

    public static bool SpendCoins(int amount)
    {
        if (amount <= 0)
        {
            return false;
        }

        int currentCoins = GetCoins();

        if (currentCoins < amount)
        {
            return false;
        }

        SetCoins(currentCoins - amount);
        return true;
    }

    public static bool IsVibrationOn()
    {
        return PlayerPrefs.GetInt(VibrationKey, Enabled) == Enabled;
    }

    public static void SetVibration(bool isOn)
    {
        PlayerPrefs.SetInt(VibrationKey, isOn ? Enabled : Disabled);
        PlayerPrefs.Save();
    }

    public static bool IsMusicOn()
    {
        return PlayerPrefs.GetInt(MusicKey, Enabled) == Enabled;
    }

    public static void SetMusic(bool isOn)
    {
        PlayerPrefs.SetInt(MusicKey, isOn ? Enabled : Disabled);
        PlayerPrefs.Save();
    }

    public static float GetMusicVolume(float defaultValue = 0.7f)
    {
        return PlayerPrefs.GetFloat(MusicVolumeKey, Mathf.Clamp01(defaultValue));
    }

    public static void SetMusicVolume(float volume)
    {
        PlayerPrefs.SetFloat(MusicVolumeKey, Mathf.Clamp01(volume));
        PlayerPrefs.Save();
    }

    public static bool IsSoundOn()
    {
        return PlayerPrefs.GetInt(SoundKey, Enabled) == Enabled;
    }

    public static void SetSound(bool isOn)
    {
        PlayerPrefs.SetInt(SoundKey, isOn ? Enabled : Disabled);
        PlayerPrefs.Save();
    }

    public static float GetSoundVolume(float defaultValue = 1f)
    {
        return PlayerPrefs.GetFloat(SoundVolumeKey, Mathf.Clamp01(defaultValue));
    }

    public static void SetSoundVolume(float volume)
    {
        PlayerPrefs.SetFloat(SoundVolumeKey, Mathf.Clamp01(volume));
        PlayerPrefs.Save();
    }

    public static void ResetAllData()
    {
        PlayerPrefs.DeleteKey(CoinsKey);
        PlayerPrefs.DeleteKey(MusicKey);
        PlayerPrefs.DeleteKey(SoundKey);
        PlayerPrefs.DeleteKey(MusicVolumeKey);
        PlayerPrefs.DeleteKey(SoundVolumeKey);
        PlayerPrefs.Save();
    }
}
