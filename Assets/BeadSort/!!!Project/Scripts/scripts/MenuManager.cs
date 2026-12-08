using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[System.Serializable]
public class StoreItem
{
    public Button selectButton;
    public Button selectedButton;
    public Button unlockButton;
}

public class MenuManager : MonoBehaviour
{
    public static MenuManager _instance;
    public GameObject SOn, SOff;
    public Button[] Level_buttons;
    private int LastLevel;
    private int currentlevel;    
    public GameObject levelselection_panel;
    public GameObject loading;
    public Sprite Curent_Level_Sprite;
    public GameObject Model;
    public StoreItem[] items;   
    public static bool InAppPAnelShow = false;
    public GameObject InAppPanel;

    [Header("Settings Panel")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Button closeSettingsButton;
    public TextMeshProUGUI versionText;

    [Header("Sound Toggle")]
    [SerializeField] private Toggle soundToggle;
    [SerializeField] private Image soundToggleBackground;
    [SerializeField] private RectTransform soundToggleHandle;
    [SerializeField] private Color soundToggleOnColor = new Color(0.2f, 0.8f, 0.2f);
    [SerializeField] private Color soundToggleOffColor = new Color(0.5f, 0.7f, 0.9f);

    [Header("Music Toggle")]
    [SerializeField] private AudioSource backgroundMusic;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private Image musicToggleBackground;
    [SerializeField] private RectTransform musicToggleHandle;
    [SerializeField] private Color musicToggleOnColor = new Color(0.2f, 0.8f, 0.2f);
    [SerializeField] private Color musicToggleOffColor = new Color(0.5f, 0.7f, 0.9f);

    [Header("Settings Animation")]
    [SerializeField] private float toggleAnimationDuration = 0.2f;

    private void Awake()
    {
        _instance = this;
        LastLevel = PlayerPrefs.GetInt("level");
        currentlevel = PlayerPrefs.GetInt("BeadCurrentLevel");

        //if (!PlayerPrefs.HasKey("FirstTime"))
        //{
        //    PlayerPrefs.SetInt("FirstTime", 0);
        //    InAppPanel.SetActive(true);
        //}
    }

    // Start is called before the first frame update
    void Start()
    {
        Debug.LogError("ShowBannerHere");
       // FireBaseAnalytics.instance.CustomEvent("Menu");
       // AdsManager.Instance.ShowBanner();
        if (!PlayerPrefs.HasKey("level"))
        {
            PlayerPrefs.SetInt("level", 1);
        }

        for (int i = 0; i < Level_buttons.Length; i++)
        {
            Button button = Level_buttons[i];
            TextMeshProUGUI buttonText = button.GetComponentInChildren<TextMeshProUGUI>();
            string numberedText = (i + 1).ToString();
            buttonText.text = numberedText;

            int currentLevel = i + 1; // Assuming currentLevel starts from 1           
            button.onClick.AddListener(() => LevelSelectionPanelFun(currentLevel));
            Level_buttons[i].gameObject.TryGetComponent(out Button mybutton);
            mybutton.interactable = false;                               //was false, changed by Ehsan for unlocking levels.
            buttonText.gameObject.SetActive(false);
            if (i < PlayerPrefs.GetInt("level"))
            {
                button.interactable = true;
                Updatevisibility(button, buttonText);
            }
        }

        InitializeSettings();
        Soundonof();
        // Only the current level pulses; the saved level can be past the last button
        if (Level_buttons.Length > 0)
        {
            int current = Mathf.Clamp(PlayerPrefs.GetInt("level"), 1, Level_buttons.Length) - 1;
            Level_buttons[current].image.sprite = Curent_Level_Sprite;
            Level_buttons[current].transform.DOScale(1.1f, 0.5f).SetLoops(-1, LoopType.Yoyo).SetLink(Level_buttons[current].gameObject);
        }

        if (!PlayerPrefs.HasKey("ballslect"))
        {
            PlayerPrefs.SetInt("ItemUnlocked_0", 1);
            PlayerPrefs.SetInt("ballslect", 0);
        }

        UpdateUI();

        versionText.text = "Ver " + Application.version;
    }

    public void PlayBtn()
    {
        //  if (!PlayerPrefs.HasKey("PlayAd"))
        // {
        //     PlayerPrefs.SetInt("PlayAd", 0);
        //AdsManager.Instance.ShowInterstitialAd();           
        // }
        Debug.LogError("ShowInterestitial here");
    }

    #region Store

    public void SelectItem(int index)
    {
        PlayerPrefs.SetInt("ballslect", index);
        PlayerPrefs.Save();
        UpdateUI(); // Update UI to reflect the new selection
        FirebaseManager.LogEvent("bead_selecteditem_" + index);
    }

    public void UnlockItem(int index)
    {
        PlayerPrefs.SetInt($"ItemUnlocked_{index}", 1); // Save the unlocked state of this item
        PlayerPrefs.Save(); // Force save PlayerPrefs

        // Force UI update after unlocking
        UpdateUI();
    }

    public void UpdateUI()
    {        
        for (int i = 0; i < items.Length; i++)
        {
            // Check if the item is unlocked
            bool isUnlocked = PlayerPrefs.GetInt($"ItemUnlocked_{i}", i == 0 ? 1 : 0) == 1;

            print("Item unlocked_" + i + " " + PlayerPrefs.GetInt($"ItemUnlocked_{i}"));
            // Set the button visibility based on item state
            if (i == PlayerPrefs.GetInt("ballslect"))
            {
                items[i].selectButton.gameObject.SetActive(false);
                items[i].selectedButton.gameObject.SetActive(true);
                items[i].unlockButton.gameObject.SetActive(false);
            }
            else if (isUnlocked)
            {
                items[i].selectButton.gameObject.SetActive(true);
                items[i].selectedButton.gameObject.SetActive(false);
                items[i].unlockButton.gameObject.SetActive(false);
            }
            else
            {
                // If the item is locked
                items[i].selectButton.gameObject.SetActive(false);
                items[i].selectedButton.gameObject.SetActive(false);
                items[i].unlockButton.gameObject.SetActive(true);
            }
        }
    }

    public void WatchAd(int itemIndex)
    {
        AdsAdapter.showRewardedVideoWithDelay(() =>
        {
            PlayerPrefs.SetString("Ad", "Menu");
            UnlockItem(itemIndex);
            //AdsManager.Instance.RequestRewardedAd(itemIndex);
            //Debug.LogError("ShowRewardedHere");
            FirebaseManager.LogEvent("bead_unlockitem_" + itemIndex);
        });
    }

    #endregion

    public void Soundonof()
    {
		ApplySoundSetting(DataSaver.IsSoundOn());
    }

    private void InitializeSettings()
    {
        if (soundToggle != null)
        {
            soundToggle.SetIsOnWithoutNotify(DataSaver.IsSoundOn());
            UpdateToggleVisual(soundToggleBackground, soundToggleHandle, soundToggle.isOn, false,
                soundToggleOnColor, soundToggleOffColor);
            soundToggle.onValueChanged.AddListener(OnSoundToggleChanged);
        }

        if (musicToggle != null)
        {
            musicToggle.SetIsOnWithoutNotify(DataSaver.IsMusicOn());
            UpdateToggleVisual(musicToggleBackground, musicToggleHandle, musicToggle.isOn, false,
                musicToggleOnColor, musicToggleOffColor);
            musicToggle.onValueChanged.AddListener(OnMusicToggleChanged);
        }

        ApplyMusicSetting(DataSaver.IsMusicOn());

        if (closeSettingsButton != null)
        {
            closeSettingsButton.onClick.AddListener(CloseSettings);
        }
    }

    public void OpenSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }

        RefreshSettings();
        PlayMenuClick();
    }

    public void CloseSettings()
    {
        PlayMenuClick();

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }

    private void RefreshSettings()
    {
        if (soundToggle != null)
        {
            soundToggle.SetIsOnWithoutNotify(DataSaver.IsSoundOn());
            UpdateToggleVisual(soundToggleBackground, soundToggleHandle, soundToggle.isOn, false,
                soundToggleOnColor, soundToggleOffColor);
        }

        if (musicToggle != null)
        {
            musicToggle.SetIsOnWithoutNotify(DataSaver.IsMusicOn());
            UpdateToggleVisual(musicToggleBackground, musicToggleHandle, musicToggle.isOn, false,
                musicToggleOnColor, musicToggleOffColor);
        }
    }

    private void OnSoundToggleChanged(bool isOn)
    {
        DataSaver.SetSound(isOn);
        ApplySoundSetting(isOn);
        UpdateToggleVisual(soundToggleBackground, soundToggleHandle, isOn, true,
            soundToggleOnColor, soundToggleOffColor);

        if (isOn)
        {
            PlayMenuClick();
        }
    }

    private void OnMusicToggleChanged(bool isOn)
    {
        DataSaver.SetMusic(isOn);
        ApplyMusicSetting(isOn);
        UpdateToggleVisual(musicToggleBackground, musicToggleHandle, isOn, true,
            musicToggleOnColor, musicToggleOffColor);
        PlayMenuClick();
    }

    private void ApplyMusicSetting(bool isOn)
    {
        if (backgroundMusic == null)
        {
            return;
        }

        backgroundMusic.mute = !isOn;

        if (isOn && !backgroundMusic.isPlaying)
        {
            backgroundMusic.Play();
        }
    }

    private void UpdateToggleVisual(Image background, RectTransform handle, bool isOn, bool animate,
        Color onColor, Color offColor)
    {
        if (background == null || handle == null)
        {
            return;
        }

        RectTransform toggleRect = handle.parent as RectTransform;
        if (toggleRect == null)
        {
            return;
        }

        float padding = (toggleRect.rect.width - handle.rect.width) * 0.5f;
        Vector2 targetPosition = new Vector2(isOn ? padding : -padding, 0f);
        Color targetColor = isOn ? onColor : offColor;

        background.DOKill();
        handle.DOKill();

        if (animate)
        {
            background.DOColor(targetColor, toggleAnimationDuration).SetEase(Ease.OutQuad);
            handle.DOAnchorPos(targetPosition, toggleAnimationDuration).SetEase(Ease.OutQuad);
        }
        else
        {
            background.color = targetColor;
            handle.anchoredPosition = targetPosition;
        }
    }

    private void PlayMenuClick()
    {
        if (SoundManager.instance != null && DataSaver.IsSoundOn())
        {
            SoundManager.instance.Play("Menuclick");
        }
    }

    public void SoundON()
    {
		DataSaver.SetSound(true);
		ApplySoundSetting(true);
    }

    public void SoundOff()
    {
		DataSaver.SetSound(false);
		ApplySoundSetting(false);
    }

    private void ApplySoundSetting(bool isOn)
	{
		if (SOn != null)
		{
			SOn.SetActive(isOn);
		}

		if (SOff != null)
		{
			SOff.SetActive(!isOn);
		}


        if (SoundManager.instance != null)
        {
            SoundManager.instance.SetSoundEnabled(isOn);
        }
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

        if (closeSettingsButton != null)
        {
            closeSettingsButton.onClick.RemoveListener(CloseSettings);
        }
    }

    private void Updatevisibility(Button button, TextMeshProUGUI buttonText)
    {
        buttonText.gameObject.SetActive(button.interactable);
    }

    public void GameQuit()
    {
        Application.Quit();
    }

    public void MoreGames(string Url)
    {
        Application.OpenURL(Url);
    }

    public void PrivacyPolicstring(string Url)
    {
        Application.OpenURL(Url);
    }

    //public void RemoveAds()
    //{
    //    InAppManager.Instance.AdsRemovenonconsumable();
    //}

    //public void UnlockAllBeads()
    //{
    //    InAppManager.Instance.UnlockFullBeadsnonconsumable();
    //}

    public void RateUs()
    {
        Application.OpenURL("http://play.google.com/store/apps/details?id=" + Application.identifier);
    }

    private string body = "http://play.google.com/store/apps/details?id=com.CybronGames.beadsortbeadsmatchingsolvingpuzzle";
    private string subject = "Try this Game";

    public void ShareUs()
    {
    //    StartCoroutine(ShareAndroidText());
    }

    //IEnumerator ShareAndroidText()
    //{
    //    yield return new WaitForEndOfFrame();
    //    AndroidJavaClass intentClass = new AndroidJavaClass("android.content.Intent");
    //    AndroidJavaObject intentObject = new AndroidJavaObject("android.content.Intent");
    //    intentObject.Call<AndroidJavaObject>("setAction", intentClass.GetStatic<string>("ACTION_SEND"));
    //    intentObject.Call<AndroidJavaObject>("setType", "text/plain");
    //    intentObject.Call<AndroidJavaObject>("putExtra", intentClass.GetStatic<string>("EXTRA_SUBJECT"), subject);
    //    intentObject.Call<AndroidJavaObject>("putExtra", intentClass.GetStatic<string>("EXTRA_TITLE"), "Bead Ball Sort Puzzle");
    //    intentObject.Call<AndroidJavaObject>("putExtra", intentClass.GetStatic<string>("EXTRA_TEXT"), body);
    //    AndroidJavaClass unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
    //    AndroidJavaObject currentActivity = unity.GetStatic<AndroidJavaObject>("currentActivity");
    //    AndroidJavaObject jChooser = intentClass.CallStatic<AndroidJavaObject>("createChooser", intentObject, "Share Via");
    //    currentActivity.Call("startActivity", jChooser);
    //}

    public void LevelSelectionPanelFun(int Currentlevel)
    {
        PlayerPrefs.SetInt("BeadCurrentLevel", Currentlevel);
        //FireBaseAnalytics.instance.CustomEvent("Start_Level_" + currentlevel);
        FirebaseManager.LogEvent("bead_Start_Level_" + currentlevel);
        SoundManager.instance.Play("Menuclick");
        //if (PlayerPrefs.GetInt("PlayAd") == 1)
        //{           
        //    AdsManager.Instance.ShowInterstitialAd();
        Debug.LogError("ShowInterestitialHere");
        //}        
        loading.SetActive(true);
        Invoke(nameof(LoadScene), 1);
    }

    private void LoadScene()
    {
        //  PlayerPrefs.SetInt("PlayAd", 1);
        // AdsManager.Instance.HideBanner();
        Debug.LogError("HideBannerHere");
        SceneManager.LoadScene("BeadLevel_" + (PlayerPrefs.GetInt("BeadCurrentLevel")/* + 1*/));
        DOTween.KillAll();
    }

    public void GameSelection()
    {
        if (BeadSortGameManager.instant != null)
        {
            Destroy(BeadSortGameManager.instant.gameObject);
        }

        if (SoundManager.instance != null)
        {
            Destroy(SoundManager.instance.gameObject);
        }

        SceneManager.LoadScene("GameSelectionScene");
    }

    	    public void OnPrivacyBtn()
    {
        PlayMenuClick();
        Application.OpenURL("https://sites.google.com/view/cybrongamesstudio/home");
    }
}
