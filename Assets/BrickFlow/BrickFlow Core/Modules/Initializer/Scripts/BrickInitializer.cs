#pragma warning disable 0649

using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BrickFlow
{
    [DefaultExecutionOrder(-999)]
    public class BrickInitializer : MonoBehaviour
    {
        private static BrickInitializer initializer;

        [SerializeField] BrickProjectInitSettings initSettings;
        [SerializeField] BrickSDKInitializer sdkInitializer;
        [SerializeField] BrickSystemMessage systemMessage;
        [SerializeField] BrickMusicSource globalMusicSource;
        [SerializeField] EventSystem eventSystem;

        public static GameObject GameObject { get; private set; }
        public static Transform Transform { get; private set; }

        public static BrickProjectInitSettings InitSettings { get; private set; }

        public void Init()
        {
            if (initializer != null) return;

            initializer = this;

            InitSettings = initSettings;

            GameObject = gameObject;
            Transform = transform;

#if MODULE_INPUT_SYSTEM
            eventSystem.gameObject.GetOrSetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            eventSystem.gameObject.GetOrSetComponent<StandaloneInputModule>();
#endif

            systemMessage.Init();

            BrickAnalyticsModules.Init();

            DontDestroyOnLoad(gameObject);
        }

        public void InitModules()
        {
            initSettings.Init(this);

            BrickStaticModules.InitStaticModules();

            if (globalMusicSource != null)
            {
                globalMusicSource.Init();
                globalMusicSource.Activate();
            }
        }

        public void InitSDKs()
        {
            sdkInitializer.Init();
        }
    }
}
