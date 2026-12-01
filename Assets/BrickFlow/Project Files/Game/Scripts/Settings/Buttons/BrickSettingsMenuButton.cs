using UnityEngine.EventSystems;

namespace BrickFlow
{
    public class BrickSettingsMenuButton : BrickSettingsButtonBase
    {
        public override void Init()
        {
            gameObject.SetActive(BrickSceneUtils.DoesSceneExist(BrickGameConsts.SCENE_MENU));
        }

        public override void OnClick()
        {
            // Play button sound
            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

            BrickUILevelQuitPopUp.Show((confirmed) =>
            {
                if (confirmed)
                {
                    LoadMenu();
                }
            });
        }

        private void LoadMenu()
        {
            // Show fullscreen black overlay
            BrickOverlay.Show(0.3f, () =>
            {
                BrickLivesSystem.UnlockLife(true);

                // Save the current state of the game
                BrickSaveController.Save(true);

                // Unload the current level and all the dependencies
                BrickGameController.LoadMenu();
            });
        }

        public override void Select()
        {
            IsSelected = true;

            Button.Select();

            EventSystem.current.SetSelectedGameObject(null); //clear any previous selection (best practice)
            EventSystem.current.SetSelectedGameObject(Button.gameObject, new BaseEventData(EventSystem.current));
        }

        public override void Deselect()
        {
            IsSelected = false;

            EventSystem.current.SetSelectedGameObject(null);
        }
    }
}