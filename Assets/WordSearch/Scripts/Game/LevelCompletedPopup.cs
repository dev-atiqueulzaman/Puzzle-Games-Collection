using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BBG.WordSearch
{
	public class LevelCompletedPopup : Popup
	{
		#region Inspector Variables

		[Space]

		[SerializeField] private GameObject playAgainButton			= null;
		[SerializeField] private GameObject nextLevelButton			= null;

		[Space]

		[SerializeField] private GameObject rewardsContainer		= null;
		[SerializeField] private GameObject coinRewardContainer		= null;
		[SerializeField] private GameObject keyRewardContainer		= null;
		[SerializeField] private TextMeshProUGUI		coinAmountText		= null;
		[SerializeField] private TextMeshProUGUI		coinRewardAmountText	= null;
		[SerializeField] private Text		keyRewardAmountText		= null;

		private Button doubleButton;

		#endregion

		#region Public Methods

		public override void OnShowing(object[] inData)
		{
			base.OnShowing(inData);

			bool	progressLevelCompleted	= (bool)inData[0];
			int		coinsAwarded			= (int)inData[1];
			int		keyAwarded				= (int)inData[2];
			bool	lastLevel				= (bool)inData[3];

			//playAgainButton.SetActive(!progressLevelCompleted);
			//nextLevelButton.SetActive(progressLevelCompleted && !lastLevel);

			bool awardCoins	= coinsAwarded > 0;
			bool awardKeys	= keyAwarded > 0;

			rewardsContainer.SetActive(awardCoins || awardKeys);
			coinRewardContainer.SetActive(awardCoins);
			keyRewardContainer.SetActive(awardKeys);

			if (coinAmountText != null)
			{
				coinAmountText.text = GameManager.Instance.Coins.ToString();
			}

			coinRewardAmountText.text	= "x " + coinsAwarded;
			keyRewardAmountText.text	= "x " + keyAwarded;

			SetupDoubleButton(coinsAwarded);
		}

		private void SetupDoubleButton(int coins)
		{
			if (doubleButton == null)
			{
				doubleButton = global::WinFx.AddButton(transform, "Watch ad: x2 coins", new Vector2(600f, 120f));
				RectTransform rect = (RectTransform)doubleButton.transform;
				rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0f);
				rect.anchoredPosition = new Vector2(0f, 330f);
			}

			doubleButton.gameObject.SetActive(coins > 0);
			doubleButton.interactable = true;
			doubleButton.onClick.RemoveAllListeners();
			doubleButton.onClick.AddListener(() =>
			{
				doubleButton.interactable = false;
				AdsAdapter.showRewardedVideoWithDelay(() =>
				{
					global::DataSaver.AddCoins(coins);
					coinRewardAmountText.text = "x " + (coins * 2);
					if (coinAmountText != null)
						coinAmountText.text = GameManager.Instance.Coins.ToString();
					doubleButton.gameObject.SetActive(false);
				});
			});
		}

		#endregion
	}
}
