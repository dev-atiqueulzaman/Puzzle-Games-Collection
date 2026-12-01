

using UnityEngine;
using UnityEngine.SceneManagement;

namespace MainMenu
{
    public class MenuPanel : MonoBehaviour
    {

        public void OnClickPlay()
        {
            UIManager.Instance.GameModePanel.Show();
        }

        public void OnClickExit()
        {

        }

        public void OnBackButton()
        {
            if (ResourceManager.Instance != null)
            {
                ResourceManager.DestroyInstance();
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.DestroyInstance();
            }

            if (dotmob.GameManager.Instance != null)
            {
                dotmob.GameManager.DestroyInstance();
            }

            if (SharedUIManager.Instance != null)
            {
                SharedUIManager.DestroyInstance();
            }

            SceneManager.LoadScene("GameSelectionScene");
        }

    }
}
