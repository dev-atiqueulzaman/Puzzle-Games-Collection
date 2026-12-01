using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow
{
    [RequireComponent(typeof(Button))]
    public class BrickMenuButton : MonoBehaviour
    {
        private void Awake()
        {
            if (!BrickSceneUtils.DoesSceneExist(BrickGameConsts.SCENE_MENU))
            {
                Destroy(gameObject);

                return;
            }

            Button button = GetComponent<Button>();
            button.onClick.AddListener(OnButtonClicked);
        }

        private void OnButtonClicked()
        {
            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

            // Show fullscreen black overlay
            BrickOverlay.Show(0.3f, () =>
            {
                // Save the current state of the game
                BrickSaveController.Save(true);

                // Unload the current level and all the dependencies
                BrickGameController.LoadMenu();
            });
        }
    }
}