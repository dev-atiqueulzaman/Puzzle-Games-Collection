using UnityEngine;

namespace BrickFlow
{
    public class BrickPUExtraTimeTutorial : BrickBaseTutorial
    {
        private readonly BrickPUType POWER_UP_TYPE = BrickPUType.FreezeTimer;

        [Space]
        [SerializeField] Color textHighlightColor = Color.red;

        [Space]
        [SerializeField] string firstMessage = "Use this booster to<br>freeze the timer.";

        [Space]
        [SerializeField] Vector3 pointerOffset = new Vector3(0, 0, 0.4f);

        public override bool IsActive => saveData.isActive;
        public override bool IsFinished => saveData.isFinished;
        public override int Progress => saveData.progress;

        private BrickTutorialBaseSave saveData;

        private BrickUIGame gameUI;

        private BrickPUUIBehavior powerUpPanel;
        private BrickPUBehavior puBehavior;
        private BrickPUSettings puSettings;

        private int storedAmount;

        public override void Init()
        {
            if (isInitialised) return;

            isInitialised = true;

            gameUI = BrickUIController.GetPage<BrickUIGame>();

            saveData = BrickSaveController.GetSaveObject<BrickTutorialBaseSave>(string.Format(BrickITutorial.SAVE_IDENTIFIER, tutorialId.ToString()));

            if (saveData.isFinished) return;

            puBehavior = BrickPUController.GetPowerUpBehavior(POWER_UP_TYPE);
            puSettings = puBehavior.Settings;

            BrickActiveSession activeSession = BrickActiveSession.Current;

            if ((activeSession.MaxReachedLevelIndex + 1) == puSettings.RequiredLevel)
            {
                StartTutorial();
            }
        }

        public override void Unload()
        {
            BrickPUController.Used -= OnPUUsed;

            isInitialised = false;
        }

        public override void StartTutorial()
        {
            BrickRaycastController.Disable();

            powerUpPanel = gameUI.PowerUpsUIController.GetPanel(POWER_UP_TYPE);

            if(puSettings.Save.Amount == 0)
                puSettings.Save.Amount = 1;

            storedAmount = puSettings.Save.Amount;

            powerUpPanel.Redraw();

            BrickPUController.Used += OnPUUsed;

            Tween.NextFrame(() =>
            {
                HighlightPU();
            });
        }

        private void OnPUUsed(BrickPUType powerUpType)
        {
            if (powerUpType != POWER_UP_TYPE)
                return;

            BrickPUController.Used -= OnPUUsed;

            gameUI.BrickMessageBox.Disable();

            BrickTutorialCanvasController.ResetPointer();
            BrickTutorialCanvasController.ResetTutorialCanvas();

            BrickRaycastController.Enable();

            FinishTutorial();
        }

        private void HighlightPU()
        {
            gameUI.BrickMessageBox.Activate(string.Format(firstMessage, textHighlightColor.ToHex()));
            gameUI.BrickMessageBox.ActivateTutorial();

            RectTransform messageRectTransform = gameUI.BrickMessageBox.RectTransform;

            BrickTutorialCanvasController.AlignToCorner(messageRectTransform, BrickTutorialCanvasController.UIAnchorCorner.BottomCenter, new Vector2(0, 650));

            BrickTutorialCanvasController.ActivateTutorialCanvas((RectTransform)powerUpPanel.transform, true, true);
            BrickTutorialCanvasController.ActivatePointer(powerUpPanel.transform.position + pointerOffset, BrickTutorialCanvasController.POINTER_SHOW_PU);
        }

        public override void FinishTutorial()
        {
            if (saveData.isFinished) return;

            puSettings.Save.Amount = storedAmount;

            saveData.isFinished = true;

            BrickSaveController.MarkAsSaveIsRequired();
        }
    }
}
