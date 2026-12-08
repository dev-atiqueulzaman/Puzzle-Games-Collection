using game.scripts;
using GoogleMobileAds.Api;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public struct ballselect
{
    public GameObject[] ball;
}
public class UiSettelment : MonoBehaviour
{
    public static UiSettelment instance;
    public AudioSource backgroundMusicSource;
    public GameObject ButtonParent;
    public GameObject[] ButtonScript;
    public List<GameObject> textcolor;
    public GameObject nextlevelBtn;
    public GameObject retryBtn;
    public GameObject backBtn;
    public Text LevelTitle;
    public Text LevelTitle_lvlCompletepanel;
    public GameObject levelcompletepanel;
    public GameObject beadunlockedpanel;
    [HideInInspector] public GameObject GameController;
    GameDirector controlegmScript;
    ChangeColorButton changeColorButton;
    float increasescale = 1.25f;
    public Image progressbar;
    public bool fourcanvas;
    public ballselect[] ballselectionprefebs;
    [SerializeField] GameObject hand;
    [SerializeField] GameObject hand1;
    [SerializeField] GameObject pipe;
    public GameObject unlockBtn;
    public Sprite[] allbeads;
    public Image bead, beadunlock;
    int n;

    public const int LevelCompleteCoinReward = 50;

    [Header("Level Complete Coin Reward")]
    public GameObject CoinsEarnedRow;
    public TMPro.TMP_Text CoinsEarnedText;
    public GameObject CoinsBalanceRow;
    public TMPro.TMP_Text CoinsBalanceText;
    public Button DoubleCoinsButton;

    private bool _coinsRewardAdClaimed;

    private void Awake()
    {
        instance = this;
        if (fourcanvas == false)
        {
            int tubmaterialindex = UnityEngine.Random.Range(0, gameplaytomenu.Instance.gametubmatrerial.Length);
            gameplaytomenu.Instance.assignedtubmaterial.SetTexture("_MainTex", gameplaytomenu.Instance.gametubmatrerial[tubmaterialindex]);
        }
        else { }
        textcolor = new List<GameObject>();

        string sceneName = SceneManager.GetActiveScene().name;
        string levelNumber = new string(sceneName.Where(char.IsDigit).ToArray());
        int level = int.Parse(levelNumber);

        if (AreAllItemsUnlocked())
        {
            unlockBtn.SetActive(false);
        }
        else
        {
            if (level % 2 == 0)
            {
                unlockBtn.SetActive(false);
                // Show button if even
            }
            else
            {
                unlockBtn.SetActive(true);
                unlockBtn.transform.localScale = Vector3.one;
                unlockBtn.transform.DOScale(1.2f, 0.6f)
                    .SetEase(Ease.InOutSine)
                    .SetLoops(-1, LoopType.Yoyo)
                    .SetLink(unlockBtn);
                n = UnityEngine.Random.Range(0, 16);
                while (PlayerPrefs.GetInt($"ItemUnlocked_{n}", 0) == 1)
                {
                    n = UnityEngine.Random.Range(0, 16); // Generate a new random number
                }
                PlayerPrefs.SetInt("beadno", n);
                bead.sprite = allbeads[n];
            }
        }

        textcolorchange();
    }

    void Start()
    {
        //AdsManager.Instance.ShowBanner();
        Debug.LogError("ShowBannerHere");
        SetupBackgroundMusic();

        string lvlname = SceneManager.GetActiveScene().name;
        string levelName = lvlname.Replace("BeadLevel_", "Level ");
        LevelTitle.text = levelName.ToString();

        //LevelTitle.text = SceneManager.GetActiveScene().name;
        string sceneName = SceneManager.GetActiveScene().name;
        string levelNumber = new string(sceneName.Where(char.IsDigit).ToArray()); // Extracts digits
        int level = int.Parse(levelNumber);
        LevelTitle_lvlCompletepanel.text = "Level " + levelNumber.ToString();
        GameController = GameObject.FindGameObjectWithTag("controlegame");
        GameController.TryGetComponent(out controlegmScript);
        textcolor = new List<GameObject>();

        for (int i = 0; i < controlegmScript.BallPrefab.Length; i++)
        {
            controlegmScript.BallPrefab[i] = ballselectionprefebs[PlayerPrefs.GetInt("ballslect")].ball[i];
        }
        textcolorchange();

        if (PlayerPrefs.GetInt("tutorial") == 0)
        {
            hand.SetActive(true);
            hand1.SetActive(false);
            pipe.GetComponent<PipeMechanics>().enabled = false;
        }
        else
        {
            hand.SetActive(false);
            hand1.SetActive(false);
        }
    }

    private void SetupBackgroundMusic()
    {
        // GameObject backgroundMusicObject = new GameObject("BackgroundMusic");
        // backgroundMusicObject.transform.SetParent(transform, false);

        // backgroundMusicSource = backgroundMusicObject.AddComponent<AudioSource>();
        // backgroundMusicSource.clip = Resources.Load<AudioClip>("MAINMENU");
        // backgroundMusicSource.loop = true;
        // backgroundMusicSource.playOnAwake = false;

        ApplyMusicSetting();
    }

    private void ApplyMusicSetting()
    {
        if (backgroundMusicSource == null || backgroundMusicSource.clip == null)
        {
            return;
        }

        if (DataSaver.IsMusicOn())
        {
            backgroundMusicSource.Play();
        }
        else
        {
            backgroundMusicSource.Stop();
        }
    }

    bool AreAllItemsUnlocked()
    {
        for (int index = 0; index < allbeads.Length; index++)
        {
            // Check if the item at the current index is unlocked
            if (PlayerPrefs.GetInt($"ItemUnlocked_{index}", 0) != 1)
            {
                return false; // If any item is not unlocked, return false
            }
        }
        return true; // All items are unlocked if we get here
    }

    public void TutorialStep2()
    {
        pipe.GetComponent<PipeMechanics>().enabled = true;
        hand.SetActive(false);
        hand1.SetActive(true);
    }

    public void TutorialStep3()
    {
        hand.SetActive(false);
        hand1.SetActive(false);
        PlayerPrefs.SetInt("tutorial", 1);
    }

    public void btn_retry()
    {
        SoundManager.instance.Play("Menuclick");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void textcolorchange()
    {
        int count = ButtonParent.transform.childCount;
        for (int i = 0; i < count; i++)
        {
            textcolor.Add(ButtonParent.transform.GetChild(i).GetChild(0).GetChild(1).gameObject);
        }
        foreach (var textcolors in textcolor)
        {
            textcolors.TryGetComponent(out Text text);
            //text.color = Color.white;
        }
    }

    public void BTN_ChangeColor(int nbr)
    {
        SoundManager.instance.Play("click");
        ButtonScript[nbr].TryGetComponent(out changeColorButton);
        controlegmScript.Changecolor(changeColorButton.ButtonColor);
        for (int i = 0; i < ButtonScript.Length; i++)
        {
            ButtonScript[i].transform.localScale = new Vector3(1, 1, 1);
        }
        ButtonScript[nbr].transform.localScale = new Vector3(increasescale, increasescale, increasescale);

        if (PlayerPrefs.GetInt("tutorial") == 0)
            TutorialStep2();
    }

    public void FirstActiveButton(string clrName)
    {
        int nbr = 0;
        for (int i = 0; i < ButtonScript.Length; i++)
        {
            ButtonScript[i].transform.localScale = new Vector3(1, 1, 1);
        }
        for (int i = 0; i < ButtonScript.Length; i++)
        {
            ButtonScript[i].TryGetComponent(out changeColorButton);
            if (changeColorButton.ButtonColor == clrName)
            {
                nbr = i;
                break;
            }
        }
        ButtonScript[nbr].transform.localScale = new Vector3(increasescale, increasescale, increasescale);
    }

    public void btn_nextlevel()
    {
        NextLevel();
    }

    public void NextLevel()
    {
        int currentlevel = PlayerPrefs.GetInt("BeadCurrentLevel");
        currentlevel += 1;
        PlayerPrefs.SetInt("BeadCurrentLevel", currentlevel);
        UnlockLevel(currentlevel);
        SceneManager.LoadScene("BeadLevel_" + (currentlevel/* + 1*/));
        SoundManager.instance.Play("Menuclick");
    }

    private void UnlockLevel(int level)
    {
        int highestlevel = PlayerPrefs.GetInt("level", 1);
        if (level <= highestlevel)
        {
            return;
        }

        PlayerPrefs.SetInt("level", level);
        PlayerPrefs.Save();
    }

    public IEnumerator WinPanel()
    {
        int currentlevel = PlayerPrefs.GetInt("BeadCurrentLevel");
        if (currentlevel < 411)
        {
            // Save progression as soon as the level is completed, so returning to
            // level selection also shows the next level as unlocked.
            UnlockLevel(currentlevel + 1);
        }
        //FireBaseAnalytics.instance.CustomEvent("Complete_Level_" + currentlevel);
        FirebaseManager.LogEvent("bead_complete_level_" + currentlevel);
        ButtonParent.SetActive(false);
        retryBtn.SetActive(false);
        backBtn.SetActive(false);
        GameObject celebration = Instantiate(gameplaytomenu.Instance.celebrate);
        ApplySoundSettingToCelebration(celebration);
        yield return new WaitForSeconds(2f);
        levelcompletepanel.SetActive(true);
        if (currentlevel < 411)
        {
            nextlevelBtn.SetActive(true);
        }
        else if (currentlevel >= 411)
        {
            nextlevelBtn.SetActive(false);
            SceneManager.LoadScene("BeadSortMenu");
        }

        GrantLevelCompleteCoinReward();

        SoundManager.instance.Play("win");
        AdsAdapter.showInterstitialWithDelayWithCloseEvent();
        Debug.Log("Show Interstitial");
    }

    private void GrantLevelCompleteCoinReward()
    {
        _coinsRewardAdClaimed = false;

        global::DataSaver.AddCoins(LevelCompleteCoinReward);
        global::DailyQuests.ReportWin("bead");
        CoinsEarnedText.text = "+" + LevelCompleteCoinReward;
        CoinsBalanceText.text = global::DataSaver.GetCoins().ToString();

        CoinsEarnedRow.SetActive(true);
        CoinsBalanceRow.SetActive(true);
        DoubleCoinsButton.gameObject.SetActive(true);
        DoubleCoinsButton.interactable = true;
    }

    public void OnClickDoubleCoins()
    {
        if (_coinsRewardAdClaimed)
            return;

        DoubleCoinsButton.interactable = false;

        AdsAdapter.showRewardedVideoWithDelay(() =>
        {
            _coinsRewardAdClaimed = true;

            global::DataSaver.AddCoins(LevelCompleteCoinReward);
            CoinsEarnedText.text = "+" + (LevelCompleteCoinReward * 2);
            CoinsBalanceText.text = global::DataSaver.GetCoins().ToString();

            DoubleCoinsButton.gameObject.SetActive(false);
        });
    }

    private void ApplySoundSettingToCelebration(GameObject celebration)
    {
        if (celebration == null)
        {
            return;
        }

        bool soundEnabled = DataSaver.IsSoundOn();
        AudioSource[] celebrationAudioSources = celebration.GetComponentsInChildren<AudioSource>(true);

        foreach (AudioSource audioSource in celebrationAudioSources)
        {
            audioSource.mute = !soundEnabled;
        }
    }

    public void ShowRewardAd()
    {
        AdsAdapter.showRewardedVideoWithDelay(() =>
        {
            PlayerPrefs.SetString("Ad", "Game");
            Invoke(nameof(Beadunlocked), 1);
            //AdsManager.Instance.RequestRewardedAd(n);
            Debug.LogError("ShowRewardedHere");
        });
    }

    public void beadUnlocked()
    {
        beadunlock.sprite = allbeads[n];
        beadunlockedpanel.SetActive(true);
    }

    public void SelectBead()
    {
        PlayerPrefs.SetInt("ballslect", n);
        PlayerPrefs.Save();
    }

    public void backtohome()
    {
        SceneManager.LoadScene("BeadSortMenu");
    }

    public void Beadunlocked()
    {
        PlayerPrefs.SetInt($"ItemUnlocked_{PlayerPrefs.GetInt("beadno")}", 1); // Save the unlocked state of this item
        PlayerPrefs.Save();
        Debug.Log("bead unlocked");
        beadUnlocked();
    }
}
