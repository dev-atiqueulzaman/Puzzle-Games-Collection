#pragma warning disable 649

using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Watermelon
{
    public class SettingsSoundToggleButton : SettingsButtonBase
    {
        [Header("Sound Toggle")]
        [SerializeField] private Toggle soundToggle;
        [SerializeField] private Image toggleBackground;
        [SerializeField] private RectTransform toggleHandle;
        [SerializeField] private Color toggleOnColor = new Color(0.2f, 0.8f, 0.2f);
        [SerializeField] private Color toggleOffColor = new Color(0.5f, 0.7f, 0.9f);

        [Header("Music Toggle")]
        [SerializeField] private Toggle musicToggle;
        [SerializeField] private Image musicToggleBackground;
        [SerializeField] private RectTransform musicToggleHandle;
        [SerializeField] private Color musicToggleOnColor = new Color(0.2f, 0.8f, 0.2f);
        [SerializeField] private Color musicToggleOffColor = new Color(0.5f, 0.7f, 0.9f);

        [Header("Animation Settings")]
        [SerializeField] private float toggleAnimationDuration = 0.2f;
       // [SerializeField] private Ease toggleEase = Ease.OutQuad;

        private Vector2 handleOnPosition;
        private Vector2 handleOffPosition;
        private Vector2 musicHandleOnPosition;
        private Vector2 musicHandleOffPosition;

        public TextMeshProUGUI versionText;

        private void Start()
        {
            CalculateTogglePositions();
            CalculateMusicTogglePositions();
            RefreshState();

            if (soundToggle != null)
            {
                soundToggle.onValueChanged.AddListener(OnSoundToggleChanged);
            }

            if (musicToggle != null)
            {
                musicToggle.onValueChanged.AddListener(OnMusicToggleChanged);
            }

            versionText.text = "Ver " + Application.version;
        }

        private void OnDestroy()
        {
            if (soundToggle != null)
            {
                soundToggle.onValueChanged.RemoveListener(OnSoundToggleChanged);
            }

            if (musicToggle != null)
            {
                musicToggle.onValueChanged.RemoveListener(OnMusicToggleChanged);
            }
        }

        public override bool IsActive()
        {
            return true;
        }

        // Retained for compatibility with the existing SettingsButtonBase workflow.
        public override void OnClick()
        {
            bool isOn = !global::DataSaver.IsSoundOn();

            if (soundToggle != null)
            {
                soundToggle.isOn = isOn;
            }
            else
            {
                OnSoundToggleChanged(isOn);
            }
        }

        private void OnSoundToggleChanged(bool isOn)
        {
            global::DataSaver.SetSound(isOn);

            float volume = global::DataSaver.GetSoundVolume(1f);
            if (isOn && volume <= 0.00005f)
            {
                volume = 1f;
                global::DataSaver.SetSoundVolume(volume);
            }

            AudioController.SetVolume(isOn ? volume : 0f);
            UpdateToggleVisual(isOn, true);

            if (isOn)
            {
                AudioController.PlaySound(AudioController.Sounds.buttonSound);
            }
        }

        private void OnMusicToggleChanged(bool isOn)
        {
            AudioController.SetMusicEnabled(isOn);
            UpdateMusicToggleVisual(isOn, true);

            if (global::DataSaver.IsSoundOn())
            {
                AudioController.PlaySound(AudioController.Sounds.buttonSound);
            }
        }

        private void RefreshState()
        {
            bool isOn = global::DataSaver.IsSoundOn();

            if (soundToggle != null)
            {
                soundToggle.SetIsOnWithoutNotify(isOn);
            }

            float volume = global::DataSaver.GetSoundVolume(1f);
            if (isOn && volume <= 0.00005f)
            {
                volume = 1f;
            }

            AudioController.SetVolume(isOn ? volume : 0f);
            UpdateToggleVisual(isOn, false);

            bool isMusicOn = global::DataSaver.IsMusicOn();
            if (musicToggle != null)
            {
                musicToggle.SetIsOnWithoutNotify(isMusicOn);
            }

            AudioController.SetMusicEnabled(isMusicOn);
            UpdateMusicToggleVisual(isMusicOn, false);
        }

        private void CalculateMusicTogglePositions()
        {
            if (musicToggleHandle == null || !(musicToggleHandle.parent is RectTransform toggleRect))
            {
                return;
            }

            float padding = (toggleRect.rect.width - musicToggleHandle.rect.width) * 0.5f;
            musicHandleOnPosition = new Vector2(padding, musicToggleHandle.anchoredPosition.y);
            musicHandleOffPosition = new Vector2(-padding, musicToggleHandle.anchoredPosition.y);
        }

        private void UpdateMusicToggleVisual(bool isOn, bool animate)
        {
            if (musicToggleBackground == null || musicToggleHandle == null)
            {
                return;
            }

            Color color = isOn ? musicToggleOnColor : musicToggleOffColor;
            Vector2 position = isOn ? musicHandleOnPosition : musicHandleOffPosition;

            if (animate)
            {
                musicToggleBackground.DOColor(color, toggleAnimationDuration);
                musicToggleHandle.DOAnchorPos(position, toggleAnimationDuration);
            }
            else
            {
                musicToggleBackground.color = color;
                musicToggleHandle.anchoredPosition = position;
            }
        }

        private void CalculateTogglePositions()
        {
            if (toggleHandle == null || !(toggleHandle.parent is RectTransform toggleRect))
            {
                return;
            }

            float padding = (toggleRect.rect.width - toggleHandle.rect.width) * 0.5f;
            handleOnPosition = new Vector2(padding, toggleHandle.anchoredPosition.y);
            handleOffPosition = new Vector2(-padding, toggleHandle.anchoredPosition.y);
        }

        private void UpdateToggleVisual(bool isOn, bool animate)
        {
            if (toggleBackground == null || toggleHandle == null)
            {
                return;
            }

            Color color = isOn ? toggleOnColor : toggleOffColor;
            Vector2 position = isOn ? handleOnPosition : handleOffPosition;

            if (animate)
            {
                toggleBackground.DOColor(color, toggleAnimationDuration)/*.SetEase(toggleEase)*/;
                toggleHandle.DOAnchorPos(position, toggleAnimationDuration)/*.SetEase(toggleEase)*/;
            }
            else
            {
                toggleBackground.color = color;
                toggleHandle.anchoredPosition = position;
            }
        }

          public void BackButton()
        {
            this.gameObject.SetActive(false);
            if (global::DataSaver.IsSoundOn())
            {
                AudioController.PlaySound(AudioController.Sounds.buttonSound);
            }
        }

            public void OnPrivacyBtn()
    {
         if (global::DataSaver.IsSoundOn())
            {
                AudioController.PlaySound(AudioController.Sounds.buttonSound);
            }
        Application.OpenURL("https://sites.google.com/view/cybrongamesstudio/home");
    }
    }
}
