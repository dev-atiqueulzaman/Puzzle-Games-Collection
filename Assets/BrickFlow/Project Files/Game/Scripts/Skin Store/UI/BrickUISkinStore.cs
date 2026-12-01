using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace BrickFlow.SkinStore
{
    public class BrickUISkinStore : BrickUIPage
    {
        private readonly float PANEL_BOTTOM_OFFSET_Y = -2000f;
        public readonly string STORE_ITEM_POOL_NAME = "StoreItem";

        [BrickBoxGroup("Tab", "Tab")]
        [SerializeField] GameObject tabPrefab;
        [BrickBoxGroup("Tab", "Tab")]
        [SerializeField] Transform tabContainer;

        [BrickBoxGroup("Scroll View", "Scroll View")]
        [SerializeField] RectTransform storeAnimatedPanelRect;
        [BrickBoxGroup("Scroll View", "Scroll View")]
        [SerializeField] Image storePanelBackground;
        [BrickBoxGroup("Scroll View", "Scroll View")]
        [SerializeField] ScrollRect productsScroll;
        [BrickBoxGroup("Scroll View", "Scroll View")]
        [SerializeField] Scrollbar scrollbarHorizontal;
        [BrickBoxGroup("Scroll View", "Scroll View")]
        [SerializeField] Image scrollFadeImage;
        [BrickBoxGroup("Scroll View", "Scroll View")]
        [SerializeField] BrickUISkinItemsGrid storeGrid;
        [BrickBoxGroup("Scroll View", "Scroll View")]
        [SerializeField] ScrollRect scrollView;

        [BrickBoxGroup("Refs", "Refs")]
        [SerializeField] GameObject storeItemPrefab;
        [BrickBoxGroup("Refs", "Refs")]
        [SerializeField] Sprite adsIcon;

        [BrickBoxGroup("Preview", "Preview")]
        [SerializeField] CanvasGroup previewCanvasGroup;
        [BrickBoxGroup("Preview", "Preview")]
        [SerializeField] Image backgroundImage;
        [BrickBoxGroup("Preview", "Preview")]
        [SerializeField] Image previewImage;
        [BrickBoxGroup("Preview", "Preview")]
        [SerializeField] RawImage previewRawImage;

        [BrickBoxGroup("Buttons", "Buttons")]
        [SerializeField] Button closeButton;

        [BrickBoxGroup("BrickCurrency", "BrickCurrency")]
        [SerializeField] BrickCurrencyUIPanelSimple currencyPanel;
        [BrickBoxGroup("BrickCurrency", "BrickCurrency")]
        [SerializeField] BrickUIFadeAnimation currencyPanelFade;
        [BrickBoxGroup("BrickCurrency", "BrickCurrency")]
        [SerializeField] Button coinsForAdsButton;
        [BrickBoxGroup("BrickCurrency", "BrickCurrency")]
        [SerializeField] TextMeshProUGUI coinsForAdsText;
        [BrickBoxGroup("BrickCurrency", "BrickCurrency")]
        [SerializeField] Image coinsForAdsCurrencyImage;

        [BrickBoxGroup("Safe Area", "Safe Area")]
        [SerializeField] RectTransform safeAreaRectTransform;

        private List<BrickUISkinStoreTab> tabs;
        private Dictionary<BrickTabData, BrickUISkinStoreTab> tabsDictionary;

        private static BrickPoolGeneric<BrickUISkinItem> storeItemPool;
        private static float startedStorePanelRectPositionY;

        private BrickSkinStoreProductContainer SelectedProductContainer { get; set; }
        public Sprite AdsIcon => adsIcon;

        private List<BrickSkinStoreProductContainer> currentPageProductContainers;
        private List<BrickSkinStoreProductContainer> lockedPageProductContainers = new List<BrickSkinStoreProductContainer>();

        private BrickCurrency rewardForAdsCurrency;

        private BrickSkinPreview3D storePreview3D;

        public BrickSkinStoreController Controller => BrickSkinStoreController.Instance;

        public override void Init()
        {
            startedStorePanelRectPositionY = storeAnimatedPanelRect.anchoredPosition.y;

            storeItemPool = new BrickPoolGeneric<BrickUISkinItem>(storeItemPrefab, STORE_ITEM_POOL_NAME);

            coinsForAdsText.text = "GET\n" + Controller.CoinsForAdsAmount;

            rewardForAdsCurrency = BrickCurrencyController.GetCurrency(Controller.CoinsForAdsCurrency);

            currencyPanel.Init();

            BrickNotchSaveArea.RegisterRectTransform(safeAreaRectTransform);
        }

        private void OnDestroy()
        {
            BrickPoolManager.DestroyPool(storeItemPool);
        }

        public override void PlayShowAnimation()
        {
            previewCanvasGroup.alpha = 0;
            previewCanvasGroup.DOFade(1, 0.3f);

            InitStoreUI(true);

            storeAnimatedPanelRect.anchoredPosition = storeAnimatedPanelRect.anchoredPosition.SetY(PANEL_BOTTOM_OFFSET_Y);

            storeAnimatedPanelRect.DOAnchoredPosition(new Vector3(storeAnimatedPanelRect.anchoredPosition.x, startedStorePanelRectPositionY + 100f, 0f), 0.4f).SetEasing(BrickEase.Type.SineInOut).OnComplete(delegate
            {
                storeAnimatedPanelRect.DOAnchoredPosition(new Vector3(storeAnimatedPanelRect.anchoredPosition.x, startedStorePanelRectPositionY, 0f), 0.2f).SetEasing(BrickEase.Type.SineInOut).OnComplete(() =>
                {
                    BrickUIController.OnPageOpened(this);
                });
            });

            closeButton.transform.localScale = Vector3.zero;
            closeButton.DOScale(1, 0.3f).SetEasing(BrickEase.Type.SineOut);

            //coinsForAdsButton.gameObject.SetActive(AdsManager.Settings.RewardedVideoType != BrickAdProvider.Disable);
            coinsForAdsButton.interactable = true;
            coinsForAdsCurrencyImage.sprite = rewardForAdsCurrency.Icon;

            currencyPanelFade.Show(0.3f, immediately: true);

            AdsAdapter.hideBanner();
            //AdsManager.HideBanner();
        }

        public void InitStoreUI(bool resetScroll = false)
        {
            // Clear pools
            storeItemPool?.ReturnToPoolEverything(true);

            SelectedProductContainer = Controller.GetSelectedProductContainer();

            BrickTabData tab = Controller.SelectedTabData;
            if (tab.BrickPreviewType == BrickPreviewType.Preview_2D)
            {
                previewRawImage.enabled = false;
                backgroundImage.enabled = true;
                previewImage.enabled = true;
            }
            else
            {
                previewRawImage.enabled = true;
                backgroundImage.enabled = false;
                previewImage.enabled = false;

                if (storePreview3D != null)
                    Destroy(storePreview3D.gameObject);

                storePreview3D = Instantiate(tab.PreviewPrefab).GetComponent<BrickSkinPreview3D>();
                storePreview3D.Init();
                storePreview3D.SpawnProduct(SelectedProductContainer.BrickProductData);

                previewRawImage.texture = storePreview3D.Texture;
            }

            previewImage.sprite = SelectedProductContainer.BrickProductData.Preview2DSprite;
            backgroundImage.color = Controller.SelectedTabData.BackgroundColor;
            backgroundImage.sprite = Controller.SelectedTabData.BackgroundImage;

            storeGrid.Init(Controller, Controller.GetProducts(Controller.SelectedTabData), SelectedProductContainer.BrickProductData.UniqueId);

            if (resetScroll)
                scrollView.normalizedPosition = Vector2.up;

            UpdateCurrentPage(true);

            for (int i = 0; i < tabs.Count; i++)
            {
                tabs[i].SetSelectedStatus(tabs[i].Data == Controller.SelectedTabData);
            }
        }

        private void UpdateCurrentPage(bool redrawStorePage)
        {
            currentPageProductContainers = Controller.GetProducts(Controller.SelectedTabData);

            lockedPageProductContainers.Clear();

            for (int i = 0; i < currentPageProductContainers.Count; i++)
            {
                BrickSkinStoreProductContainer container = currentPageProductContainers[i];

                if (!container.IsUnlocked && !container.BrickProductData.IsDummy)
                {
                    lockedPageProductContainers.Add(container);
                }
            }

            if (redrawStorePage)
            {
                storeGrid.UpdateItems(SelectedProductContainer.BrickProductData.UniqueId);
            }

            storePanelBackground.color = Controller.SelectedTabData.PanelColor;
            scrollFadeImage.color = Controller.SelectedTabData.PanelColor;

            productsScroll.enabled = currentPageProductContainers.Count > 6;
            scrollbarHorizontal.gameObject.SetActive(currentPageProductContainers.Count > 6);
            scrollFadeImage.gameObject.SetActive(currentPageProductContainers.Count > 6);

            bool isEven = currentPageProductContainers.Count % 2 == 0;

            if (isEven)
            {
                scrollbarHorizontal.numberOfSteps = (currentPageProductContainers.Count - 6) / 2 + 1;
            }
            else
            {
                scrollbarHorizontal.numberOfSteps = (currentPageProductContainers.Count - 6) / 2 + 2;
            }
        }

        public override void PlayHideAnimation()
        {
            closeButton.DOScale(0, 0.3f).SetEasing(BrickEase.Type.SineIn);

            if (storePreview3D != null)
            {
                Destroy(storePreview3D.gameObject);
            }

            previewCanvasGroup.DOFade(0, 0.3f);

            storeAnimatedPanelRect.DOAnchoredPosition(new Vector3(storeAnimatedPanelRect.anchoredPosition.x, startedStorePanelRectPositionY + 100f, 0f), 0.2f).SetEasing(BrickEase.Type.SineInOut).OnComplete(delegate
            {
                storeAnimatedPanelRect.DOAnchoredPosition(new Vector3(storeAnimatedPanelRect.anchoredPosition.x, PANEL_BOTTOM_OFFSET_Y, 0f), 0.4f).SetEasing(BrickEase.Type.SineInOut).OnComplete(delegate
                {
                    BrickUIController.OnPageClosed(this);

                    AdsAdapter.showBanner();
                    //AdsManager.ShowBanner();
                });
            });

            currencyPanelFade.Hide(0.3f);
        }

        public void InitTabs(BrickTabData.SimpleTabDelegate OnTabClicked)
        {
            tabsDictionary = new Dictionary<BrickTabData, BrickUISkinStoreTab>();
            tabs = new List<BrickUISkinStoreTab>();

            BrickTabData[] tabsData = Controller.Database.Tabs;
            for (int i = 0; i < tabsData.Length; i++)
            {
                if (tabsData[i].SpawnTab)
                {
                    GameObject tempTabObject = Instantiate(tabPrefab, tabContainer);
                    tempTabObject.transform.ResetLocal();
                    tempTabObject.SetActive(true);

                    BrickUISkinStoreTab skinStoreTab = tempTabObject.GetComponent<BrickUISkinStoreTab>();
                    skinStoreTab.Init(tabsData[i], OnTabClicked);

                    tabs.Add(skinStoreTab);

                    tabsDictionary.Add(tabsData[i], skinStoreTab);
                }
            }
        }

        public void SetSelectedTab(BrickTabData tabData)
        {
            foreach (BrickUISkinStoreTab tab in tabs)
            {
                tab.SetSelectedStatus(tab.Data == tabData);
            }

            InitStoreUI(true);
        }

        public void GetCoinsForAdsButton()
        {
            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

            coinsForAdsButton.interactable = false;

            AdsAdapter.showRewardedVideoWithDelay(() => 
            {
                FirebaseManager.LogEvent("vid_coins_reward");
                BrickFloatingCloud.SpawnCurrency(rewardForAdsCurrency.BrickCurrencyType.ToString(), coinsForAdsText.rectTransform, currencyPanel.RectTransform, 20, "", () =>
                {
                    BrickCurrencyController.Add(rewardForAdsCurrency.BrickCurrencyType, Controller.CoinsForAdsAmount);

                    UpdateCurrentPage(true);

                    coinsForAdsButton.interactable = true;
                });
            });

            //AdsManager.ShowRewardBasedVideo((bool success) =>
            //{
            //    if (success)
            //    {
            //        BrickFloatingCloud.SpawnCurrency(rewardForAdsCurrency.BrickCurrencyType.ToString(), coinsForAdsText.rectTransform, currencyPanel.RectTransform, 20, "", () =>
            //        {
            //            BrickCurrencyController.Add(rewardForAdsCurrency.BrickCurrencyType, Controller.CoinsForAdsAmount);

            //            UpdateCurrentPage(true);

            //            coinsForAdsButton.interactable = true;
            //        });
            //    }
            //    else
            //    {
            //        coinsForAdsButton.interactable = true;
            //    }
            //});
        }

        public void CloseButton()
        {
            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

            BrickUIController.HidePage<BrickUISkinStore>();
        }
    }
}