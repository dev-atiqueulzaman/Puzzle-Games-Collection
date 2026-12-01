#pragma warning disable 0649

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Watermelon
{
    [DefaultExecutionOrder(-999)]
    [HelpURL("https://docs.google.com/document/d/1ORNWkFMZ5_Cc-BUgu9Ds1DjMjR4ozMCyr6p_GGdyCZk")]
    public class Initialiser : MonoBehaviour
    {
        [SerializeField] ProjectInitSettings initSettings;
        [SerializeField] Canvas systemCanvas;

        [Space]
        [SerializeField] ScreenSettings screenSettings;

        public static Canvas SystemCanvas;
        public static GameObject InitialiserGameObject;

        public static bool IsInititalized { get; private set; }
        public static bool IsStartInitialized { get; private set; }
        public static ProjectInitSettings InitSettings { get; private set; }

        public void Awake()
        {
            screenSettings.Initialise();

            if (!IsInititalized)
            {
                IsInititalized = true;

                InitSettings = initSettings;
                SystemCanvas = systemCanvas;
                InitialiserGameObject = gameObject;

               //DontDestroyOnLoad(gameObject);

                initSettings.Initialise(this);
            }
        }

        public void Start()
        {
            Initialise(true);
        }

        public void Initialise(bool loadingScene)
        {
            if (!IsStartInitialized)
            {
                // Initialise components
                initSettings.StartInit(this);

                // Create audio listener
                AudioController.CreateAudioListener();

                IsStartInitialized = true;

                //if (loadingScene)
                //{
                  //  GameLoading.LoadGameScene();
                //}
                //else
                //{
                //    GameLoading.SimpleLoad();
                //}
            }
        }

        public static void DestroyInitialiser()
        {
            if (InitialiserGameObject != null)
            {
                GameObject initialiserObject = InitialiserGameObject;

                ResetState();
                Destroy(initialiserObject);
            }
            else
            {
                ResetState();
            }
        }

        public static bool IsModuleInitialised(Type moduleType)
        {
            ProjectInitSettings projectInitSettings = InitSettings;

            InitModule[] coreModules = null;
            InitModule[] initModules = null;

#if UNITY_EDITOR
            if (!IsInititalized)
            {
                projectInitSettings = RuntimeEditorUtils.GetAssetByName<ProjectInitSettings>();
            }
#endif

            if (projectInitSettings != null)
            {
                coreModules = projectInitSettings.CoreModules;
                initModules = projectInitSettings.InitModules;
            }

            for (int i = 0; i < coreModules.Length; i++)
            {
                if (coreModules[i].GetType() == moduleType)
                {
                    return true;
                }
            }

            for (int i = 0; i < initModules.Length; i++)
            {
                if (initModules[i].GetType() == moduleType)
                {
                    return true;
                }
            }

            return false;
        }

        private void OnDestroy()
        {
            if (InitialiserGameObject == gameObject || InitialiserGameObject == null)
            {
                ResetState();
            }

#if UNITY_EDITOR
            SaveController.ForceSave();
#endif
        }

        private static void ResetState()
        {
            IsInititalized = false;
            IsStartInitialized = false;
            InitSettings = null;
            SystemCanvas = null;
            InitialiserGameObject = null;
        }

        private void OnApplicationFocus(bool focus)
        {
#if !UNITY_EDITOR
            if(!focus) SaveController.Save();
#endif
        }
    }
}
