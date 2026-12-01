using dotmob;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if MT_DOTWEEN
using DG.Tweening;
#endif

public class PausePanel : ShowHidable
{
    [Header("Purchase Buttons")]
   // [SerializeField] private Button _removeAdsBtn;
   // [SerializeField] private Button _menuBtn;
   // [SerializeField] private Button _restorePurchaseBtn;

    [Header("Sound Toggle")]
    [SerializeField] private Toggle _soundToggle;
    [SerializeField] private Image _soundToggleBackground;
    [SerializeField] private RectTransform _soundToggleHandle;
    [SerializeField] private Color _soundToggleOnColor = new Color(0.2f, 0.8f, 0.2f);
    [SerializeField] private Color _soundToggleOffColor = new Color(0.5f, 0.7f, 0.9f);

    [Header("Music Toggle")]
    [SerializeField] private Toggle _musicToggle;
    [SerializeField] private Image _musicToggleBackground;
    [SerializeField] private RectTransform _musicToggleHandle;
    [SerializeField] private Color _musicToggleOnColor = new Color(0.2f, 0.8f, 0.2f);
    [SerializeField] private Color _musicToggleOffColor = new Color(0.5f, 0.7f, 0.9f);

    [Header("Animation Settings")]
    [SerializeField] private float _toggleAnimationDuration = 0.2f;
#if MT_DOTWEEN
    [SerializeField] private Ease _toggleEase = Ease.OutQuad;
#endif

    private Vector2 _soundHandleOnPosition;
    private Vector2 _soundHandleOffPosition;
    private Vector2 _musicHandleOnPosition;
    private Vector2 _musicHandleOffPosition;

    public TextMeshProUGUI versionText;

    private void Awake()
    {
        InitializeToggles();

// #if IN_APP
//         if (_removeAdsBtn != null)
//             _removeAdsBtn.gameObject.SetActive(ResourceManager.EnableAds);
// #else
//         if (_removeAdsBtn != null)
//             _removeAdsBtn.gameObject.SetActive(false);
// #endif

//         if (_restorePurchaseBtn != null)
//         {
//             _restorePurchaseBtn.gameObject.SetActive(
//                 Application.platform == RuntimePlatform.IPhonePlayer
// #if IN_APP
//                 && ResourceManager.AbleToRestore
// #endif
//             );
//        }
    }

    private void Start()
    {
        versionText.text = "Ver " + Application.version;
    }

    private void OnEnable()
    {
        RefreshToggleStates();
#if IN_APP
        ResourceManager.ProductRestored += ResourceManagerOnProductRestored;
        ResourceManager.ProductPurchased += ResourceManagerOnProductPurchased;
#endif
    }

    private void OnDisable()
    {
#if IN_APP
        ResourceManager.ProductRestored -= ResourceManagerOnProductRestored;
        ResourceManager.ProductPurchased -= ResourceManagerOnProductPurchased;
#endif
    }

#if IN_APP
    private void ResourceManagerOnProductPurchased(string productId)
    {
        if (_removeAdsBtn != null)
            _removeAdsBtn.gameObject.SetActive(ResourceManager.EnableAds);
    }

    private void ResourceManagerOnProductRestored(bool restored)
    {
        if (_restorePurchaseBtn != null)
            _restorePurchaseBtn.gameObject.SetActive(ResourceManager.AbleToRestore);
    }
#endif

    private void InitializeToggles()
    {
        CalculateTogglePositions(_soundToggleHandle, out _soundHandleOnPosition, out _soundHandleOffPosition);
        CalculateTogglePositions(_musicToggleHandle, out _musicHandleOnPosition, out _musicHandleOffPosition);

        if (_soundToggle != null)
            _soundToggle.onValueChanged.AddListener(OnSoundToggleChanged);
        if (_musicToggle != null)
            _musicToggle.onValueChanged.AddListener(OnMusicToggleChanged);

        RefreshToggleStates();
    }

    private static void CalculateTogglePositions(
        RectTransform handle,
        out Vector2 onPosition,
        out Vector2 offPosition)
    {
        onPosition = Vector2.zero;
        offPosition = Vector2.zero;

        if (handle == null || !(handle.parent is RectTransform toggleRect))
            return;

        float padding = (toggleRect.rect.width - handle.rect.width) * 0.5f;
        onPosition = new Vector2(padding, 0);
        offPosition = new Vector2(-padding, 0);
    }

    private void RefreshToggleStates()
    {
        bool soundEnabled = AudioManager.IsSoundEnable;
        bool musicEnabled = AudioManager.IsMusicEnable;

        if (_soundToggle != null)
            _soundToggle.SetIsOnWithoutNotify(soundEnabled);
        if (_musicToggle != null)
            _musicToggle.SetIsOnWithoutNotify(musicEnabled);

        UpdateToggleVisual(_soundToggleBackground, _soundToggleHandle, soundEnabled,
            _soundToggleOnColor, _soundToggleOffColor,
            _soundHandleOnPosition, _soundHandleOffPosition, false);
        UpdateToggleVisual(_musicToggleBackground, _musicToggleHandle, musicEnabled,
            _musicToggleOnColor, _musicToggleOffColor,
            _musicHandleOnPosition, _musicHandleOffPosition, false);
    }

    private void OnSoundToggleChanged(bool isEnabled)
    {
        AudioManager.IsSoundEnable = isEnabled;
        UpdateToggleVisual(_soundToggleBackground, _soundToggleHandle, isEnabled,
            _soundToggleOnColor, _soundToggleOffColor,
            _soundHandleOnPosition, _soundHandleOffPosition, true);
    }

    private void OnMusicToggleChanged(bool isEnabled)
    {
        AudioManager.IsMusicEnable = isEnabled;
        UpdateToggleVisual(_musicToggleBackground, _musicToggleHandle, isEnabled,
            _musicToggleOnColor, _musicToggleOffColor,
            _musicHandleOnPosition, _musicHandleOffPosition, true);
    }

    private void UpdateToggleVisual(
        Image background,
        RectTransform handle,
        bool isEnabled,
        Color onColor,
        Color offColor,
        Vector2 onPosition,
        Vector2 offPosition,
        bool animate)
    {
        if (background == null || handle == null)
            return;

        Color targetColor = isEnabled ? onColor : offColor;
        Vector2 targetPosition = isEnabled ? onPosition : offPosition;

#if MT_DOTWEEN
        if (animate)
        {
            background.DOColor(targetColor, _toggleAnimationDuration).SetEase(_toggleEase);
            handle.DOAnchorPos(targetPosition, _toggleAnimationDuration).SetEase(_toggleEase);
            return;
        }
#endif
        background.color = targetColor;
        handle.anchoredPosition = targetPosition;
    }

    private void OnDestroy()
    {
        if (_soundToggle != null)
            _soundToggle.onValueChanged.RemoveListener(OnSoundToggleChanged);
        if (_musicToggle != null)
            _musicToggle.onValueChanged.RemoveListener(OnMusicToggleChanged);
    }

    public void OnClickCloseButton()
    {
        SharedUIManager.PausePanel.Hide();
    }

    public void settingCloseButton()
    {
        SharedUIManager.SettingMenuPanel.Hide();
    }

    public void OnClickMenuButton()
    {
        Debug.Log("Go to menu");
        dotmob.GameManager.LoadScene("WaterSortMenu");
        SharedUIManager.PausePanel.Hide();
    }

    public void OnClickRemoveAds()
    {
        Debug.Log("Remove Ads");
#if IN_APP
        ResourceManager.PurchaseNoAds(success => { });
#endif
    }

    public void OnClickRestore()
    {
#if IN_APP
        ResourceManager.RestorePurchase();
#endif
    }

    public void OnPrivacyPolicyBtn()
        {
         //   SoundManager.Instance.PlaySound("button");
#if UNITY_ANDROID
            Application.OpenURL("https://sites.google.com/view/cybrongamesstudio/home");
#elif UNITY_IOS
            Application.OpenURL("https://sites.google.com/view/cybrongamesstudio/home");
#endif
        }

}
