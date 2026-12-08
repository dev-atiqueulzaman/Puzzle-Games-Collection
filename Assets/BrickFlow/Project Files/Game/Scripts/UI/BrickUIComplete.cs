using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using BrickFlow.IAPStore;

namespace BrickFlow
{
    public class BrickUIComplete : BrickUIPage
    {
        [BrickBoxGroup("References", "References")]
        [SerializeField] BrickUIFadeAnimation background_Fade;
        [BrickBoxGroup("References")]
        [SerializeField] RectTransform safeAreaRect_Transform;

        [BrickBoxGroup("Top Panel", "Top Panel")]
        [SerializeField] BrickCurrencyUIPanelSimple coinsPanelUI;

        [Space]
        [BrickBoxGroup("Content", "Content")]
        [SerializeField] TextMeshProUGUI reward_AmountText;
        [BrickBoxGroup("Content")]
        [SerializeField] Image rewardCurrencyIcon_Image;

        [BrickBoxGroup("Buttons", "Buttons")]
        [SerializeField] Button nextLevel_Button;
        [BrickBoxGroup("Buttons")]
        [SerializeField] Button extraReward_Button;

        private BrickUIScaleAnimation coinsPanelScalable;

        private CanvasGroup nextLevelCanvasGroup;
        private CanvasGroup extraRewardCanvasGroup;

        private BrickCurrencyAmount currentReward;

        public override void Init()
        {
            BrickNotchSaveArea.RegisterRectTransform(safeAreaRect_Transform);

            nextLevel_Button.onClick.AddListener(OnNextLevelButtonClicked);
            extraReward_Button.onClick.AddListener(OnExtraRewardButtonClicked);
            coinsPanelUI.AddButton.onClick.AddListener(AddCoinsButton);

            nextLevelCanvasGroup = nextLevel_Button.GetComponent<CanvasGroup>();
            extraRewardCanvasGroup = extraReward_Button.GetComponent<CanvasGroup>();

            coinsPanelScalable = new BrickUIScaleAnimation(coinsPanelUI);
        }

        #region Show/Hide
        public override void PlayShowAnimation()
        {
            extraRewardCanvasGroup.alpha = 0;
            extraRewardCanvasGroup.gameObject.SetActive(false);
            extraRewardCanvasGroup.interactable = false;

            nextLevelCanvasGroup.alpha = 0;
            nextLevelCanvasGroup.gameObject.SetActive(false);
            nextLevelCanvasGroup.interactable = false;

            currentReward = BrickGameData.Data.DefaultReward;

            coinsPanelUI.Init(currentReward.BrickCurrencyType);
            rewardCurrencyIcon_Image.sprite = currentReward.BrickCurrency.Icon;
            reward_AmountText.text = currentReward.FormattedPrice;

            coinsPanelScalable.Hide(immediately: true);

            background_Fade.Show(duration: 0.3f);

            coinsPanelScalable.Show();

            Tween.DoFloat(0, currentReward.Amount, 0.6f, (value) =>
            {
                reward_AmountText.text = value.ToString("F0");
            }).OnComplete(() =>
            {
                BrickAdsSettings adsSettings = BrickMonetization.BrickAdsSettings;
                if (adsSettings.RewardedVideoType != BrickAdProvider.Disable && BrickMonetization.IsActive)
                {
                    extraRewardCanvasGroup.gameObject.SetActive(true);
                    extraRewardCanvasGroup.interactable = true;
                    extraRewardCanvasGroup.DOFade(1.0f, 0.3f);
                }

                nextLevelCanvasGroup.gameObject.SetActive(true);
                nextLevelCanvasGroup.DOFade(1.0f, 0.3f, 0.3f).OnComplete(() =>
                {
                    nextLevelCanvasGroup.interactable = true;
                });
                Debug.Log("Level Index: " + BrickActiveSession.Current.LevelIndex);
                FirebaseManager.LogEvent("level_complete_" + (BrickActiveSession.Current.LevelIndex + 1).ToString());
                BrickFloatingCloud.SpawnCurrency(currentReward.BrickCurrencyType.ToString(), reward_AmountText.rectTransform, coinsPanelUI.Image.rectTransform, 10, "", () =>
                {
                    BrickCurrencyController.Add(currentReward.BrickCurrencyType, currentReward.Amount);
                });
            });

            BrickUIController.OnPageOpened(this);
        }

        public override void PlayHideAnimation()
        {
            BrickUIController.OnPageClosed(this);
        }
        #endregion

        #region Buttons
        private void OnExtraRewardButtonClicked()
        {
            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

            AdsAdapter.showRewardedVideoWithDelay(() => 
            {
                FirebaseManager.LogEvent("vid_double_reward");
                int tempReward = currentReward.Amount;
                int newReward = tempReward; // base is paid separately, so the total is double

                Tween.DoFloat(tempReward, tempReward + newReward, 0.6f, (value) =>
                {
                    reward_AmountText.text = value.ToString("F0");
                }).OnComplete(() =>
                {
                    BrickFloatingCloud.SpawnCurrency(currentReward.BrickCurrencyType.ToString(), reward_AmountText.rectTransform, coinsPanelUI.Image.rectTransform, 10, "", () =>
                    {
                        BrickCurrencyController.Add(currentReward.BrickCurrencyType, newReward);
                    });
                });
            });

            //AdsManager.ShowRewardBasedVideo((reward) =>
            //{
            //    if(reward)
            //    {
            //        int tempReward = currentReward.Amount;
            //        int newReward = tempReward * 2;

            //        BrickTween.DoFloat(tempReward, tempReward + newReward, 0.6f, (value) =>
            //        {
            //            reward_AmountText.text = value.ToString("F0");
            //        }).OnComplete(() =>
            //        {
            //            BrickFloatingCloud.SpawnCurrency(currentReward.BrickCurrencyType.ToString(), reward_AmountText.rectTransform, coinsPanelUI.Image.rectTransform, 10, "", () =>
            //            {
            //                BrickCurrencyController.Add(currentReward.BrickCurrencyType, newReward);
            //            });
            //        });
            //    }
            //});

            extraRewardCanvasGroup.gameObject.SetActive(false);
            extraRewardCanvasGroup.interactable = false;
        }

        private void OnNextLevelButtonClicked()
        {
            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

            BrickOverlay.Show(0.3f, () =>
            {
                BrickGameController.Unload(() =>
                {
                    BrickLivesSystem.LockLife();

                    SceneManager.LoadScene(BrickGameConsts.SCENE_GAME);
                });
            });
        }

        public void AddCoinsButton()
        {
            BrickUIController.ShowPage<BrickUIStore>();

            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);
        }

        #endregion
    }
}
