using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BrickFlow
{
    [RequireComponent(typeof(BrickDevPanel))]
    public class BrickDevPanelGameButtons : MonoBehaviour
    {
        [SerializeField] Button nextLevelButton;
        [SerializeField] Button prevLevelButton;
        [SerializeField] Button failLevelButton;
        [SerializeField] Button completeLevelButton;

        private BrickDevPanel devPanel;

        private void Awake()
        {
            devPanel = GetComponent<BrickDevPanel>();

            nextLevelButton.onClick.AddListener(() => OnNextLevelButtonClicked());
            prevLevelButton.onClick.AddListener(() => OnPrevLevelButtonClicked());
            failLevelButton.onClick.AddListener(() => OnFailLevelButtonClicked());
            completeLevelButton.onClick.AddListener(() => OnCompleteLevelButtonClicked());
        }

        private void OnPrevLevelButtonClicked()
        {
            BrickActiveSession activeSession = BrickActiveSession.Current;
            activeSession.OnLevelCompleted();

            int prevLevelIndex = Mathf.Clamp(BrickActiveSession.Current.DisplayLevelIndex - 1, 0, int.MaxValue);
            activeSession.SetLevelIndex(prevLevelIndex);

            BrickOverlay.Show(0.3f, () =>
            {
                BrickGameController.Unload(() =>
                {
                    SceneManager.LoadScene(BrickGameConsts.SCENE_GAME);
                });
            });

            devPanel.DisablePanel();
        }

        private void OnNextLevelButtonClicked()
        {
            BrickActiveSession activeSession = BrickActiveSession.Current;
            activeSession.OnLevelCompleted();

            activeSession.SetLevelIndex(activeSession.DisplayLevelIndex + 1);

            BrickOverlay.Show(0.3f, () =>
            {
                BrickGameController.Unload(() =>
                {
                    SceneManager.LoadScene(BrickGameConsts.SCENE_GAME);
                });
            });

            devPanel.DisablePanel();
        }

        private void OnFailLevelButtonClicked()
        {
            BrickGameController.GameOver(true);

            devPanel.DisablePanel();
        }

        private void OnCompleteLevelButtonClicked()
        {
            BrickGameController.GameComplete();

            devPanel.DisablePanel();
        }
    }
}
