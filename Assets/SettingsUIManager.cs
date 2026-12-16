using GoogleMobileAds.Ump.Api;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if MT_DOTWEEN
using DG.Tweening;
#endif

namespace MultiTechStudio.EscapeGame
{
    /// <summary>
    /// Manages the settings UI panel with toggle switches for Sound, Music, and other settings.
    /// </summary>
    public class SettingsUIManager : MonoBehaviour
    {
        private SoundManager SoundManager => SoundManager.Instance;
        [Header("Settings Panel")]
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private Button closeButton;
        public TextMeshProUGUI versionText;

        [Header("Sound Toggle")]
        [SerializeField] private Toggle soundToggle;
        [SerializeField] private Image soundToggleBackground;
        [SerializeField] private RectTransform soundToggleHandle;
        [SerializeField] private Color soundToggleOnColor = new Color(0.2f, 0.8f, 0.2f); // Green
        [SerializeField] private Color soundToggleOffColor = new Color(0.5f, 0.7f, 0.9f); // Light Blue

        [Header("Music Toggle")]
        [SerializeField] private Toggle musicToggle;
        [SerializeField] private Image musicToggleBackground;
        [SerializeField] private RectTransform musicToggleHandle;
        [SerializeField] private Color musicToggleOnColor = new Color(0.2f, 0.8f, 0.2f); // Green
        [SerializeField] private Color musicToggleOffColor = new Color(0.5f, 0.7f, 0.9f); // Light Blue

        [Header("Vibration Toggle")]
        [SerializeField] private Toggle vibrationToggle;
        [SerializeField] private Image vibrationToggleBackground;
        [SerializeField] private RectTransform vibrationToggleHandle;

        [Header("Purchases and Privacy")]
        [SerializeField] private Button removeAdsButton;
        [SerializeField] private TextMeshProUGUI removeAdsLabel;
        [SerializeField] private Button restoreButton;
        [SerializeField] private Button privacyOptionsButton;

        [Header("Animation Settings")]
        [SerializeField] private float toggleAnimationDuration = 0.2f;
#if MT_DOTWEEN
        [SerializeField] private Ease toggleEase = Ease.OutQuad;
#endif

        private Vector2 _toggleHandleOnPosition;
        private Vector2 _toggleHandleOffPosition;

        void Start()
        {
            InitializeToggles();
            SetupButtonListeners();
            versionText.text = "Ver " + Application.version;
            SetupStoreButtons();
        }

        // Remove Ads and Restore Purchases are hidden for now; set to true to bring them back.
        private static readonly bool ShowStoreButtons = false;

        private void SetupStoreButtons()
        {
            if (removeAdsButton != null) removeAdsButton.onClick.AddListener(HubStore.BuyNoAds);
            if (restoreButton != null) restoreButton.onClick.AddListener(HubStore.Restore);
            if (privacyOptionsButton != null)
                privacyOptionsButton.onClick.AddListener(() => ConsentForm.ShowPrivacyOptionsForm(error =>
                {
                    if (error != null) Debug.LogWarning("Privacy options: " + error.Message);
                }));

            HubStore.Changed += RefreshStoreButtons;
            HubStore.Connect();
            RefreshStoreButtons();
        }

        private void RefreshStoreButtons()
        {
            if (removeAdsButton != null) removeAdsButton.gameObject.SetActive(ShowStoreButtons && !HubStore.OwnsNoAds);
            if (restoreButton != null) restoreButton.gameObject.SetActive(ShowStoreButtons);
            if (removeAdsLabel != null) removeAdsLabel.text = ("Remove Ads " + HubStore.Price).Trim();
            // Only users in regions that require it get the consent form again
            if (privacyOptionsButton != null)
                privacyOptionsButton.gameObject.SetActive(
                    ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required);
        }

        private void InitializeToggles()
        {
            // Calculate toggle handle positions
            if (soundToggleHandle != null)
                CalculateTogglePositions(soundToggleHandle);
            else if (musicToggleHandle != null)
                CalculateTogglePositions(musicToggleHandle);

            // Initialize sound toggle
            if (soundToggle != null)
            {
                soundToggle.isOn = DataSaver.IsSoundOn();
                UpdateSoundToggleVisual(soundToggle.isOn, false);
                soundToggle.onValueChanged.AddListener(OnSoundToggleChanged);
            }

            // Initialize music toggle
            if (musicToggle != null)
            {
                musicToggle.isOn = DataSaver.IsMusicOn();
                UpdateMusicToggleVisual(musicToggle.isOn, false);
                musicToggle.onValueChanged.AddListener(OnMusicToggleChanged);
            }

            if (vibrationToggle != null)
            {
                vibrationToggle.SetIsOnWithoutNotify(DataSaver.IsVibrationOn());
                UpdateVibrationToggleVisual(vibrationToggle.isOn, false);
                vibrationToggle.onValueChanged.AddListener(OnVibrationToggleChanged);
            }

        }

        private void CalculateTogglePositions(RectTransform handle)
        {
            // Get the parent toggle background to calculate positions
            RectTransform toggleRect = handle.parent as RectTransform;
            if (toggleRect == null) return;

            float toggleWidth = toggleRect.rect.width;
            float handleWidth = handle.rect.width;
            float padding = (toggleWidth - handleWidth) * 0.5f;

            // ON position: handle on the right
            _toggleHandleOnPosition = new Vector2(padding, 0);
            // OFF position: handle on the left
            _toggleHandleOffPosition = new Vector2(-padding, 0);
        }

        private void SetupButtonListeners()
        {
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(CloseSettings);
            }
        }

        private void OnSoundToggleChanged(bool isOn)
        {
            if (SoundManager != null)
                SoundManager.SetSoundEnabled(isOn);
            else
                DataSaver.SetSound(isOn);

            UpdateSoundToggleVisual(isOn, true);

            // Play toggle sound (only if sound is enabled)
            if (SoundManager != null && SoundManager.SoundEnabled)
            {
                SoundManager.PlaySound("button");
            }
        }

        private void OnMusicToggleChanged(bool isOn)
        {
            if (SoundManager != null)
                SoundManager.SetMusicEnabled(isOn);
            else
                DataSaver.SetMusic(isOn);

            UpdateMusicToggleVisual(isOn, true);

            // Play toggle sound (only if sound is enabled)
            if (SoundManager != null && SoundManager.SoundEnabled)
            {
                SoundManager.PlaySound("button");
            }
        }

        private void OnVibrationToggleChanged(bool isOn)
        {
            DataSaver.SetVibration(isOn);
            UpdateVibrationToggleVisual(isOn, true);

            if (SoundManager != null && SoundManager.SoundEnabled)
                SoundManager.PlaySound("button");
        }

        private void UpdateVibrationToggleVisual(bool isOn, bool animate)
        {
            if (vibrationToggleBackground == null || vibrationToggleHandle == null) return;

            Color color = isOn ? soundToggleOnColor : soundToggleOffColor;
            Vector2 position = isOn ? _toggleHandleOnPosition : _toggleHandleOffPosition;
#if MT_DOTWEEN
            if (animate)
            {
                vibrationToggleBackground.DOColor(color, toggleAnimationDuration).SetEase(toggleEase);
                vibrationToggleHandle.DOAnchorPos(position, toggleAnimationDuration).SetEase(toggleEase);
                return;
            }
#endif
            vibrationToggleBackground.color = color;
            vibrationToggleHandle.anchoredPosition = position;
        }

        private void UpdateSoundToggleVisual(bool isOn, bool animate = true)
        {
            if (soundToggleBackground == null || soundToggleHandle == null) return;

            Color targetColor = isOn ? soundToggleOnColor : soundToggleOffColor;
            Vector2 targetPosition = isOn ? _toggleHandleOnPosition : _toggleHandleOffPosition;

            if (animate)
            {
#if MT_DOTWEEN
                soundToggleBackground.DOColor(targetColor, toggleAnimationDuration).SetEase(toggleEase);
                soundToggleHandle.DOAnchorPos(targetPosition, toggleAnimationDuration).SetEase(toggleEase);
#else
                // Fallback: instant update without tween
                soundToggleBackground.color = targetColor;
                soundToggleHandle.anchoredPosition = targetPosition;
#endif
            }
            else
            {
                soundToggleBackground.color = targetColor;
                soundToggleHandle.anchoredPosition = targetPosition;
            }
        }

        private void UpdateMusicToggleVisual(bool isOn, bool animate = true)
        {
            if (musicToggleBackground == null || musicToggleHandle == null) return;

            Color targetColor = isOn ? musicToggleOnColor : musicToggleOffColor;
            Vector2 targetPosition = isOn ? _toggleHandleOnPosition : _toggleHandleOffPosition;

            if (animate)
            {
#if MT_DOTWEEN
                musicToggleBackground.DOColor(targetColor, toggleAnimationDuration).SetEase(toggleEase);
                musicToggleHandle.DOAnchorPos(targetPosition, toggleAnimationDuration).SetEase(toggleEase);
#else
                // Fallback: instant update without tween
                musicToggleBackground.color = targetColor;
                musicToggleHandle.anchoredPosition = targetPosition;
#endif
            }
            else
            {
                musicToggleBackground.color = targetColor;
                musicToggleHandle.anchoredPosition = targetPosition;
            }
        }

        public void OpenSettings()
        {
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(true);
            }
            if (SoundManager != null)
                SoundManager.PlaySound("button");

            // Refresh toggle states in case they changed elsewhere
            RefreshToggleStates();
        }

        public void CloseSettings()
        {
            if (SoundManager != null)
                SoundManager.PlaySound("close");

            if (settingsPanel != null)
                settingsPanel.SetActive(false);
        }

        private void RefreshToggleStates()
        {
            if (soundToggle != null)
            {
                soundToggle.isOn = DataSaver.IsSoundOn();
                UpdateSoundToggleVisual(soundToggle.isOn, false);
            }

            if (musicToggle != null)
            {
                musicToggle.isOn = DataSaver.IsMusicOn();
                UpdateMusicToggleVisual(musicToggle.isOn, false);
            }
        }

        void OnDestroy()
        {
            HubStore.Changed -= RefreshStoreButtons;
            if (soundToggle != null)
            {
                soundToggle.onValueChanged.RemoveListener(OnSoundToggleChanged);
            }

            if (musicToggle != null)
            {
                musicToggle.onValueChanged.RemoveListener(OnMusicToggleChanged);
            }

            if (closeButton != null)
            {
                closeButton.onClick.RemoveListener(CloseSettings);
            }
        }
    }
}
