using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow
{
    public class BrickUICurrencyButton : MonoBehaviour
    {
        [SerializeField] BrickCurrencyType currencyType;
        [SerializeField] DisableMode disableMode;

        [BrickHideIf("IsColorMode")]
        [SerializeField] Sprite activeButtonSprite;
        [BrickHideIf("IsColorMode")]
        [SerializeField] Sprite disabledButtonSprite;

        [BrickHideIf("IsSpriteMode")]
        [SerializeField] Color activeButtonColor;
        [BrickHideIf("IsSpriteMode")]
        [SerializeField] Color disabledButtonColor;

        [Space]
        [SerializeField] Button button;
        [SerializeField] Image buttonImage;
        [SerializeField] TMP_Text buttonText;
        [SerializeField] Image currencyImage;
        [SerializeField] CanvasGroup textAndIconCanvasGroup;

        [Space]
        [SerializeField] string analyticsSink;

        private int currentPrice;
        private BrickCurrency currency;

        private bool isSubscribed;

        public event SimpleCallback Purchased;

        private void OnEnable()
        {
            Subscribe();
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        public void Init(int price)
        {
            Init(price, currencyType);
        }

        public void Init(BrickCurrencyAmount currencyAmount)
        {
            Init(currencyAmount.Amount, currencyAmount.BrickCurrencyType);
        }

        public void Init(int price, BrickCurrencyType currencyType)
        {
            this.currencyType = currencyType;
            this.currency = BrickCurrencyController.GetCurrency(currencyType);

            button.onClick.AddListener(OnButtonClicked);

            currentPrice = price;

            currencyImage.sprite = currency.Icon;
            buttonText.text = BrickCurrencyHelper.Format(currentPrice);

            Subscribe();

            UpdateVisuals();
        }

        private void UpdateVisuals()
        {
            // activate button
            if (currency.Amount >= currentPrice)
            {
                button.interactable = true;
                textAndIconCanvasGroup.alpha = 1f;

                if (disableMode == DisableMode.Sprite)
                {
                    buttonImage.sprite = activeButtonSprite;
                }
                else
                {
                    buttonImage.color = activeButtonColor;
                }
            }
            // disable button
            else
            {
                button.interactable = false;
                textAndIconCanvasGroup.alpha = 0.6f;

                if (disableMode == DisableMode.Sprite)
                {
                    buttonImage.sprite = disabledButtonSprite;
                }
                else
                {
                    buttonImage.color = disabledButtonColor;
                }
            }
        }

        private void Subscribe()
        {
            if (isSubscribed)
                return;

            if (currency == null)
                return;

            isSubscribed = true;
            currency.OnCurrencyChanged += OnCurrencyChanged;
        }

        private void Unsubscribe()
        {
            if (!isSubscribed)
                return;

            if (currency == null)
                return;

            isSubscribed = false;
            currency.OnCurrencyChanged -= OnCurrencyChanged;
        }

        private void OnCurrencyChanged(BrickCurrency currency, int amountDifference)
        {
            UpdateVisuals();
        }

        private void OnButtonClicked()
        {
#if MODULE_HAPTIC
            BrickHaptic.Play(BrickHaptic.HAPTIC_HARD);
#endif

            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

            if (BrickCurrencyController.HasAmount(currencyType, currentPrice))
            {
                BrickCurrencyController.Substract(currencyType, currentPrice, analyticsSink);

                Purchased?.Invoke();
            }
        }

        #region Editor

        private enum DisableMode
        {
            Sprite = 0,
            Color = 1,
        }

        private bool IsColorMode()
        {
            return disableMode == DisableMode.Color;
        }

        private bool IsSpriteMode()
        {
            return disableMode == DisableMode.Sprite;
        }

        #endregion
    }
}