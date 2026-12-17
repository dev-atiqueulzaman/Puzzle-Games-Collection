using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System;
using System.Collections.Generic;
using TMPro;
using Watermelon.JellyMerge;

namespace Watermelon
{
    public class UIComplete : UIPage
    {
        [SerializeField] TMP_Text levelCompleteText;

        [Space(5)]
        [SerializeField] SpriteRenderer[] levelCompleteCubeSprRends;
        [SerializeField] ParticleSystem[] confettiParticles;

        [Space(5)]
        [SerializeField] GameObject rewardsPanel;
        [SerializeField] TMP_Text rewardsAmountText;
        [SerializeField] GameObject coinsBalancePanel;
        [SerializeField] TMP_Text coinsBalanceText;
        [SerializeField] Button nextAdButton;
        [SerializeField] GameObject nextAdText;
        [SerializeField] GameObject nextAdIcon;
        [SerializeField] GameObject nextAdIconLabel;
        [SerializeField] GameObject nextButtonText;
        [SerializeField] PopFlyMoney coinsFlyAnimation;

        private bool adRewardClaimed;

        private static UIComplete instance;

        public override void Initialise()
        {
            instance = this;

            // nextButton's OnNextButton listener is already wired in the scene (persistent listener).
            nextAdButton.onClick.AddListener(OnNextAdButton);
        }

        #region Show/Hide
        public override void PlayShowAnimation()
        {
            if (isPageDisplayed)
                return;

            gameObject.SetActive(true);
            levelCompleteText.text = "LEVEL " + (GameController.CurrentLevelIndex + 1);

            GrantLevelCompleteReward();

            UIController.OnPageOpened(this);
        }

        public override void PlayHideAnimation()
        {
            gameObject.SetActive(false);

            UIController.OnPageClosed(this);
        }

        private void GrantLevelCompleteReward()
        {
            adRewardClaimed = false;

            CurrenciesController.Add(CurrencyType.Coin, GameController.LevelCompleteCoinReward);
            rewardsAmountText.text = "+" + GameController.LevelCompleteCoinReward;
            coinsBalanceText.text = global::DataSaver.GetCoins().ToString();

            rewardsPanel.SetActive(true);
            coinsBalancePanel.SetActive(true);

            nextAdButton.gameObject.SetActive(true);
            nextAdButton.interactable = true;
            nextAdText.SetActive(true);
            nextAdIcon.SetActive(true);
            // The ad icon already says "AD", so its extra label stays hidden
            nextAdIconLabel.SetActive(false);
            // The green button already shows an arrow, so its "Next Level" label stays hidden
            nextButtonText.SetActive(false);

            if (coinsFlyAnimation != null)
                coinsFlyAnimation.FlyMoney();
        }

        public void OnNextButton()
        {
            if (global::DataSaver.IsSoundOn())
            {
                AudioController.PlaySound(AudioController.Sounds.buttonSound);
            }

            GameController.ProceedToNextLevel();
        }

        public void OnNextAdButton()
        {
            if (adRewardClaimed)
                return;

            if (global::DataSaver.IsSoundOn())
            {
                AudioController.PlaySound(AudioController.Sounds.buttonSound);
            }

            nextAdButton.interactable = false;

            AdsAdapter.showRewardedVideoWithDelay(() =>
            {
                adRewardClaimed = true;

                CurrenciesController.Add(CurrencyType.Coin, GameController.LevelCompleteCoinReward);
                rewardsAmountText.text = "+" + (GameController.LevelCompleteCoinReward * 2);
                coinsBalanceText.text = global::DataSaver.GetCoins().ToString();

                nextAdButton.gameObject.SetActive(false);

                if (coinsFlyAnimation != null)
                    coinsFlyAnimation.FlyMoney();

                FirebaseManager.LogEvent("jelly_2x_reward_" + (GameController.CurrentLevelIndex + 1));
            });
        }


        public static void InitUIColors(ColorsPreset preset)
        {
            //for (int i = 0; i < instance.levelCompleteCubeSprRends.Length; i++)
            //{
            //    instance.levelCompleteCubeSprRends[i].color = preset.uiDarker;
            //}

            //for (int i = 0; i < instance.confettiParticles.Length; i++)
            //{
            //    ParticleSystem.MainModule main = instance.confettiParticles[i].main;
            //    main.startColor = new ParticleSystem.MinMaxGradient(preset.uiDarker, preset.uiLighter);
            //}
        }

        #endregion
    }
}
