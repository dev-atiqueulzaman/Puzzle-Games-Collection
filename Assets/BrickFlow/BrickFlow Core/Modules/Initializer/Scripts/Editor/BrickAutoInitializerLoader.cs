using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BrickFlow
{
    [InitializeOnLoad]
    public static class BrickAutoInitializerLoader
    {
        static BrickAutoInitializerLoader()
        {
            EditorSceneManager.activeSceneChangedInEditMode += OnSceneChanged;

            RewriteStartScene();
        }

        private static void RewriteStartScene()
        {
            if (BrickCoreEditor.AutoLoadInitializer)
            {
                Scene currentScene = SceneManager.GetActiveScene();
                if (currentScene != null)
                {
                    string path1 = currentScene.path;
                    string path2 = BrickCoreEditor.FOLDER_SCENES;

                    if (!string.IsNullOrEmpty(path1) && !string.IsNullOrEmpty(path2))
                    {
                        path1 = path1.Replace('\\', '/');
                        path2 = path2.Replace('\\', '/');

                        // Scene is located in the default Core Scenes folder
                        // This check is important to ignore all scenes that are outside the default folder
                        // and to allow running them without launching the game from the Init scene
                        if (path1.StartsWith(path2))
                        {
                            if (currentScene.name != BrickCoreEditor.InitSceneName)
                            {
#if UNITY_6000_0_OR_NEWER
                                BrickInitializer initializer = Object.FindFirstObjectByType<BrickInitializer>();
#else
                                BrickInitializer initializer = Object.FindObjectOfType<BrickInitializer>();
#endif

                                if (initializer == null)
                                {
                                    SceneAsset gameScene = BrickEditorUtils.GetAsset<SceneAsset>("Init");
                                    if (gameScene != null)
                                    {
                                        BrickGameLoading.LoadingSceneBuildIndex = currentScene.buildIndex;
                                        EditorSceneManager.playModeStartScene = gameScene;

                                        return;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            BrickGameLoading.LoadingSceneBuildIndex = -1;
            EditorSceneManager.playModeStartScene = null;
        }

        private static void OnSceneChanged(Scene oldScene, Scene newScene)
        {
            RewriteStartScene();
        }
    }
}