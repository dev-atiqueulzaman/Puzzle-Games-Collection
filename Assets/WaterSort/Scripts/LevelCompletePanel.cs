using System.Collections;
using System.Collections.Generic;
using Game;
using dotmob;
using UnityEngine;
using UnityEngine.UI;

public class LevelCompletePanel : ShowHidable
{
    [SerializeField] private Text _toastTxt;
    [SerializeField] private Text _levelTxt;
    [SerializeField]private List<string> _toasts = new List<string>();

    public const int LevelCompleteCoinReward = 50;

    [Header("Level Complete Reward")]
    [SerializeField] private GameObject _rewardsPanel;
    [SerializeField] private TMPro.TMP_Text _rewardsAmountText;
    [SerializeField] private GameObject _coinsBalancePanel;
    [SerializeField] private TMPro.TMP_Text _coinsBalanceText;
    [SerializeField] private Button _doubleRewardButton;

    private bool _rewardAdClaimed;

    private void Awake()
    {
        _levelTxt.text = $" Level {LevelManager.Instance.Level.no}";
    }

    protected override void OnShowCompleted()
    {
        base.OnShowCompleted();
        _toastTxt.text = _toasts.GetRandom();
        _toastTxt.gameObject.SetActive(true);

        GrantLevelCompleteReward();

        // AdsManager.ShowOrPassAdsIfCan();
        Debug.Log("Show Interstitial");
        AdsAdapter.showInterstitialWithDelayWithCloseEvent();
    }

    private void GrantLevelCompleteReward()
    {
        _rewardAdClaimed = false;

        ResourceManager.Coins += LevelCompleteCoinReward;
        _rewardsAmountText.text = "+" + LevelCompleteCoinReward;
        _coinsBalanceText.text = ResourceManager.Coins.ToString();

        _rewardsPanel.SetActive(true);
        _coinsBalancePanel.SetActive(true);
        _doubleRewardButton.gameObject.SetActive(true);
        _doubleRewardButton.interactable = true;
    }

    public void OnClickDoubleReward()
    {
        if (_rewardAdClaimed)
            return;

        _doubleRewardButton.interactable = false;

        AdsAdapter.showRewardedVideoWithDelay(() =>
        {
            _rewardAdClaimed = true;

            ResourceManager.Coins += LevelCompleteCoinReward;
            _rewardsAmountText.text = "+" + (LevelCompleteCoinReward * 2);
            _coinsBalanceText.text = ResourceManager.Coins.ToString();

            _doubleRewardButton.gameObject.SetActive(false);
        });
    }

    public void OnClickContinue()
    {
        UIManager.Instance.LoadNextLevel();
    }

    public void OnClickMainMenu()
    {
        dotmob.GameManager.LoadScene("WaterSortMenu");
        SharedUIManager.PausePanel.Hide();
    }
}
