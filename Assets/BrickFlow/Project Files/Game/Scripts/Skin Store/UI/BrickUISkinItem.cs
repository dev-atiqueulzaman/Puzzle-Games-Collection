using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow.SkinStore
{
    public class BrickUISkinItem : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] Image productImage;
        [SerializeField] Image productMaskImage;

        [Space]
        [SerializeField] Image costBackground;
        [SerializeField] Image currencyImage;
        [SerializeField] TextMeshProUGUI costText;
        

        [Space]
        [SerializeField] Color inGamePurchaseTypeBackColor;
        [SerializeField] Color rewardedPurchaseTypeBackColor;

        [SerializeField] Color availableCostColor;
        [SerializeField] Color notAvailableCostColor;

        [Space]
        [SerializeField] Image selectionOutlineImage;
        [SerializeField] GameObject priceObj;

        [Space]
        [SerializeField] BrickSimpleBounce bounce;

        public BrickSkinStoreController Controller { get; private set; }
        public BrickSkinStoreProductContainer Data { get; private set; }

        public bool IsSelected { get; private set; }

        public void Init(BrickSkinStoreController controller, BrickSkinStoreProductContainer data, bool selected)
        {
            Data = data;

            Controller = controller;

            bounce.Init(transform);

            if (data.BrickProductData.IsDummy)
            {
                productImage.sprite = data.BrickProductData.LockedSprite;
            }
            else
            {
                if (data.IsUnlocked)
                {
                    productImage.sprite = data.BrickProductData.OpenedSprite;
                    button.enabled = true;
                    priceObj.SetActive(false);
                }
                else
                {
                    productImage.sprite = data.BrickProductData.LockedSprite;
                    priceObj.SetActive(true);

                    if (data.BrickProductData.PurchType == BrickSkinStoreProductData.PurchaseType.InGameCurrency)
                    {
                        costBackground.color = inGamePurchaseTypeBackColor;
                        currencyImage.sprite = BrickCurrencyController.GetCurrency(data.BrickProductData.BrickCurrency).Icon;
                        costText.text = data.BrickProductData.Cost.ToString();
                    }
                    else
                    {
                        costBackground.color = rewardedPurchaseTypeBackColor;
                        currencyImage.sprite = BrickUIController.GetPage<BrickUISkinStore>().AdsIcon;
                        costText.text = data.BrickProductData.RewardedVideoWatchedAmount + "/" + data.BrickProductData.Cost.ToString();

                        button.enabled = true;
                    }

                    UpdatePriceText();
                }
            }

            productMaskImage.color = Controller.SelectedTabData.ProductBackgroundColor;

            SetSelectedStatus(selected);
        }

        public void SetSelectedStatus(bool isSelected)
        {
            IsSelected = isSelected;

            if (Data.BrickProductData.IsDummy || isSelected)
            {
                button.enabled = false;
            }
            else if (Data.IsUnlocked)
            {
                button.enabled = true;
            }
            else if (Data.BrickProductData.PurchType == BrickSkinStoreProductData.PurchaseType.RewardedVideo)
            {
                button.enabled = true;
            }
            else
            {
                button.enabled = BrickCurrencyController.HasAmount(Data.BrickProductData.BrickCurrency, Data.BrickProductData.Cost);
            }

            selectionOutlineImage.gameObject.SetActive(isSelected);
        }

        public void UpdatePriceText()
        {
            if (Data.BrickProductData.PurchType == BrickSkinStoreProductData.PurchaseType.InGameCurrency)
            {
                costText.color = BrickCurrencyController.HasAmount(Data.BrickProductData.BrickCurrency, Data.BrickProductData.Cost) ? availableCostColor : notAvailableCostColor;
            }
            else
            {
                costText.color = availableCostColor;
                costText.text = Data.BrickProductData.RewardedVideoWatchedAmount + "/" + Data.BrickProductData.Cost;
            }    
        }

        public void OnButtonClicked()
        {
            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

            bounce.Bounce();

            if (Data.IsUnlocked)
            {
                Controller.SelectProduct(Data);
            }
            else
            {
                Controller.BuyProduct(Data);
            }
        }
    }
}