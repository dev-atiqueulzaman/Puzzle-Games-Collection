using UnityEngine;

namespace BrickFlow
{
    public class BrickPUMagnetTutorial : BrickBaseTutorial
    {
        private readonly BrickPUType POWER_UP_TYPE = BrickPUType.Magnet;

        [Space]
        [SerializeField] Color textHighlightColor = Color.red;

        [Space]
        [SerializeField] string firstMessage = "Use this booster to<br><color={0}>destroy</color> a block.";
        [SerializeField] string secondMessage = "<color={0}>Tap</color> on the block to destroy it!";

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

        private bool isPUUsed;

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
            isInitialised = false;

            if(puBehavior != null)
                puBehavior.SelectStateChanged -= OnSelectStateChanged;

            BrickPUController.Used -= OnPUUsed;
        }

        public override void StartTutorial()
        {
            BrickRaycastController.Disable();

            isPUUsed = false;

            powerUpPanel = gameUI.PowerUpsUIController.GetPanel(POWER_UP_TYPE);

            if (puSettings.Save.Amount == 0)
                puSettings.Save.Amount = 1;

            storedAmount = puSettings.Save.Amount;

            powerUpPanel.Redraw();
            powerUpPanel.Behavior.SelectStateChanged += OnSelectStateChanged;

            Tween.NextFrame(() =>
            {
                HighlightPU();
            });
        }

        private void OnSelectStateChanged(bool value)
        {
            if (isPUUsed) return;

            if (value)
            {
                BrickRaycastController.Enable();

                BrickTutorialCanvasController.ResetTutorialCanvas();
                BrickTutorialCanvasController.ResetPointer();

                gameUI.BrickMessageBox.Activate(string.Format(secondMessage, textHighlightColor.ToHex()));

                RectTransform messageRectTransform = gameUI.BrickMessageBox.RectTransform;

                BrickTutorialCanvasController.AlignToCorner(messageRectTransform, BrickTutorialCanvasController.UIAnchorCorner.TopCenter, new Vector2(0, -340));

                BrickPUController.Used += OnPUUsed;
            }
            else
            {
                BrickRaycastController.Disable();

                HighlightPU();

                BrickPUController.Used -= OnPUUsed;
            }
        }

        private void OnPUUsed(BrickPUType powerUpType)
        {
            if (powerUpType != POWER_UP_TYPE) return;

            isPUUsed = true;

            powerUpPanel.Behavior.SelectStateChanged -= OnSelectStateChanged;
            BrickPUController.Used -= OnPUUsed;

            gameUI.BrickMessageBox.Disable();

            BrickTutorialCanvasController.ResetPointer();

            FinishTutorial();
        }

        private void HighlightPU()
        {
            gameUI.BrickMessageBox.Activate(string.Format(firstMessage, textHighlightColor.ToHex()));
            gameUI.BrickMessageBox.ActivateTutorial();

            RectTransform messageRectTransform = gameUI.BrickMessageBox.RectTransform;

            BrickTutorialCanvasController.AlignToCorner(messageRectTransform, BrickTutorialCanvasController.UIAnchorCorner.BottomCenter, new Vector2(0, 755));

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
