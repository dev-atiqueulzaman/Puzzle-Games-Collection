using UnityEngine;

namespace BrickFlow
{
    [BrickStaticUnload]
    public static class BrickHaptic
    {
        public static readonly BrickHapticData HAPTIC_LIGHT = new BrickHapticData(0.14f, 0.4f);
        public static readonly BrickHapticData HAPTIC_MEDIUM = new BrickHapticData(0.14f, 0.6f);
        public static readonly BrickHapticData HAPTIC_HARD = new BrickHapticData(0.14f, 0.8f);

        public static readonly BrickHapticPattern PATTERN_LIGHT = new BrickHapticPattern("light", new BrickHapticEvent[] { new BrickHapticEvent() { Duration = 0.3f, Intensity = 1.0f, Sharpness = 0.0f, StartTime = 0.0f } });

        private static bool isActive;
        public static bool IsActive
        {
            get { return PlayerPrefs.HasKey("HAPTIC_STATE") ? PlayerPrefs.GetInt("HAPTIC_STATE") == 1 : isActive; }
            set
            {
                isActive = value;

                save.IsActive = value;

                BrickSaveController.MarkAsSaveIsRequired();

                if (BrickVerboseLogging)
                    Debug.Log(string.Format("[BrickHaptic]: BrickHaptic state changed: {0}", isActive ? "Active" : "Disabled"));

                StateChanged?.Invoke(value);
            }
        }

        public static bool IsInitialized { get; private set; }
        public static bool BrickVerboseLogging { get; private set; }

        private static readonly BrickBaseHapticWrapper WRAPPER = GetPlatformWrapper();

        private static BrickHapticSave save;

        public static event SimpleBoolCallback StateChanged;

        public static void Init()
        {
            // Get saved state
            save = BrickSaveController.GetSaveObject<BrickHapticSave>("haptic");

            // Set saved state
            // The settings button choice wins over the module save
            isActive = PlayerPrefs.HasKey("HAPTIC_STATE") ? PlayerPrefs.GetInt("HAPTIC_STATE") == 1 : save.IsActive;

            if (WRAPPER == null)
            {
                Debug.LogWarning("[BrickHaptic]: Unsupported platform");

                return;
            }

            // Mark as Initialized
            IsInitialized = true;

            // Initialize platform handler
            WRAPPER.Init();

            // Register default patterns
            WRAPPER.RegisterPattern(PATTERN_LIGHT);
        }

        public static void RegisterPattern(BrickHapticPattern hapticPattern)
        {
            if (WRAPPER == null) return;

            WRAPPER.RegisterPattern(hapticPattern);
        }

        public static void Play(BrickHapticData hapticData)
        {
            Play(hapticData.Duration, hapticData.Intensity);
        }

        public static void Play(float duration, float intensity = 1.0f)
        {
            if (!IsActive) return;

            if (WRAPPER == null) return;

            if (duration <= 0) return;

            WRAPPER.Play(duration, intensity);
        }

        public static void Play(BrickHapticPattern pattern)
        {
            if (!IsActive) return;

            if (WRAPPER == null) return;

            WRAPPER.Play(pattern.ID);
        }

        public static void Play(string patternID)
        {
            if (!IsActive) return;

            if (WRAPPER == null) return;

            WRAPPER.Play(patternID);
        }

        public static void EnableVerboseLogging()
        {
            BrickVerboseLogging = true;
        }

        private static BrickBaseHapticWrapper GetPlatformWrapper()
        {
#if UNITY_EDITOR
            return new BrickEditorHapticWrapper();
#elif UNITY_IOS
            return new BrickIOSHapticWrapper();
#elif UNITY_ANDROID
            return new BrickAndroidHapticWrapper();
#elif UNITY_WEBGL
            return new BrickWebGLHapticWrapper();
#else
            return null;
#endif
        }

        private static void UnloadStatic()
        {
            isActive = false;

            IsInitialized = false;
            BrickVerboseLogging = false;

            save = null;

            StateChanged = null;
        }
    }
}
