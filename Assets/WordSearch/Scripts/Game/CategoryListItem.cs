using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#if BBG_MT_IAP
using BBG.MobileTools;
#endif

namespace BBG.WordSearch
{
	public class CategoryListItem : RecyclableListItem<CategoryInfo>
	{
		#region Inspector Variables

		[SerializeField] private Text			nameText				= null;
		[SerializeField] private Image			iconImage				= null;
		[SerializeField] private Image			backgroundImage			= null;
		[SerializeField] private ProgressBar	levelProgressBar		= null;
		[SerializeField] private Text			levelProgressText		= null;

		[Space]

		[SerializeField] private GameObject		progressBarContainer	= null;
		[SerializeField] private GameObject		lockedContainer			= null;
		[SerializeField] private GameObject		coinsUnlockContainer	= null;
		[SerializeField] private GameObject		keysUnlockContainer		= null;
		[SerializeField] private GameObject		iapUnlockContainer		= null;

		[Space]

		[SerializeField] private Text			coinsUnlockAmountText	= null;
		[SerializeField] private Text			keysUnlockAmountText	= null;
		[SerializeField] private Text			iapUnlockPriceText		= null;
		[SerializeField] private Sprite		videoIcon				= null;

		#endregion

		#region Member Variables

		private const float animDuration	= 400f;
		private const float animStartY		= -150f;
		private const float animStartScale	= 0.8f;

		#if BBG_MT_IAP
		private string	lockedProductId;
		#endif

		private Text	playText;
		private Image	playIcon;
		private float	playTextX;

		#endregion

		#region Public Methods

		public override void Initialize(CategoryInfo categoryInfo)
		{

		}

		public override void Setup(CategoryInfo categoryInfo)
		{
			nameText.text			= categoryInfo.displayName;
			iconImage.sprite		= categoryInfo.icon;
			backgroundImage.color	= categoryInfo.categoryColor;
			lockedContainer.GetComponent<Image>().color = categoryInfo.lockColor;

            SetProgress(categoryInfo);

			SetLocked(categoryInfo);
		}

		public override void Removed()
		{
			#if BBG_MT_IAP
			IAPManager.Instance.OnIAPInitialized -= OnIAPInitialized;
			#endif
		}

		#endregion

		#region Private Methods

		private void SetProgress(CategoryInfo categoryInfo)
		{
			int totalLevels			= categoryInfo.levelFiles.Count;
			int numLevelsCompleted	= GameManager.Instance.LastCompletedLevels.ContainsKey(categoryInfo.saveId) ? GameManager.Instance.LastCompletedLevels[categoryInfo.saveId] + 1 : 0;

			levelProgressBar.SetProgress((float)numLevelsCompleted / (float)totalLevels);

			//levelProgressText.text = string.Format("{0} / {1}", numLevelsCompleted, totalLevels);
		}

		private void SetLocked(CategoryInfo categoryInfo)
		{
			bool isCategoryLocked = GameManager.Instance.IsCategoryLocked(categoryInfo);

		//	progressBarContainer.SetActive(!isCategoryLocked);
			lockedContainer.SetActive(isCategoryLocked);
			// Locked categories are unlocked with a rewarded ad, so the Play button says that
			bool isIap = categoryInfo.lockType == CategoryInfo.LockType.IAP;
			coinsUnlockContainer.SetActive(false);
			keysUnlockContainer.SetActive(false);
			iapUnlockContainer.SetActive(isCategoryLocked && isIap);

			if (playText == null)
			{
				foreach (Text text in GetComponentsInChildren<Text>(true))
				{
					if (text.text == "Play") playText = text;
				}

				if (playText != null) playTextX = playText.rectTransform.anchoredPosition.x;
			}

			if (playText != null)
			{
				playText.horizontalOverflow = HorizontalWrapMode.Overflow;
				playText.verticalOverflow = VerticalWrapMode.Overflow;
				// Draw above the lock bar, which otherwise hides the label
				playText.transform.SetAsLastSibling();
				playText.text = isCategoryLocked && !isIap ? "Watch Ad" : "Play";
				ShowVideoIcon(isCategoryLocked && !isIap);
			}

			#if BBG_MT_IAP
			IAPManager.Instance.OnIAPInitialized -= OnIAPInitialized;
			#endif

			if (isIap)
			{
				SetIAPPrice(categoryInfo.iapProductId);
			}
		}

		// Video icon in front of "Watch Ad", with the pair kept centred on the button
		private void ShowVideoIcon(bool show)
		{
			const float iconSize = 58f, spacing = 14f;

			if (playIcon == null)
			{
				if (!show || videoIcon == null) return;

				playIcon = new GameObject("VideoIcon", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
				playIcon.gameObject.layer = gameObject.layer;
				playIcon.transform.SetParent(playText.transform, false);
				playIcon.sprite = videoIcon;
				playIcon.preserveAspect = true;
				playIcon.raycastTarget = false;
				playIcon.rectTransform.sizeDelta = new Vector2(iconSize, iconSize);
			}

			playIcon.gameObject.SetActive(show);
			playIcon.rectTransform.anchoredPosition = new Vector2(-(playText.preferredWidth + iconSize) * 0.5f - spacing, 0f);

			Vector2 position = playText.rectTransform.anchoredPosition;
			position.x = playTextX + (show ? (iconSize + spacing) * 0.5f : 0f);
			playText.rectTransform.anchoredPosition = position;
		}

		private void SetIAPPrice(string productId)
		{
			#if BBG_MT_IAP
			if (IAPManager.Instance.IsInitialized)
			{
				UnityEngine.Purchasing.Product product = IAPManager.Instance.GetProductInformation(productId);

				if (product == null)
				{
					iapUnlockPriceText.text = "Does Not Exist";
				}
				else
				{
					iapUnlockPriceText.text = product.metadata.localizedPriceString;
				}
			}
			else
			{
				lockedProductId							= productId;
				IAPManager.Instance.OnIAPInitialized	+= OnIAPInitialized;
			}
			#else
			iapUnlockPriceText.text = "IAP Not Enabled";
			#endif
		}

		private void OnIAPInitialized(bool success)
		{
			#if BBG_MT_IAP
			IAPManager.Instance.OnIAPInitialized -= OnIAPInitialized;

			if (success)
			{
				SetIAPPrice(lockedProductId);
			}
			else
			{
				iapUnlockPriceText.text = "Failed To Initialize";
			}
			#endif
		}

		#endregion
	}
}
