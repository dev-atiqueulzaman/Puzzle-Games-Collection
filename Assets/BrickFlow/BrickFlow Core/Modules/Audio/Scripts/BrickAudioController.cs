using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    [BrickStaticUnload]
    public static class BrickAudioController
    {
        private static List<BrickAudioSourceCase> audioSourcesPool;

        private static BrickAudioClips audioClips;
        public static BrickAudioClips BrickAudioClips => audioClips;

        private static AudioListener audioListener;
        public static AudioListener AudioListener => audioListener;

        // Default 3D audio settings
        private static float maxDistance = 30;
        private static float spread = 180;
        private static AnimationCurve rolloffCurve = new AnimationCurve(new Keyframe(0.0f, 1.0f), new Keyframe(1.0f, 0.0f));

        public static OnVolumeChangedCallback VolumeChanged;

        private static Dictionary<BrickAudioType, float> volumeDictionary;

        public static void Init(BrickAudioClips audioClips, int audioSourcesPoolSize)
        {
            if (audioClips == null)
            {
                Debug.LogError("[BrickAudioController]: Audio Clips is NULL! Please assign audio clips scriptable on Audio Controller script.");

                return;
            }

            // Music/Sound on-off state is shared with every minigame in the project,
            // so it is sourced from the central DataSaver instead of BrickFlow's own save file.
            volumeDictionary = new Dictionary<BrickAudioType, float>
            {
                { BrickAudioType.Music, DataSaver.IsMusicOn() ? 1f : 0f },
                { BrickAudioType.Sound, DataSaver.IsSoundOn() ? 1f : 0f }
            };

            // Create audio listener
            CreateAudioListener();

            BrickAudioController.audioClips = audioClips;

            //Create audio source objects
            audioSourcesPool = new List<BrickAudioSourceCase>();
            for (int i = 0; i < audioSourcesPoolSize; i++)
            {
                audioSourcesPool.Add(new BrickAudioSourceCase());
            }
        }

        public static void OverrideDefault3DAudioSettings(float maxDistance, float spread, AnimationCurve rolloffCurve)
        {
            BrickAudioController.maxDistance = maxDistance;
            BrickAudioController.spread = spread;
            BrickAudioController.rolloffCurve = rolloffCurve;
        }

        public static void ApplyDefaultSettings(ref AudioSource audioSource)
        {
            audioSource.maxDistance = maxDistance;
            audioSource.spread = spread;
            audioSource.rolloffMode = AudioRolloffMode.Custom;
            audioSource.SetCustomCurve(AudioSourceCurveType.CustomRolloff, rolloffCurve);
        }

        private static void CreateAudioListener()
        {
            if (audioListener != null)
                return;

            // Create game object for listener
            GameObject listenerObject = new GameObject("[AUDIO LISTENER]");
            listenerObject.transform.position = Vector3.zero;

            // Mark as non-destroyable
            GameObject.DontDestroyOnLoad(listenerObject);

            // Add listener component to created object
            audioListener = listenerObject.AddComponent<AudioListener>();
        }

        public static Transform AttachAudioListener(Transform parentObject)
        {
            if (audioListener == null)
                CreateAudioListener();

            Transform audioListenerTransform = audioListener.transform;
            audioListenerTransform.SetParent(parentObject);
            audioListenerTransform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);

            return audioListenerTransform;
        }

        public static void ResetAudioLisenerParent()
        {
            if (audioListener == null) return;

            audioListener.transform.SetParent(null);

            GameObject.DontDestroyOnLoad(audioListener.gameObject);
        }

        /// <summary>
        /// Stop all active streams
        /// </summary>
        public static void ReleaseSources()
        {
            foreach(BrickAudioSourceCase sourceCase in audioSourcesPool)
            {
                if(sourceCase.IsPlaying)
                {
                    sourceCase.AudioSource.Stop();
                }
            }
        }

        public static void PlaySound(AudioClip clip, float volumePercentage = 1.0f, float pitch = 1.0f, float minDelay = 0f)
        {
            if (clip == null)
                Debug.LogError("[BrickAudioController]: Audio clip is null");

            BrickAudioSourceCase sourceCase = GetAudioSource();

            AudioSource source = sourceCase.AudioSource;
            source.spatialBlend = 0.0f; // 2D sound
            source.pitch = pitch;

            sourceCase.Play(clip, volumePercentage, BrickAudioType.Sound);
        }

        public static void PlaySound(AudioClip clip, Vector3 position, float volumePercentage = 1.0f, float pitch = 1.0f, float minDelay = 0f)
        {
            if (clip == null)
                Debug.LogError("[BrickAudioController]: Audio clip is null");

            BrickAudioSourceCase sourceCase = GetAudioSource();

            AudioSource source = sourceCase.AudioSource;
            source.transform.position = position;
            source.spatialBlend = 1.0f; // 3D sound
            source.pitch = pitch;

            sourceCase.Play(clip, volumePercentage, BrickAudioType.Sound);
        }

        private static BrickAudioSourceCase GetAudioSource()
        {
            foreach(BrickAudioSourceCase audioSource in audioSourcesPool)
            {
                if (!audioSource.IsPlaying)
                {
                    return audioSource;
                }
            }

            BrickAudioSourceCase createdSource = new BrickAudioSourceCase();
            audioSourcesPool.Add(createdSource);

            return createdSource;
        }

        public static void SetVolume(BrickAudioType audioType, float volume)
        {
            foreach (BrickAudioSourceCase audioSource in audioSourcesPool)
            {
                audioSource.OverrideVolume(audioType, volume);
            }

            volumeDictionary[audioType] = volume;

            switch (audioType)
            {
                case BrickAudioType.Music:
                    DataSaver.SetMusic(volume > 0f);
                    break;
                case BrickAudioType.Sound:
                    DataSaver.SetSound(volume > 0f);
                    break;
            }

            VolumeChanged?.Invoke(audioType, volume);
        }

        public static float GetVolume(BrickAudioType audioType)
        {
            if (volumeDictionary.ContainsKey(audioType))
                return volumeDictionary[audioType];

            return 1.0f;
        }

        public static bool IsAudioTypeActive(BrickAudioType audioType)
        {
            return GetVolume(audioType) == 1.0f;
        }

        private static void UnloadStatic()
        {
            audioSourcesPool = null;

            audioClips = null;
            audioListener = null;

            volumeDictionary = null;

            VolumeChanged = null;
        }

        public delegate void OnVolumeChangedCallback(BrickAudioType audioType, float volume);
    }

    public enum BrickAudioType
    {
        Music = 0,
        Sound = 1
    }
}