using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if MT_DOTWEEN
using DG.Tweening;
#endif

public class GameManager : MonoBehaviour
{
	public GameObject WinPanel;

	public GameObject LosePanel;

	public GameObject SettingsPanel;

	public const int LevelCompleteCoinReward = 50;

	[Header("Level Complete Reward")]
	public GameObject RewardsPanel;
	public TextMeshProUGUI RewardsAmountText;
	public Button DoubleRewardButton;
	public TextMeshProUGUI CoinsBalanceText;

	private bool rewardAdClaimed;

	// Set when a won level is replayed, so the same level cannot be farmed for coins
	private static bool skipNextReward;
	private int wonLevel = -1;

	[Header("Sound Toggle")]
	[SerializeField] private Toggle soundToggle;
	[SerializeField] private Image soundToggleBackground;
	[SerializeField] private RectTransform soundToggleHandle;
	[SerializeField] private Color soundToggleOnColor = new Color(0.2f, 0.8f, 0.2f);
	[SerializeField] private Color soundToggleOffColor = new Color(0.5f, 0.7f, 0.9f);

	[Header("Music Toggle")]
	[SerializeField] private Toggle musicToggle;
	[SerializeField] private Image musicToggleBackground;
	[SerializeField] private RectTransform musicToggleHandle;
	[SerializeField] private Color musicToggleOnColor = new Color(0.2f, 0.8f, 0.2f);
	[SerializeField] private Color musicToggleOffColor = new Color(0.5f, 0.7f, 0.9f);

	[Header("Toggle Animation Settings")]
	[SerializeField] private float toggleAnimationDuration = 0.2f;
    public TextMeshProUGUI versionText;

#if MT_DOTWEEN
	[SerializeField] private Ease toggleEase = Ease.OutQuad;
#endif

    public TextMeshProUGUI TimerText;

	public float targetTime;

	public GameObject WinVfx;

	public AudioClip WinSound;

	public AudioClip loseSound;

	public AudioClip KeyCollectedSound;

	public AudioClip selectingBoltSound;

	public AudioClip PlacingBoltSound;

	public AudioClip buttonSound;

	public Image BackGroundImage;

	public Sprite[] BackGrounds;

	public List<GameObject> Levels = new List<GameObject>();

	private Camera _camera;

	public AudioSource SoundAudioSource;

	public AudioSource MusicAudioSource;

	public TMPro.TextMeshProUGUI levelText;

	private Bolt SelectedBolt;

	private Bar[] bars;

	private bool isGameFinished;
	private Vector2 soundHandleOnPosition;
	private Vector2 soundHandleOffPosition;
	private Vector2 musicHandleOnPosition;
	private Vector2 musicHandleOffPosition;

	public static GameManager instance;

	private void Awake()
	{
		instance = this;
		LoadCurrentLevel();
	}

	private void Start()
	{
		_camera = Camera.main;
		SoundAudioSource = GetComponent<AudioSource>();
		bars = UnityEngine.Object.FindObjectsOfType<Bar>().ToArray();
		CalculateTogglePositions(soundToggleHandle, out soundHandleOnPosition, out soundHandleOffPosition);
		CalculateTogglePositions(musicToggleHandle, out musicHandleOnPosition, out musicHandleOffPosition);
		RefreshSettingsState();

		if (soundToggle != null)
			soundToggle.onValueChanged.AddListener(OnSoundToggleChanged);

		if (musicToggle != null)
			musicToggle.onValueChanged.AddListener(OnMusicToggleChanged);

        versionText.text = "Ver " + Application.version;

		WinFx.ShowTipOnce("screw_tutorial_shown", "Tap a screw, then tap an empty hole to move it.\nFree all the pieces before time runs out.");
    }

	private void OnDestroy()
	{
		if (soundToggle != null)
			soundToggle.onValueChanged.RemoveListener(OnSoundToggleChanged);

		if (musicToggle != null)
			musicToggle.onValueChanged.RemoveListener(OnMusicToggleChanged);
	}

	private void Update()
	{
		// Hold the timer and board input while the how-to-play card is open
		if (WinFx.TipOpen)
			return;

		if (SettingsPanel.activeSelf)
		{
			Time.timeScale = 0f;
		}
		else
		{
			Time.timeScale = 1f;
		}
		if (!isGameFinished)
		{
			CheckIfLevelCompleted();
			Timer();
		}
		if (!Input.GetMouseButtonDown(0))
		{
			return;
		}
		RaycastHit2D[] rayIntersectionAll = Physics2D.GetRayIntersectionAll(_camera.ScreenPointToRay(Input.mousePosition));
		if (rayIntersectionAll.Length == 0)
		{
			return;
		}
		BoardHole boardHole = null;
		Bolt bolt = null;
		for (int i = 0; i < rayIntersectionAll.Length; i++)
		{
			if (rayIntersectionAll[i].transform.gameObject.layer == 6)
			{
				bolt = rayIntersectionAll[i].transform.GetComponent<Bolt>();
			}
			else if (rayIntersectionAll[i].transform.gameObject.layer == 8)
			{
				boardHole = rayIntersectionAll[i].transform.GetComponent<BoardHole>();
			}
		}
		if (bolt != null && !bolt.Locked)
		{
			if (SelectedBolt == null)
			{
				PlayClip(selectingBoltSound);
				bolt.Select();
				SelectedBolt = bolt;
			}
			else if (SelectedBolt != null)
			{
				if (SelectedBolt == bolt && bolt.transform.eulerAngles == Vector3.zero)
				{
                    bolt.Select();
                    return;
				}
				else if(SelectedBolt == bolt)
				{
                    SelectedBolt.Deselect();
                    return;
                }
                 
                SelectedBolt.Deselect();
				bolt.Select();
				SelectedBolt = bolt;
			}
		}
		else
		{
			if (!(boardHole != null))
			{
				return;
			}
			if (!boardHole.checkIfCollidingWithBars() && !boardHole.Locked && !boardHole.Reward)
			{
				if (SelectedBolt != null)
				{
					PlayClip(PlacingBoltSound);
					SelectedBolt.transform.position = boardHole.transform.position;
					SelectedBolt.Deselect();
					SelectedBolt = null;
				}
			}
			else if (boardHole.Reward)
			{
				boardHole.RewardHole();
			}
		}
	}

	private bool CheckIfLevelCompleted()
	{
		for (int i = 0; i < bars.Length; i++)
		{
			if (bars[i].screwed)
			{
				return false;
			}
		}
		StartCoroutine(ShowWinPanel());
		isGameFinished = true;
		return true;
	}

	public void Timer()
	{
		targetTime -= Time.deltaTime;
		if (targetTime <= 0f)
		{
			StartCoroutine(ShowLosePanel());
			return;
		}
		TimeSpan timeSpan = TimeSpan.FromSeconds(targetTime);
		if (TimerText != null)
		{
			TimerText.text = timeSpan.Minutes.ToString("00") + ":" + timeSpan.Seconds.ToString("00");
			TimerText.color = targetTime <= 10f ? Color.red : Color.white;
		}
	}

	private void LoadCurrentLevel()
	{
		//BackGroundImage.sprite = BackGrounds[PlayerPrefs.GetInt("CurrentBG", 0)];
		int num = PlayerPrefs.GetInt("ScrewCurrentLevel", 0);
		if (num >= Levels.Count)
		{
			PlayerPrefs.SetInt("ScrewCurrentLevel", 0);
			num = 0;
		}
		levelText.text = "Level " + (num + 1).ToString();
		MonoBehaviour.print(num);
		UnityEngine.Object.Instantiate(Levels[num]);
        FirebaseManager.LogEvent("screw_levelstart_" + num);
    }

	public void PlayClip(AudioClip clip)
	{
		if (DataSaver.IsSoundOn())
		{
			SoundAudioSource.PlayOneShot(clip);
		}
	}

	public void PlayButtonSound()
	{
		PlayClip(buttonSound);
	}

	private IEnumerator ShowLosePanel()
	{
		PlayClip(loseSound);
		isGameFinished = true;
		yield return new WaitForSeconds(0.8f);
		LosePanel.SetActive(value: true);
	}

	private IEnumerator ShowWinPanel()
	{
		// Save progress and pay right away, so leaving during the celebration keeps both
		wonLevel = PlayerPrefs.GetInt("ScrewCurrentLevel", 0);
		PlayerPrefs.SetInt("ScrewCurrentLevel", wonLevel + 1);
		DailyQuests.ReportWin("screw");
		bool payReward = !skipNextReward;
		skipNextReward = false;
		if (payReward)
			DataSaver.AddCoins(LevelCompleteCoinReward);
		PlayerPrefs.Save();

		UnityEngine.Object.Instantiate(WinVfx);
		PlayClip(WinSound);
		yield return new WaitForSeconds(1.5f);
		WinPanel.SetActive(value: true);

		ShowLevelCompleteReward(payReward);

        FirebaseManager.LogEvent("screw_levelComplete_" + wonLevel);
        StartCoroutine(ShowInterestitial());
    }

	private void ShowLevelCompleteReward(bool paid)
	{
		rewardAdClaimed = false;

		RewardsAmountText.text = "+" + LevelCompleteCoinReward;
		CoinsBalanceText.text = DataSaver.GetCoins().ToString();

		RewardsPanel.SetActive(paid);
		DoubleRewardButton.gameObject.SetActive(paid);
		DoubleRewardButton.interactable = true;
	}

	public void OnClickDoubleReward()
	{
		if (rewardAdClaimed)
			return;

		PlayButtonSound();
		DoubleRewardButton.interactable = false;

		AdsAdapter.showRewardedVideoWithDelay(() =>
		{
			rewardAdClaimed = true;

			DataSaver.AddCoins(LevelCompleteCoinReward);
			RewardsAmountText.text = "+" + (LevelCompleteCoinReward * 2);
			CoinsBalanceText.text = DataSaver.GetCoins().ToString();

			DoubleRewardButton.gameObject.SetActive(false);

			FirebaseManager.LogEvent("screw_2x_reward_" + wonLevel);
		});
	}

	IEnumerator ShowInterestitial()
	{
		yield return new WaitForSeconds(1f);
        Debug.Log("Show Interstitial");
        AdsAdapter.showInterstitialWithDelayWithCloseEvent();
    }

	public void NextLevelBtn()
	{
		//PlayerPrefs.SetInt("CurrentBG", UnityEngine.Random.Range(0, BackGrounds.Length));
		// Progress was already saved when the level was won
		SceneManager.LoadScene(SceneManager.GetActiveScene().name);
	}

	public void ReplayLevelBtn()
	{
		if (wonLevel >= 0)
		{
			PlayerPrefs.SetInt("ScrewCurrentLevel", wonLevel);
			skipNextReward = true;
		}
		SceneManager.LoadScene(SceneManager.GetActiveScene().name);
	}

	public void ReviveBtn()
	{
		if (BoosterWallet.TryUse(BoosterWallet.Type.ExtraSlot)) { ReviveCompleteMethod(true, ""); return; }
		//Advertisements.Instance.ShowRewardedVideo(ReviveCompleteMethod);
		AdsAdapter.showRewardedVideoWithDelay(() =>
		{
			ReviveCompleteMethod(true, "");
		});
    }

	private void ReviveCompleteMethod(bool completed, string advertiser)
	{
		Debug.Log("Closed rewarded from: " + advertiser + " -> Completed " + completed);
		if (completed)
		{
			isGameFinished = false;
			targetTime = 60f;
			LosePanel.SetActive(value: false);
		}
	}

	public void ShowSettingsPanel()
	{
		RefreshSettingsState();
		SettingsPanel.SetActive(value: true);
	}

	public void HideSettingsPanel()
	{
		SettingsPanel.SetActive(value: false);
	}

	private void OnSoundToggleChanged(bool isOn)
	{
		DataSaver.SetSound(isOn);
		ApplySoundSetting(isOn);
		UpdateSoundToggleVisual(isOn, true);
	}

	private void OnMusicToggleChanged(bool isOn)
	{
		DataSaver.SetMusic(isOn);
		ApplyMusicSetting(isOn);
		UpdateMusicToggleVisual(isOn, true);
	}

	// Kept temporarily so existing scene button events do not break while the UI is
	// being migrated to the Toggle references above.
	public void SoundButton()
	{
				PlayButtonSound();
		OnSoundToggleChanged(!DataSaver.IsSoundOn());
	}

	public void MusicButton()
	{	
			PlayButtonSound();
		OnMusicToggleChanged(!DataSaver.IsMusicOn());
	}

	private void RefreshSettingsState()
	{
		bool isSoundOn = DataSaver.IsSoundOn();
		bool isMusicOn = DataSaver.IsMusicOn();

		if (soundToggle != null)
			soundToggle.SetIsOnWithoutNotify(isSoundOn);

		if (musicToggle != null)
			musicToggle.SetIsOnWithoutNotify(isMusicOn);

		ApplySoundSetting(isSoundOn);
		ApplyMusicSetting(isMusicOn);
		UpdateSoundToggleVisual(isSoundOn, false);
		UpdateMusicToggleVisual(isMusicOn, false);
	}

	private void ApplySoundSetting(bool isOn)
	{
		if (SoundAudioSource != null)
		{
			SoundAudioSource.volume = isOn ? DataSaver.GetSoundVolume(1f) : 0f;
		}
	}

	private void ApplyMusicSetting(bool isOn)
	{
		if (MusicAudioSource != null)
		{
			MusicAudioSource.volume = isOn ? DataSaver.GetMusicVolume(0.7f) : 0f;
		}
	}

	private void CalculateTogglePositions(RectTransform handle, out Vector2 onPosition, out Vector2 offPosition)
	{
		onPosition = Vector2.zero;
		offPosition = Vector2.zero;

		if (handle == null || !(handle.parent is RectTransform toggleRect))
			return;

		float padding = (toggleRect.rect.width - handle.rect.width) * 0.5f;
		onPosition = new Vector2(padding, handle.anchoredPosition.y);
		offPosition = new Vector2(-padding, handle.anchoredPosition.y);
	}

	private void UpdateSoundToggleVisual(bool isOn, bool animate)
	{
		UpdateToggleVisual(soundToggleBackground, soundToggleHandle,
			isOn ? soundToggleOnColor : soundToggleOffColor,
			isOn ? soundHandleOnPosition : soundHandleOffPosition, animate);
	}

	private void UpdateMusicToggleVisual(bool isOn, bool animate)
	{
		UpdateToggleVisual(musicToggleBackground, musicToggleHandle,
			isOn ? musicToggleOnColor : musicToggleOffColor,
			isOn ? musicHandleOnPosition : musicHandleOffPosition, animate);
	}

	private void UpdateToggleVisual(Image background, RectTransform handle, Color color, Vector2 position, bool animate)
	{
		if (background == null || handle == null)
			return;

#if MT_DOTWEEN
		if (animate)
		{
			background.DOColor(color, toggleAnimationDuration).SetEase(toggleEase);
			handle.DOAnchorPos(position, toggleAnimationDuration).SetEase(toggleEase);
			return;
		}
#endif

		background.color = color;
		handle.anchoredPosition = position;
	}

    public void GameSelection()
    {
        SceneManager.LoadScene("GameSelectionScene");
    }

	public void OnPrivacyBtn()
    {
        Application.OpenURL("https://sites.google.com/view/cybrongamesstudio/home");
    }
}
