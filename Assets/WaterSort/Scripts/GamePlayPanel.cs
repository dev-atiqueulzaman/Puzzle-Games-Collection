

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

        //if(LevelManager.Instance.Level.no == 1)
        //{
            txtTutorial.gameObject.SetActive(true);
        //}
        // else
        // {
        //     txtTutorial.gameObject.SetActive(false);
        // }
        //Debug.Log("Level :" + LevelManager.Instance.Level.no);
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
