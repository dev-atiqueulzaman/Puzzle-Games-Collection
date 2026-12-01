using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System;

namespace BrickFlow
{
    [BrickStaticUnload]
    public class BrickGameLoading : MonoBehaviour
    {
        private const float MINIMUM_LOADING_TIME = 2.0f;

        private static BrickGameLoading gameLoading;

        [SerializeField] BrickInitializer initializer;
        [SerializeField] BrickLoadingGraphics loadingGraphics;

        [Space]
        [Tooltip("If manual mode is enabled, the loading screen will be active until BrickGameLoading.MarkAsReadyToHide method has been called.")]
        [SerializeField] bool useManualControl;
        [SerializeField] bool checkNetworkConnection = true;

        private BrickRemoteConfigHandler remoteConfigHandler;

        private static AsyncOperation loadingOperation;

        private static bool isReadyToHide;

        private static string loadingMessage;
        private static List<BrickLoadingTask> loadingTasks = new List<BrickLoadingTask>();

        private Coroutine initCoroutine;

        public static int LoadingSceneBuildIndex = -1;

        private void Awake()
        {
            gameLoading = this;

            DontDestroyOnLoad(gameObject);

            remoteConfigHandler = initializer.GetComponent<BrickRemoteConfigHandler>();

            initializer.Init();
            loadingGraphics.Init(this);

            initCoroutine = StartCoroutine(ConnectionCheckCoroutine());

           // Invoke(nameof(ShowAppOpenAd), 0.5f);
        }

        //void ShowAppOpenAd()
        //{
        //    AdsAdapter.canShowAppOpen = true;
        //    AdsAdapter.showAppOpenWithDelay(() => { Debug.Log("Showing App Opne Ad in Splash"); }, true);
        //}

        public void RetryConnection()
        {
            if(initCoroutine == null)
            {
                initCoroutine = StartCoroutine(ConnectionCheckCoroutine());
            }
        }

        private IEnumerator ConnectionCheckCoroutine()
        {
            loadingGraphics.HideErrorMessage();
            loadingGraphics.SetLoadingState(0.0f, "Checking connection..");

            if(checkNetworkConnection)
            {
                bool isConnected = false;

                BrickNetworkConnection networkConnection = new BrickNetworkConnection("https://google.com/");
                IEnumerator connectionCheck = networkConnection.CheckConnection((state) => isConnected = state);

                yield return connectionCheck;

                if (!isConnected)
                {
                    loadingGraphics.ShowErrorMessage("Connection error");

                    initCoroutine = null;

                    yield break;
                }
            }

            if(remoteConfigHandler != null)
            {
                bool isConfigLoaded = false;

                loadingGraphics.SetLoadingState(0.1f, "Loading Data..");

                IEnumerator configLoad = remoteConfigHandler.LoadConfig((state) => isConfigLoaded = state);

                yield return configLoad; 
                
                if (!isConfigLoaded)
                {
                    loadingGraphics.ShowErrorMessage("Failed to load data");

                    initCoroutine = null;

                    yield break;
                }
            }
            else
            {
                loadingGraphics.SetLoadingState(0.1f, "Loading..");
            }

            initializer.InitModules();
            initializer.InitSDKs();

            int taskIndex = 0;
            while (taskIndex < loadingTasks.Count)
            {
                if (!loadingTasks[taskIndex].IsActive)
                    loadingTasks[taskIndex].Activate();

                if (loadingTasks[taskIndex].IsFinished)
                {
                    taskIndex++;
                }

                yield return null;
            }

            float realtimeSinceStartup = Time.realtimeSinceStartup;

            int sceneIndex = LoadingSceneBuildIndex;
            if(sceneIndex == -1)
            {
                sceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
                if (SceneManager.sceneCount < sceneIndex)
                    Debug.Log("[Loading]: First scene is missing!");
            }

            float minimumFinishTime = realtimeSinceStartup + MINIMUM_LOADING_TIME;

            loadingOperation = SceneManager.LoadSceneAsync(sceneIndex);

            loadingMessage = "Loading..";

            while (!loadingOperation.isDone || realtimeSinceStartup < minimumFinishTime)
            {
                yield return null;

                realtimeSinceStartup = Time.realtimeSinceStartup;

                loadingGraphics.SetLoadingState(Mathf.Lerp(0.2f, 0.9f, loadingOperation.progress), loadingMessage);
            }

            loadingGraphics.SetLoadingState(1.0f, "Completed");

            if (useManualControl)
            {
                // Debug check if MarkAsReadyToHide is implemented
                Tween.DelayedCall(10, () =>
                {
                    if (!isReadyToHide)
                        Debug.LogError("[Loading]: Seems like you forget to call MarkAsReadyToHide method to finish the loading process.");
                });

                while (!isReadyToHide)
                {
                    yield return null;
                }
            }

            loadingGraphics.OnLoadingFinished();

            Destroy(gameObject);
        }

        public static void SetLoadingMessage(string message)
        {
            loadingMessage = message;

            float progress = 0.0f;
            if (loadingOperation != null)
                progress = loadingOperation.progress;
        }

        public static void AddTask(BrickLoadingTask loadingTask)
        {
            loadingTasks.Add(loadingTask);
        }

        public static void MarkAsReadyToHide()
        {
            isReadyToHide = true;
        }

        private static void UnloadStatic()
        {
            isReadyToHide = false;
            loadingTasks.Clear();
        }

        public delegate void LoadingCallback(float state, string message);
    }
}