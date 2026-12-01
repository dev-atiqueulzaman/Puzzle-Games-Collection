using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BrickFlow
{
    public class BrickUILevelQuitPopUp : BrickUIPage, BrickIPopupWindow
    {
        [SerializeField] Image background_Image;
        [SerializeField] Button closeSmall_Button;
        [SerializeField] Button confirm_Button;

        private SimpleBoolCallback pageClosed;

        public bool IsOpened => canvas.enabled;

        public override void Init()
        {
            background_Image.AddEvent(EventTriggerType.PointerClick, (data) => ExitPopCloseButton());
            closeSmall_Button.onClick.AddListener(ExitPopCloseButton);
            confirm_Button.onClick.AddListener(ExitPopUpConfirmExitButton);
        }

        public override void PlayShowAnimation()
        {
            BrickUIController.OnPageOpened(this);
        }

        public override void PlayHideAnimation()
        {
            BrickUIController.OnPageClosed(this);
        }

        public void ExitPopCloseButton()
        {
            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

            BrickUIController.HidePage<BrickUILevelQuitPopUp>();

            pageClosed?.Invoke(false);
            pageClosed = null;
        }

        public void ExitPopUpConfirmExitButton()
        {
            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

            BrickUIController.HidePage<BrickUILevelQuitPopUp>();

            pageClosed?.Invoke(true);
            pageClosed = null;
        }

        public static void Show(SimpleBoolCallback onPageClosed = null)
        {
            if(!BrickLivesSystem.IsLocked || BrickLivesSystem.InfiniteMode)
            {
                onPageClosed?.Invoke(true);

                return;
            }

            BrickUIController.ShowPage<BrickUILevelQuitPopUp>();

            BrickUILevelQuitPopUp quitPopUp = BrickUIController.GetPage<BrickUILevelQuitPopUp>();
            quitPopUp.pageClosed += onPageClosed;
        }
    }
}
