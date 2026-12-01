using UnityEngine;
using System.Collections.Generic;
using System;

namespace BrickFlow
{
    public class BrickFirstLevelTutorial : BrickBaseTutorial
    {
        [Space]
        [SerializeField] Color textHighlightColor = Color.red;

        [Space]
        [SerializeField] string firstMessage = "<color={0}>Tap</color> to unscrew!";
        [SerializeField] string secondMessage = "<color={0}>Tap</color> to place screw!";

        public override bool IsActive => saveData.isActive;
        public override bool IsFinished => saveData.isFinished;
        public override int Progress => saveData.progress;

        private BrickTutorialBaseSave saveData;

        private BrickUIGame gameUI;

        private BrickLevelBlockBehavior firstBlock;
        private BrickLevelBlockBehavior secondBlock;

        public override void Init()
        {
            if (isInitialised) return;

            isInitialised = true;

            // Load save file
            saveData = BrickSaveController.GetSaveObject<BrickTutorialBaseSave>(string.Format(BrickITutorial.SAVE_IDENTIFIER, tutorialId.ToString()));

            gameUI = BrickUIController.GetPage<BrickUIGame>();

            BrickLevelController.InvokeOrWait(OnLevelLoaded);
        }

        private void OnLevelLoaded()
        {
            BrickActiveSession activeSession = BrickActiveSession.Current;
            if(activeSession.DisplayLevelIndex == 0)
            {
                Tween.NextFrame(() => StartTutorial());
            }
        }

        public override void Unload()
        {
            isInitialised = false;
        }

        public override void FinishTutorial()
        {
            if (saveData.isFinished) return;

            saveData.isFinished = true;
        }

        public override void StartTutorial()
        {
            List<BrickLevelBlockBehavior> activeBlocks = BrickLevelController.BrickLevelRepresentation.ActiveBlocks;

            firstBlock = activeBlocks[0];
            secondBlock = activeBlocks[1];

            firstBlock.BlockCollected += OnFirstBlockCollected;
            secondBlock.BlockCollected += OnSecondBlockCollected;

            EnableFirstBlockPointer();
        }

        private void EnableFirstBlockPointer()
        {
            Bounds bounds = firstBlock.Figure.GetHorizontalCenterBounds();

            gameUI.BrickMessageBox.Activate(string.Format(firstMessage, textHighlightColor.ToHex()));
            gameUI.BrickMessageBox.ActivateTutorial();

            RectTransform messageRectTransform = gameUI.BrickMessageBox.RectTransform;

            BrickTutorialCanvasController.AlignToCorner(messageRectTransform, BrickTutorialCanvasController.UIAnchorCorner.TopCenter, new Vector2(0, -360));

            BrickTutorialCanvasController.ActivatePointer(firstBlock.transform.position + bounds.center, BrickTutorialCanvasController.POINTER_SWIPE_DOWN);
        }

        private void EnableSecondBlockPointer()
        {
            Bounds bounds = secondBlock.Figure.GetHorizontalCenterBounds();

            gameUI.BrickMessageBox.Activate(string.Format(secondMessage, textHighlightColor.ToHex()));
            gameUI.BrickMessageBox.ActivateTutorial();

            RectTransform messageRectTransform = gameUI.BrickMessageBox.RectTransform;

            BrickTutorialCanvasController.AlignToCorner(messageRectTransform, BrickTutorialCanvasController.UIAnchorCorner.TopCenter, new Vector2(0, -360));

            BrickTutorialCanvasController.ActivatePointer(secondBlock.transform.position + bounds.center, BrickTutorialCanvasController.POINTER_SWIPE_UP);
        }

        public void OnFirstBlockCollected()
        {               
            gameUI.BrickMessageBox.Disable();
            BrickTutorialCanvasController.ResetPointer();
            
            if (!secondBlock.IsCollected)
            {
                EnableSecondBlockPointer();
            }
            else
            {
                FinishTutorial();
            }
        }

        public void OnSecondBlockCollected()
        {
            if (firstBlock.IsCollected)
            {
                gameUI.BrickMessageBox.Disable();
                BrickTutorialCanvasController.ResetPointer();

                FinishTutorial();
            }
            else
            {
                gameUI.BrickMessageBox.Activate(string.Format(secondMessage, textHighlightColor.ToHex()));
            }
        }
    }
}
