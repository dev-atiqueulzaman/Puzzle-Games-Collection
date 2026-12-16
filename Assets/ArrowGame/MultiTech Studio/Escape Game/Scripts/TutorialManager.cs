using UnityEngine;

namespace MultiTechStudio.EscapeGame
{
    public class TutorialManager : MonoBehaviour
    {
        [SerializeField] private GameObject tutorial1;
        [SerializeField] private GameObject tutorial6;

        [Header("Booster FTUE Tutorials")]
        [SerializeField] private GameObject hintTutorial;
        [SerializeField] private GameObject eraserTutorialStep1;
        [SerializeField] private GameObject eraserTutorialStep2;
        [SerializeField] private GameObject magicWandTutorial;

        [Header("Booster FTUE Tutorial Spotlights")]
        [Tooltip("Full-screen dim+hole overlays shown alongside their matching hand tutorial above. Optional - tutorials work fine without them assigned.")]
        [SerializeField] private GameObject hintTutorialSpotlight;
        [SerializeField] private GameObject eraserTutorialStep1Spotlight;
        [SerializeField] private GameObject eraserTutorialStep2Spotlight;
        [SerializeField] private GameObject magicWandTutorialSpotlight;

        public void ShowTutorial(int _levelIndex)
        {
            switch (_levelIndex)
            {
                case 0:
                    tutorial1.SetActive(true);
                    break;
                case var levelIndex when levelIndex == LevelManager.Instance.tutorialZoomLevel:
                    tutorial6.SetActive(true);
                    break;
            }

            var ftue = FTUEManager.Instance;
            if (ftue == null) return;

            if (_levelIndex == ftue.HintUnlockLevelIndex && !ftue.IsHintTutorialCompleted() && hintTutorial != null)
            {
                hintTutorial.SetActive(true);
                if (hintTutorialSpotlight != null) hintTutorialSpotlight.SetActive(true);
            }
            else if (_levelIndex == ftue.EraserUnlockLevelIndex && !ftue.IsEraserTutorialCompleted() && eraserTutorialStep1 != null)
            {
                eraserTutorialStep1.SetActive(true);
                if (eraserTutorialStep1Spotlight != null) eraserTutorialStep1Spotlight.SetActive(true);
            }
            else if (_levelIndex == ftue.MagicWandUnlockLevelIndex && !ftue.IsMagicWandTutorialCompleted() && magicWandTutorial != null)
            {
                magicWandTutorial.SetActive(true);
                if (magicWandTutorialSpotlight != null) magicWandTutorialSpotlight.SetActive(true);
            }
        }

        /// <summary>
        /// Advances the Eraser tutorial from "spotlight on Eraser button" to "tap an arrow to erase
        /// it", called once from FeatureManager.DestroyerFunctionality() right after the existing
        /// eraserActive flag is set. No-ops if step 1 wasn't actually showing (Eraser tutorial
        /// already completed, or player never saw it), so this is always safe to call.
        /// </summary>
        public void AdvanceEraserTutorialStep()
        {
            if (eraserTutorialStep1 == null || !eraserTutorialStep1.activeSelf) return;

            eraserTutorialStep1.SetActive(false);
            if (eraserTutorialStep1Spotlight != null) eraserTutorialStep1Spotlight.SetActive(false);

            if (eraserTutorialStep2 != null) eraserTutorialStep2.SetActive(true);
            if (eraserTutorialStep2Spotlight != null) eraserTutorialStep2Spotlight.SetActive(true);
        }

        public void HideTutorial()
        {
            tutorial1.SetActive(false);
            tutorial6.SetActive(false);

            if (hintTutorial != null) hintTutorial.SetActive(false);
            if (eraserTutorialStep1 != null) eraserTutorialStep1.SetActive(false);
            if (eraserTutorialStep2 != null) eraserTutorialStep2.SetActive(false);
            if (magicWandTutorial != null) magicWandTutorial.SetActive(false);

            if (hintTutorialSpotlight != null) hintTutorialSpotlight.SetActive(false);
            if (eraserTutorialStep1Spotlight != null) eraserTutorialStep1Spotlight.SetActive(false);
            if (eraserTutorialStep2Spotlight != null) eraserTutorialStep2Spotlight.SetActive(false);
            if (magicWandTutorialSpotlight != null) magicWandTutorialSpotlight.SetActive(false);
        }
    }
}
