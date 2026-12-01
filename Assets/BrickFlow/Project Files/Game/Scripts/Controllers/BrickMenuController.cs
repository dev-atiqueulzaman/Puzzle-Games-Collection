using UnityEngine;
using UnityEngine.SceneManagement;
using BrickFlow.SkinStore;

namespace BrickFlow
{
    public class BrickMenuController : MonoBehaviour
    {
        [SerializeField] BrickUIController uiController;

        private static BrickParticlesController particlesController;
        private static BrickFloatingTextController floatingTextController;
        private static BrickSkinController skinController;
        private static BrickSkinStoreController skinStoreController;
        private static BrickPUController puController;

        private void Awake()
        {
            BrickGameData gameData = BrickGameData.Data;
            if (gameData == null)
                Debug.LogError("BrickGameData is null. Please add the Game Settings component to the Project Init Settings and link Game Data scriptable object.");

            // Cache components
            gameObject.CacheComponent(out particlesController);
            gameObject.CacheComponent(out floatingTextController);
            gameObject.CacheComponent(out skinController);
            gameObject.CacheComponent(out skinStoreController);
            gameObject.CacheComponent(out puController);

            // Initialize UI Controller to let other classes use BrickUIController.GetPage method
            uiController.Init();

            // Initialize other controllers
            particlesController.Init();
            floatingTextController.Init();

            puController.Init();

            skinController.Init();
            skinStoreController.Init(skinController);

            // Initialize currency cloud and pages
            uiController.InitPages();
        }

        private void Start()
        {
            // Display default page
            BrickUIController.ShowPage<BrickUIMainMenu>();
        }

        public static void OnMapLevelClicked(int levelID)
        {
            if (BrickLivesSystem.Lives > 0 || BrickLivesSystem.InfiniteMode)
            {
                BrickLivesSystem.LockLife();

                LoadGame(levelID);
            }
            else
            {
                BrickUIAddLivesPanel.Show((lifeRecieved) =>
                {
                    if(lifeRecieved)
                    {
                        BrickLivesSystem.LockLife();

                        LoadGame(levelID);
                    }
                });
            }
        }

        public static void LoadGame(int levelID)
        {
            BrickActiveSession session = BrickActiveSession.Current;
            session.SetLevelIndex(levelID);

            BrickOverlay.Show(0.3f, () =>
            {
                Unload(() =>
                {
                    SceneManager.LoadScene(BrickGameConsts.SCENE_GAME);
                });
            }, true);
        }

        public static void Unload(SimpleCallback onUnloaded)
        {
            // Do menu unload

            onUnloaded?.Invoke();
        }

        public static void OnPlayButtonClicked()
        {
            BrickLevelSave levelSave = BrickSaveController.GetSaveObject<BrickLevelSave>();

            OnMapLevelClicked(levelSave.MaxReachedLevelIndex);
        }
    }
}