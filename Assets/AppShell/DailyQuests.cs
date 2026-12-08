using System;
using UnityEngine;

// Games only ever add to a lifetime win counter. A daily quest measures
// how far that counter moved since the first time it was looked at today.
public static class DailyQuests
{
    // Block Puzzle is in its own assembly and writes "wins_block" itself
    public static readonly string[] Games = { "arrow", "word", "jelly", "screw", "bead", "block", "water", "brick" };

    public static void ReportWin(string game)
    {
        WinFx.Vibrate();
        EnsureToday();
        PlayerPrefs.SetInt("wins_" + game, PlayerPrefs.GetInt("wins_" + game, 0) + 1);
        PlayerPrefs.Save();
    }

    public static void EnsureToday()
    {
        string today = DateTime.Now.ToString("yyyyMMdd");
        if (PlayerPrefs.GetString("quest_day", "") == today) return;

        PlayerPrefs.SetString("quest_day", today);
        foreach (var game in Games)
        {
            PlayerPrefs.SetInt("quest_base_" + game, PlayerPrefs.GetInt("wins_" + game, 0));
            PlayerPrefs.DeleteKey("hub_quest_claimed_" + game);
        }
        PlayerPrefs.Save();
    }

    public static int Progress(string game)
    {
        EnsureToday();
        return Mathf.Max(0, PlayerPrefs.GetInt("wins_" + game, 0) - PlayerPrefs.GetInt("quest_base_" + game, 0));
    }

    public static bool IsClaimed(string game)
    {
        EnsureToday();
        return PlayerPrefs.GetInt("hub_quest_claimed_" + game, 0) == 1;
    }

    public static void SetClaimed(string game, bool claimed)
    {
        PlayerPrefs.SetInt("hub_quest_claimed_" + game, claimed ? 1 : 0);
        PlayerPrefs.Save();
    }
}
