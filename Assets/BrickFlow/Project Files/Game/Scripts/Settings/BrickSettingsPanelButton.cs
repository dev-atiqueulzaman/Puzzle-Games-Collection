 using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace BrickFlow
{
    [RequireComponent(typeof(Button))]
    public class BrickSettingsPanelButton : MonoBehaviour
    {
        public Button Button { get; private set; }

        private void Awake()
        {
            Button = GetComponent<Button>();
            Button.onClick.AddListener(OnClick);
        }

        private void OnClick()
        {
            BrickUIController.ShowPage<BrickUISettings>();

            // Play button sound
            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);
        }
    }
}
