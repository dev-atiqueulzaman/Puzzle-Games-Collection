

using System;
using Game;
using dotmob;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayPanel : ShowHidable
{
    [SerializeField] private Text _lvlTxt;
    [SerializeField] private Text txtTutorial;

    private void Start()
    {
        _lvlTxt.text = $"LEVEL {LevelManager.Instance.Level.no}";

        // Only on the very first visit
        bool firstTime = PlayerPrefs.GetInt("water_tutorial_shown", 0) == 0;
        txtTutorial.gameObject.SetActive(firstTime);
        if (firstTime)
        {
            PlayerPrefs.SetInt("water_tutorial_shown", 1);
            PlayerPrefs.Save();
        }
    }

    public void OnClickUndo()
    {
        LevelManager.Instance.OnClickUndo();
    }

    public void OnClickExtraTube()
    {
        LevelManager.Instance.OnClickExtraTube();
    }

    public void OnClickHint()
    {
        LevelManager.Instance.OnClickHint();
    }

    public void OnClickRemoveColor()
    {
        LevelManager.Instance.OnClickRemoveColorBooster();
    }

    public void OnClickRestart()
    {
        dotmob.GameManager.LoadGame(new LoadGameData
        {
            Level = LevelManager.Instance.Level,
            GameMode = LevelManager.Instance.GameMode,
        },false);
    }

    public void OnClickSkip()
    {
        Debug.LogError("Skip level with rewarded");
         AdsAdapter.showRewardedVideoWithDelay(() =>
         {
             ResourceManager.CompleteLevel(LevelManager.Instance.GameMode, LevelManager.Instance.Level.no);
             UIManager.Instance.LoadNextLevel();
         });
    }

    public void OnClickMenu()
    {
        SharedUIManager.PausePanel.Show();
    }

    private void Update()
    {
    }
}
