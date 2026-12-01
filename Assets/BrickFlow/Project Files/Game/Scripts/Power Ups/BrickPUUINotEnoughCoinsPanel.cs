using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow
{
    public class BrickPUUINotEnoughCoinsPanel : BrickUIPage, BrickIPopupWindow, BrickIPausePopup
    {
        [SerializeField] RectTransform safeAreaTransform;

        [Space(5)]
        [SerializeField] TMP_Text messageText;
        [SerializeField] string message = "You don't have enough coins!";

        [Space(5)]
        [SerializeField] Button closeButton;
        [SerializeField] Button watchVideoButton;

        private BrickPUSettings settings;

        public bool IsOpened => canvas.enabled;

        private void Awake()
        {
            closeButton.onClick.AddListener(OnCloseButtonClicked);
            watchVideoButton.onClick.AddListener(OnWatchVideoButtonClicked);
        }

        public override void Init()
        {
            BrickNotchSaveArea.RegisterRectTransform(safeAreaTransform);
        }

        public override void PlayShowAnimation()
        {
            if (settings == null)
            {
                Debug.LogError("BrickPUSettings is not set for BrickPUUINotEnoughCoinsPanel!");

                return;
            }

            messageText.text = message;

            BrickUIController.OnPageOpened(this);
        }

        public override void PlayHideAnimation()
        {
            BrickUIController.OnPageClosed(this);
        }

        public static void Show(BrickPUSettings settings)
        {
            BrickPUUINotEnoughCoinsPanel panel = BrickUIController.GetPage<BrickPUUINotEnoughCoinsPanel>();
            if (panel == null)
            {
                Debug.LogError("BrickPUUINotEnoughCoinsPanel is not found in the scene!");

                return;
            }

            panel.settings = settings;

            BrickUIController.ShowPage<BrickPUUINotEnoughCoinsPanel>();
        }

        public void OnWatchVideoButtonClicked()
        {
            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

#if MODULE_MONETIZATION
            AdsAdapter.showRewardedVideoWithDelay(() =>
            {
                BrickPUController.AddPowerUp(settings.Type, settings.PurchaseAmount);

                BrickUIController.HidePage<BrickPUUINotEnoughCoinsPanel>();

                FirebaseManager.LogEvent($"vid_pu_{settings.Type}");
            });
#else
            Debug.LogWarning("BrickMonetization module is missing!");

            BrickPUController.AddPowerUp(settings.Type, settings.PurchaseAmount);

            BrickUIController.HidePage<BrickPUUINotEnoughCoinsPanel>();
#endif
        }

        private void OnCloseButtonClicked()
        {
            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

            BrickUIController.HidePage<BrickPUUINotEnoughCoinsPanel>();
        }
    }
}
