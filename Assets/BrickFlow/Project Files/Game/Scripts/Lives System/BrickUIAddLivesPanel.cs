using BrickFlow.IAPStore;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow
{
    public class BrickUIAddLivesPanel : BrickUIPage, BrickIPopupWindow, BrickIPausePopup
    {
        [SerializeField] RectTransform panel;
        [SerializeField] Vector3 hidePos;

        [SerializeField] Image backgroundImage;

        [SerializeField] Button rvButton;
        [SerializeField] Button coinsButton;
        [SerializeField] Button closeButton;

        [Space]
        [SerializeField] BrickCurrencyAmount refillPrice;
        [SerializeField] Image currencyImage;
        [SerializeField] TMP_Text coinsRefillPriceText;

        [Space]
        [SerializeField] GameObject timerGameObject;
        [SerializeField] GameObject fullGameObject;
        [SerializeField] TMP_Text livesAmountText;
        [SerializeField] TMP_Text timeText;
        [SerializeField] AudioClip lifeRecievedAudio;

        private Vector3 showPos;
        private Color backColor;

        public bool IsOpened => canvas.enabled;

        private SimpleBoolCallback panelClosed;

        public GameObject popup;

        private void OnEnable()
        {
            BrickLivesSystem.StatusChanged += OnStatusChanged;
        }

        private void OnDisable()
        {
            BrickLivesSystem.StatusChanged -= OnStatusChanged;
        }

        public override void Init()
        {
            backColor = backgroundImage.color;
            showPos = panel.anchoredPosition;

            rvButton.onClick.AddListener(OnRvButtonClick);
            coinsButton.onClick.AddListener(OnCoinsButtonClick);
            closeButton.onClick.AddListener(OnCloseButtonClicked);

            BrickLivesRemoteConfigData overrideData = BrickLivesSystem.BrickRemoteConfigData;
            if(overrideData != null)
            {
                BrickCurrencyType currencyType = BrickCurrencyType.Coins;
                if(System.Enum.TryParse(overrideData.currency, out currencyType))
                {
                    refillPrice = new BrickCurrencyAmount(currencyType, overrideData.price);
                }
                else
                {
                    refillPrice = new BrickCurrencyAmount(refillPrice.BrickCurrencyType, overrideData.price);
                }
            }

            currencyImage.sprite = refillPrice.BrickCurrency.Icon;
            coinsRefillPriceText.text = refillPrice.Amount.ToString();

            OnStatusChanged(BrickLivesSystem.Status);

            panelClosed = null;
        }

        public override void PlayShowAnimation()
        {
            backgroundImage.color = Color.clear;
            backgroundImage.DOColor(backColor, 0.3f, unscaledTime: true);

            panel.anchoredPosition = hidePos;
            panel.DOAnchoredPosition(showPos, 0.3f, unscaledTime: true).SetEasing(BrickEase.Type.SineOut);

            BrickUIController.OnPageOpened(this);
        }

        public override void PlayHideAnimation()
        {
            backgroundImage.DOColor(Color.clear, 0.3f, unscaledTime: true);
            panel.DOAnchoredPosition(hidePos, 0.3f, unscaledTime: true).SetEasing(BrickEase.Type.SineIn).OnComplete(() =>
            {
                BrickUIController.OnPageClosed(this);
            });
        }

        private void OnStatusChanged(BrickLivesStatus status)
        {
            livesAmountText.text = status.LivesCount.ToString();

            if (status.NewLifeTimerEnabled)
            {
                timerGameObject.SetActive(true);
                fullGameObject.SetActive(false);

                timeText.text = BrickLivesSystem.GetFormatedTime(status.NewLifeTime);
            }
            else
            {
                timerGameObject.SetActive(false);
                fullGameObject.SetActive(true);
            }
        }

        public void OnCloseButtonClicked()
        {
            BrickUIController.HidePage<BrickUIAddLivesPanel>();

            panelClosed?.Invoke(false);

            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);
        }

        public void OnRvButtonClick()
        {
            rvButton.interactable = false;

            AdsAdapter.showRewardedVideoWithDelay(() => 
            {
                print("rewarded");
                BrickUIController.HidePage<BrickUIAddLivesPanel>();
                FirebaseManager.LogEvent("vid_refill_live");
                //if (success)
                //{
                BrickLivesSystem.AddLife(1, true);

                    if (lifeRecievedAudio != null)
                        BrickAudioController.PlaySound(lifeRecievedAudio);

                    panelClosed?.Invoke(true);
                //}

                rvButton.interactable = true;
            });

            //AdsManager.ShowRewardBasedVideo(success =>
            //{
            //    BrickUIController.HidePage<BrickUIAddLivesPanel>();

            //    if (success)
            //    {
            //        BrickLivesSystem.AddLife(1, true);

            //        if (lifeRecievedAudio != null)
            //            BrickAudioController.PlaySound(lifeRecievedAudio);

            //        panelClosed?.Invoke(true);
            //    }

            //    rvButton.interactable = true;
            //}, "RestoreLife");

            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);
        }

        public void OnCoinsButtonClick()
        {
            if (BrickCurrencyController.HasAmount(refillPrice.BrickCurrencyType, refillPrice.Amount))
            {
                FirebaseManager.LogEvent("coins_refill_live");
                BrickCurrencyController.Substract(refillPrice.BrickCurrencyType, refillPrice.Amount, "RefillLives");

                BrickLivesSystem.RefillLifes();

                BrickUIController.HidePage<BrickUIAddLivesPanel>();

                if (lifeRecievedAudio != null)
                    BrickAudioController.PlaySound(lifeRecievedAudio);

                panelClosed?.Invoke(true);
            }
            else         // Not Enough Coins
            {
                StartCoroutine(ActivatePopup());
                //BrickUIController.ShowPage<BrickUIStore>();
            }

            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);
        }

        IEnumerator ActivatePopup()
        {
            popup.SetActive(true);
            yield return new WaitForSecondsRealtime(2f);
            popup.SetActive(false);
        }

        public static void Show(SimpleBoolCallback onPanelClosed = null)
        {
            BrickUIAddLivesPanel addLivesPanel = BrickUIController.GetPage<BrickUIAddLivesPanel>();
            if (addLivesPanel != null)
            {
                addLivesPanel.panelClosed = onPanelClosed;

                BrickUIController.ShowPage<BrickUIAddLivesPanel>();
            }
            else
            {
                onPanelClosed?.Invoke(false);
            }
        }

        public static bool Exists()
        {
            return BrickUIController.HasPage<BrickUIAddLivesPanel>();
        }
    }
}