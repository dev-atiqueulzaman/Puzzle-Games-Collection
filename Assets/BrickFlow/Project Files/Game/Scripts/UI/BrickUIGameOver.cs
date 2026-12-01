using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow
{
    public class BrickUIGameOver : BrickUIPage
    {
        [BrickBoxGroup("References", "References")]
        [SerializeField] CanvasGroup backgroundFade;
        [BrickBoxGroup("References")]
        [SerializeField] RectTransform safeAreaRectTransform;

        [BrickBoxGroup("Content", "Content")]
        [SerializeField] GameObject gameOver_Panel;
        [BrickBoxGroup("Content")]
        [SerializeField] BrickUIScaleAnimation levelFailed;

        [BrickBoxGroup("Revive", "Revive")]
        [SerializeField] GameObject revive_Panel;
        [BrickBoxGroup("Revive")]
        [SerializeField] TextMeshProUGUI reviveTimerText;
        [BrickBoxGroup("Revive")]
        [SerializeField] Image reviveFillbarImage;
        [BrickBoxGroup("Revive")]
        [SerializeField] Button reviveButton;
        [BrickBoxGroup("Revive")]
        [SerializeField] Button reviveSkipButton;

        [BrickBoxGroup("Buttons", "Buttons")]
        [SerializeField] Button replay_Button;

        private bool showRevive;
        private BrickTweenCase floatTweenCase;

        public override void Init()
        {
            BrickNotchSaveArea.RegisterRectTransform(safeAreaRectTransform);

            replay_Button.onClick.AddListener(OnReplayButtonClicked);
            reviveButton.onClick.AddListener(OnReviveButtonClicked);
            reviveSkipButton.onClick.AddListener(OnReviveSkipButtonClicked);

            showRevive = false;
        }

        public override void PlayShowAnimation()
        {
            backgroundFade.alpha = 0.0f;

            if (showRevive)
            {
                backgroundFade.DOFade(0.7f, 0.3f);

                revive_Panel.SetActive(true);
                gameOver_Panel.SetActive(false);

                int reviveDuration = BrickGameData.Data.ReviveDuration;
                int targetTime = 1;

                reviveTimerText.text = reviveDuration.ToString();

                floatTweenCase = Tween.DoFloat(0, reviveDuration, reviveDuration, (value) =>
                {
                    reviveFillbarImage.fillAmount = 1.0f - floatTweenCase.State;

                    if (value >= targetTime)
                    {
                        targetTime += 1;
                        reviveDuration -= 1;

                        reviveTimerText.text = reviveDuration.ToString();
                    }
                }).OnComplete(() =>
                {
                    ShowLevelFailUI();
                });
            }
            else
            {
                ShowLevelFailUI();
            }

            BrickUIController.OnPageOpened(this);
        }

        public override void PlayHideAnimation()
        {
            BrickUIController.OnPageClosed(this);
        }

        private void ShowLevelFailUI()
        {
#if MODULE_MONETIZATION
            AdsAdapter.showInterstitialWithDelayWithCloseEvent(() =>
            {
                Debug.Log("post close event interstitial from button...");
                BrickLivesSystem.TakeLife();

                backgroundFade.DOFade(1f, 0.3f);
                FirebaseManager.LogEvent("level_failed_" + (BrickActiveSession.Current.LevelIndex + 1).ToString());
                revive_Panel.SetActive(false);
                gameOver_Panel.SetActive(true);
            });
            //AdsManager.ShowInterstitial((result) =>
            //{
            //    BrickLivesSystem.TakeLife();

            //    backgroundFade.DOFade(1f, 0.3f);

            //    revive_Panel.SetActive(false);
            //    gameOver_Panel.SetActive(true);
            //});
#else
            BrickLivesSystem.TakeLife();

            backgroundFade.DOFade(1f, 0.3f);
            FirebaseManager.LogEvent("level_failed_" + (BrickActiveSession.Current.LevelIndex + 1).ToString());
            revive_Panel.SetActive(false);
            gameOver_Panel.SetActive(true);
#endif
        }

        private void OnDestroy()
        {
            floatTweenCase.KillActive();
        }

        public static void Show(bool showRevive)
        {
            BrickUIGameOver gameOverUI = BrickUIController.GetPage<BrickUIGameOver>();
            gameOverUI.showRevive = showRevive;

            BrickAdsSettings adsSettings = BrickMonetization.BrickAdsSettings;
            if (adsSettings.RewardedVideoType == BrickAdProvider.Disable || !BrickMonetization.IsActive)
                gameOverUI.showRevive = false;

            BrickUIController.ShowPage<BrickUIGameOver>();
        }
        #region Buttons 

        public void OnReplayButtonClicked()
        {
            BrickGameController.Replay();

            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);
        }

        private void OnReviveButtonClicked()
        {
            floatTweenCase.Pause();

            AdsAdapter.showRewardedVideoWithDelay(() => 
            {
                BrickGameController.Revive(BrickGameData.Data.ReviveExtraSeconds);
                FirebaseManager.LogEvent("vid_revive");
            });

            //AdsManager.ShowRewardBasedVideo((reward) =>
            //{
            //    if(reward)
            //    {
            //        BrickGameController.Revive(BrickGameData.Data.ReviveExtraSeconds);
            //    }
            //    else
            //    {
            //        floatTweenCase.CompleteActive();
            //    }
            //});

            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);
        }

        private void OnReviveSkipButtonClicked()
        {
            floatTweenCase.CompleteActive();
      
            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);
        }
        #endregion
    }
}