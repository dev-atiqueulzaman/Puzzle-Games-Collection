using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if MT_DOTWEEN
using DG.Tweening;
#endif

namespace BBG
{
	public class SettingsPopup : Popup
	{
		#region Inspector Variables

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

		[Header("Animation Settings")]
		[SerializeField] private float toggleAnimationDuration = 0.2f;
        public TextMeshProUGUI versionText;
#if MT_DOTWEEN
		[SerializeField] private Ease toggleEase = Ease.OutQuad;
#endif

        #endregion

        #region Member Variables

        private Vector2 soundHandleOnPosition;
		private Vector2 soundHandleOffPosition;
		private Vector2 musicHandleOnPosition;
		private Vector2 musicHandleOffPosition;

		#endregion

		#region Unity Methods

		private void Start()
		{
			CalculateTogglePositions(soundToggleHandle, out soundHandleOnPosition, out soundHandleOffPosition);
			CalculateTogglePositions(musicToggleHandle, out musicHandleOnPosition, out musicHandleOffPosition);

			RefreshToggleStates();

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

		#endregion

		#region Public Methods

		public override void OnShowing(object[] inData)
		{
			base.OnShowing(inData);
			RefreshToggleStates();
		}

		#endregion

		#region Private Methods

		private void OnSoundToggleChanged(bool isOn)
		{
			global::DataSaver.SetSound(isOn);

			if (SoundManager.Exists())
			{
				SoundManager.Instance.SetSoundTypeOnOff(SoundManager.SoundType.SoundEffect, isOn);
			}

			UpdateSoundToggleVisual(isOn, true);
		}

		private void OnMusicToggleChanged(bool isOn)
		{
			global::DataSaver.SetMusic(isOn);

			if (SoundManager.Exists())
			{
				SoundManager.Instance.SetSoundTypeOnOff(SoundManager.SoundType.Music, isOn);
			}

			UpdateMusicToggleVisual(isOn, true);
		}

		private void RefreshToggleStates()
		{
			bool isSoundOn = global::DataSaver.IsSoundOn();
			bool isMusicOn = global::DataSaver.IsMusicOn();

			if (soundToggle != null)
			{
				soundToggle.SetIsOnWithoutNotify(isSoundOn);
			}

			if (musicToggle != null)
			{
				musicToggle.SetIsOnWithoutNotify(isMusicOn);
			}

			UpdateSoundToggleVisual(isSoundOn, false);
			UpdateMusicToggleVisual(isMusicOn, false);

			if (SoundManager.Exists())
			{
				SoundManager.Instance.SetSoundTypeOnOff(SoundManager.SoundType.SoundEffect, isSoundOn);
				SoundManager.Instance.SetSoundTypeOnOff(SoundManager.SoundType.Music, isMusicOn);
			}
		}

		private void CalculateTogglePositions(RectTransform handle, out Vector2 onPosition, out Vector2 offPosition)
		{
			onPosition = Vector2.zero;
			offPosition = Vector2.zero;

			if (handle == null || !(handle.parent is RectTransform toggleRect))
			{
				return;
			}

			float padding = (toggleRect.rect.width - handle.rect.width) * 0.5f;
			onPosition = new Vector2(padding, handle.anchoredPosition.y);
			offPosition = new Vector2(-padding, handle.anchoredPosition.y);
		}

		private void UpdateSoundToggleVisual(bool isOn, bool animate)
		{
			UpdateToggleVisual(
				soundToggleBackground,
				soundToggleHandle,
				isOn ? soundToggleOnColor : soundToggleOffColor,
				isOn ? soundHandleOnPosition : soundHandleOffPosition,
				animate);
		}

		private void UpdateMusicToggleVisual(bool isOn, bool animate)
		{
			UpdateToggleVisual(
				musicToggleBackground,
				musicToggleHandle,
				isOn ? musicToggleOnColor : musicToggleOffColor,
				isOn ? musicHandleOnPosition : musicHandleOffPosition,
				animate);
		}

		private void UpdateToggleVisual(Image background, RectTransform handle, Color color, Vector2 position, bool animate)
		{
			if (background == null || handle == null)
			{
				return;
			}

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

		    public void OnPrivacyBtn()
    {
        Application.OpenURL("https://sites.google.com/view/cybrongamesstudio/home");
    }

		#endregion
	}
}
