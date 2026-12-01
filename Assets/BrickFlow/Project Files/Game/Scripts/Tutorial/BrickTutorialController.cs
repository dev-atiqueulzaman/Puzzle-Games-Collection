using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    public class BrickTutorialController : MonoBehaviour
    {
        private static BrickTutorialController tutorialController;
        private static List<BrickITutorial> registeredTutorials = new List<BrickITutorial>();

        [SerializeField] BrickTutorialCanvasController tutorialCanvasController;

        private static bool isTutorialSkipped;

        public void Init()
        {
            tutorialController = this;

            isTutorialSkipped = BrickTutorialHelper.IsTutorialSkipped();

            tutorialCanvasController.Init();
        }

        private void OnDestroy()
        {
            if(!registeredTutorials.IsNullOrEmpty())
            {
                foreach(BrickITutorial tutorial in registeredTutorials)
                {
                    tutorial.Unload();
                }

                registeredTutorials.Clear();
            }
        }

        public static BrickITutorial GetTutorial(BrickTutorialID tutorialID)
        {
            for(int i = 0; i < registeredTutorials.Count; i++)
            {
                if (registeredTutorials[i].BrickTutorialID == tutorialID)
                {
                    if (!registeredTutorials[i].IsInitialised)
                        registeredTutorials[i].Init();

                    if (isTutorialSkipped)
                        registeredTutorials[i].FinishTutorial();

                    return registeredTutorials[i];
                }
            }

            return null;
        }

        public static void ActivateTutorial(BrickITutorial tutorial)
        {
            if (!tutorial.IsInitialised)
                tutorial.Init();

            if (isTutorialSkipped)
                tutorial.FinishTutorial();
        }

        public static void RegisterTutorial(BrickITutorial tutorial)
        {
            if (registeredTutorials.FindIndex(x => x == tutorial) != -1)
                return;

            // Add tutorial to list
            registeredTutorials.Add(tutorial);
        }

        public static void RemoveTutorial(BrickITutorial tutorial)
        {
            int tutorialIndex = registeredTutorials.FindIndex(x => x == tutorial);
            if (tutorialIndex != -1)
            {
                // Remove tutorial from list
                registeredTutorials.RemoveAt(tutorialIndex);
            }
        }
    }
}