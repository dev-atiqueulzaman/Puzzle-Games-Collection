using UnityEngine;

namespace BrickFlow
{
    [BrickStaticUnload]
    [RequireComponent(typeof(AudioSource))]
    public class BrickMusicSource : MonoBehaviour
    {
        private const float DEFAULT_FADE_DURATION = 0.3f;

        private static BrickMusicSource defaultMusicSource;

        private static BrickMusicSource activeMusicSource;
        public static BrickMusicSource ActiveMusicSource => activeMusicSource;

        [SerializeField] bool activateAutomatically = false;

        private AudioSource audioSource;
        public AudioSource AudioSource => audioSource;

        private BrickTweenCase fadeTweenCase;

        private float volumeMultiplier = 1.0f;

        private void Start()
        {
            if(activateAutomatically)
            {
                Init();
                Activate();
            }
        }

        public void Init()
        {
            audioSource = GetComponent<AudioSource>();
            audioSource.loop = true;
            audioSource.playOnAwake = false;

            volumeMultiplier = audioSource.volume;

            audioSource.volume = BrickAudioController.GetVolume(BrickAudioType.Music) * volumeMultiplier;

            BrickAudioController.VolumeChanged += OnVolumeChanged;
        }

        public void Unload()
        {
            BrickAudioController.VolumeChanged -= OnVolumeChanged;
        }

        private void OnDestroy()
        {
            BrickAudioController.VolumeChanged -= OnVolumeChanged;
        }

        public void SetAsDefault()
        {
            defaultMusicSource = this;
        }

        public void Activate()
        {
            if (activeMusicSource == this) return;

            if(activeMusicSource != null)
            {
                activeMusicSource.audioSource.volume = 0.0f;
                activeMusicSource.audioSource.Stop();
            }

            audioSource.Play();

            Fade(1.0f, DEFAULT_FADE_DURATION);

            activeMusicSource = this;
        }

        public void SetVolume(float volume)
        {
            audioSource.volume = volume * BrickAudioController.GetVolume(BrickAudioType.Music) * volumeMultiplier;
        }

        public void Fade(float value, float duration, float delay = 0, SimpleCallback onComplete = null)
        {
            fadeTweenCase.KillActive();

            fadeTweenCase = Tween.DoFloat(audioSource.volume, value, duration, (value) =>
            {
                audioSource.volume = value * BrickAudioController.GetVolume(BrickAudioType.Music) * volumeMultiplier;
            }, delay).OnComplete(onComplete);
        }

        private void OnVolumeChanged(BrickAudioType audioType, float volume)
        {
            if (audioType != BrickAudioType.Music) return;

            audioSource.volume = volume * volumeMultiplier;
        }

        public bool IsActive()
        {
            return activeMusicSource == this;
        }

        public static void ActivateDefault()
        {
            if (activeMusicSource == defaultMusicSource) return;

            defaultMusicSource.Activate();
        }

        private static void UnloadStatic()
        {
            defaultMusicSource = null;
            activeMusicSource = null;
        }
    }
}