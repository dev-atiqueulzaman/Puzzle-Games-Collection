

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
    private const string UndoName = "Undo";
    private TMPro.TextMeshProUGUI _balance;

    private void ShowPrices()
    {
        foreach (var button in GetComponentsInChildren<Button>(true))
        {
            // The name now sits in the label above the button, not on the white button face
            var oldName = button.transform.Find("Text");
            if (oldName != null) oldName.gameObject.SetActive(false);

            switch (button.name)
            {
                case "Button - Undo": _undoPrice = AddLabel(button.transform, UndoName, ""); break;
                case "Button - Hint": AddLabel(button.transform, "Hint", LevelManager.HintCost + " coins"); break;
                case "Button - ExtraTube": AddLabel(button.transform, "+Tube", LevelManager.ExtraTubeCost + " coins"); break;
                case "Button - RemoveColor": AddLabel(button.transform, "Remove", LevelManager.RemoveColorCost + " coins"); break;
            }
        }

        _balance = AddLabel(_lvlTxt.transform, null, "");
        var balanceRect = _balance.rectTransform;
        balanceRect.anchorMin = balanceRect.anchorMax = new Vector2(0.5f, 0f);
        balanceRect.anchoredPosition = new Vector2(0f, -24f);
    }

    // Name on the first line (bold) and price underneath, above the button
    private static TMPro.TextMeshProUGUI AddLabel(Transform parent, string title, string value)
    {
        var label = new GameObject("Price", typeof(RectTransform)).AddComponent<TMPro.TextMeshProUGUI>();
        label.transform.SetParent(parent, false);
        label.richText = true;
        label.text = Compose(title, value);
        label.fontSize = 30f;
        label.color = new Color(0.15f, 0.27f, 0.45f);
        label.alignment = TMPro.TextAlignmentOptions.Center;
        label.enableWordWrapping = false;
        label.raycastTarget = false;
        var rect = label.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f);
        bool two = title != null;
        rect.sizeDelta = new Vector2(260f, two ? 84f : 44f);
        rect.anchoredPosition = new Vector2(0f, two ? 46f : 24f);
        return label;
    }

    private static string Compose(string title, string value)
    {
        return title == null ? value : "<b>" + title + "</b>\n" + value;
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
            _undoPrice.text = Compose(UndoName, free > 0 ? free + " free" : LevelManager.UndoCost + " coins");
    }
}
