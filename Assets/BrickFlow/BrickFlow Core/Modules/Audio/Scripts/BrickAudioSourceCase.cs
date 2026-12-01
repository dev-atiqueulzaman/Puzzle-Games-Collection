using UnityEngine;

namespace BrickFlow
{
    public class BrickAudioSourceCase
    {
        private AudioSource audioSource;
        public AudioSource AudioSource => audioSource;

        public bool IsPlaying => audioSource.isPlaying;

        private BrickAudioType audioType;
        private float clipVolume;

        private GameObject gameObject;
        public GameObject GameObject => gameObject;

        public BrickAudioSourceCase()
        {
            gameObject = new GameObject("[AUDIO SOURCE OBJECT]");

            GameObject.DontDestroyOnLoad(gameObject);

            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;

            BrickAudioController.ApplyDefaultSettings(ref audioSource);
        }

        public void Play(AudioClip audioClip, float clipVolume, BrickAudioType type = BrickAudioType.Sound)
        {
            audioType = type;

            audioSource.clip = audioClip;
            audioSource.volume = clipVolume * BrickAudioController.GetVolume(audioType);

            audioSource.Play();
        }

        public void OverrideVolume(BrickAudioType type, float volume)
        {
            if (!audioSource.isPlaying || audioType != type) return;

            audioSource.volume = volume * clipVolume;
        }
    }
}