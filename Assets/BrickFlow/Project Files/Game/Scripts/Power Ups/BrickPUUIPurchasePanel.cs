using TMPro;
using UnityEngine;
using UnityEngine.UI;
using BrickFlow.IAPStore;

namespace BrickFlow
{
    public class BrickPUUIPurchasePanel : BrickUIPage, BrickIPopupWindow, BrickIPausePopup
    {
        [SerializeField] RectTransform safeAreaTransform;

        [Space(5)]
        [SerializeField] Image powerUpPurchasePreview;
        [SerializeField] TMP_Text powerUpPurchaseAmountText;
        [SerializeField] TMP_Text powerUpPurchaseDescriptionText;
        [SerializeField] TMP_Text powerUpPurchasePriceText;
        [SerializeField] Image powerUpPurchaseIcon;

        [Space(5)]
        [SerializeField] Button smallCloseButton;
        [SerializeField] Button bigCloseButton;
        [SerializeField] Button purchaseButton;
        [SerializeField] Button purchaseRVButton;

        [Space(5)]
       // [SerializeField] BrickCurrencyUIPanelSimple currencyPanel;

        private BrickPUSettings settings;

        public bool IsOpened => canvas.enabled;

        private void Awake()
        {
            smallCloseButton.onClick.AddListener(OnCloseButtonClicked);
          //  bigCloseButton.onClick.AddListener(OnCloseButtonClicked);
            purchaseButton.onClick.AddListener(OnPurchasePUButtonClicked);
            purchaseRVButton.onClick.AddListener(OnPurchaseRVButtonClicked);
            //currencyPanel.AddButton.onClick.AddListener(AddCoinsButton);
        }

        public override void Init()
        {
            BrickNotchSaveArea.RegisterRectTransform(safeAreaTransform);
        }

        public override void PlayShowAnimation()
        {
            if(settings == null)
            {
                Debug.LogError("BrickPUSettings is not set for BrickPUUIPurchasePanel!");

                return;
            }

            //currencyPanel.Init();

            powerUpPurchasePreview.sprite = settings.Icon;
            powerUpPurchaseDescriptionText.text = settings.Description;
            powerUpPurchasePriceText.text = settings.Price.ToString();
            powerUpPurchaseAmountText.text = string.Format("x{0}", settings.PurchaseAmount);

            BrickCurrency currency = BrickCurrencyController.GetCurrency(settings.BrickCurrencyType);
            powerUpPurchaseIcon.sprite = currency.Icon;

            //if (settings.PurchaseOption == BrickPUSettings.PurchaseType.BrickCurrency)
            //{
            //    purchaseButton.gameObject.SetActive(true);
            //    purchaseRVButton.gameObject.SetActive(false);
            //}
            //else
            //{
            //    purchaseButton.gameObject.SetActive(false);
            //    purchaseRVButton.gameObject.SetActive(true);
            //}

            BrickUIController.OnPageOpened(this);
        }

        public override void PlayHideAnimation()
        {
            BrickUIController.OnPageClosed(this);
        }

        public static void Show(BrickPUSettings settings)
        {
            BrickPUUIPurchasePanel purchasePanel = BrickUIController.GetPage<BrickPUUIPurchasePanel>();
            if (purchasePanel == null)
            {
                Debug.LogError("BrickPUUIPurchasePanel is not found in the scene!");
                return;
            }

            purchasePanel.settings = settings;

            BrickUIController.ShowPage<BrickPUUIPurchasePanel>();
        }

        public void OnPurchasePUButtonClicked()
        {
            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

            bool purchaseSuccessful = BrickPUController.PurchasePowerUp(settings.Type);

            if (purchaseSuccessful)
            {
                BrickUIController.HidePage<BrickPUUIPurchasePanel>();
            }
            else
            {
                // Not enough coins: offer an ad, coins or a booster pack
                var type = settings.Type;
                var walletType = BrickPUController.WalletTypeOf(type);
                if (walletType.HasValue)
                    BoosterWallet.RequestMore(walletType.Value, () =>
                    {
                        if (BrickPUController.TryDrainWallet(type))
                            BrickUIController.HidePage<BrickPUUIPurchasePanel>();
                    });
            }
        }

        public void OnPurchaseRVButtonClicked()
        {
            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

#if MODULE_MONETIZATION

            AdsAdapter.showRewardedVideoWithDelay(() => 
            {
                print("rewarded");
                BrickPUController.AddPowerUp(settings.Type, settings.PurchaseAmount);

                BrickUIController.HidePage<BrickPUUIPurchasePanel>();
                FirebaseManager.LogEvent($"vid_pu_{settings.Type}");
            });

            //AdsManager.ShowRewardBasedVideo((bool reward) =>
            //{
            //    if(reward)
            //    {
            //        BrickPUController.AddPowerUp(settings.Type, settings.PurchaseAmount);

            //        BrickUIController.HidePage<BrickPUUIPurchasePanel>();
            //    }
            //}, $"PU{settings.Type}");
#else
            Debug.LogWarning("BrickMonetization module is missing!");

            BrickPUController.AddPowerUp(settings.Type, settings.PurchaseAmount);
            
            BrickUIController.HidePage<BrickPUUIPurchasePanel>();
#endif
        }

        private void OnCloseButtonClicked()
        {
            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

            BrickUIController.HidePage<BrickPUUIPurchasePanel>();
        }

        public void AddCoinsButton()
        {
            BrickUIController.ShowPage<BrickUIStore>();

            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);
        }
    }
}