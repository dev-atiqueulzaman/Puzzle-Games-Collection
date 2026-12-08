

using System;
using Game;
using dotmob;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayPanel : ShowHidable
{
    [SerializeField] private Text _lvlTxt;
    [SerializeField] private Text txtTutorial;

    private TMPro.TextMeshProUGUI _undoPrice;
    private TMPro.TextMeshProUGUI _balance;

    private void ShowPrices()
    {
        foreach (var button in GetComponentsInChildren<Button>(true))
        {
            switch (button.name)
            {
                case "Button - Undo": _undoPrice = AddLabel(button.transform, ""); break;
                case "Button - Hint": AddLabel(button.transform, LevelManager.HintCost + " coins"); break;
                case "Button - ExtraTube": AddLabel(button.transform, LevelManager.ExtraTubeCost + " coins"); break;
                case "Button - RemoveColor": AddLabel(button.transform, LevelManager.RemoveColorCost + " coins"); break;
            }
        }

        _balance = AddLabel(_lvlTxt.transform, "");
        var balanceRect = _balance.rectTransform;
        balanceRect.anchorMin = balanceRect.anchorMax = new Vector2(0.5f, 0f);
        balanceRect.anchoredPosition = new Vector2(0f, -24f);
    }

    private static TMPro.TextMeshProUGUI AddLabel(Transform parent, string value)
    {
        var label = new GameObject("Price", typeof(RectTransform)).AddComponent<TMPro.TextMeshProUGUI>();
        label.transform.SetParent(parent, false);
        label.text = value;
        label.fontSize = 32f;
        label.color = new Color(0.15f, 0.27f, 0.45f);
        label.alignment = TMPro.TextAlignmentOptions.Center;
        label.raycastTarget = false;
        var rect = label.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f);
        rect.sizeDelta = new Vector2(260f, 44f);
        rect.anchoredPosition = new Vector2(0f, 24f);
        return label;
    }

    private void Start()
    {
        ShowPrices();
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
        if (_balance == null)
            return;

        _balance.text = "Coins: " + ResourceManager.Coins;
        int free = LevelManager.Instance.FreeUndosLeft;
        if (_undoPrice != null)
            _undoPrice.text = free > 0 ? free + " free" : LevelManager.UndoCost + " coins";
    }
}
