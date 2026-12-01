using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BrickFlow
{
    public class BrickUIIAPOffer : BrickUIPage, BrickIPopupWindow
    {
        [SerializeField] Image backgroundImage;
        [SerializeField] BrickUIScaleAnimation panelScalable; 
        [SerializeField] Button buyRemoveAdsButton;
        [SerializeField] Button smallCloseButton;

        public bool IsOpened => canvas.enabled;

        private BrickUIFadeAnimation backFade;

        private void OnEnable()
        {
            BrickIAPManager.PurchaseCompleted += OnPurchaseCompleted;
        }

        private void OnDisable()
        {
            BrickIAPManager.PurchaseCompleted -= OnPurchaseCompleted;
        }

        private void OnPurchaseCompleted(BrickProductKeyType productKeyType)
        {
            if(IsOpened)
                BrickUIController.HidePage(this);
        }

        public override void Init()
        {
            backFade = new BrickUIFadeAnimation(gameObject);

            backgroundImage.AddEvent(EventTriggerType.PointerClick, OnBackgroundClicked);

            buyRemoveAdsButton.onClick.AddListener(OnBuyButtonClicked);
            smallCloseButton.onClick.AddListener(OnCloseButtonClicked);

            backFade.Hide(immediately: true);
            panelScalable.Hide(immediately: true);
        }

        public override void PlayShowAnimation()
        {
            backFade.Show(0.2f, onCompleted: () =>
            {
                panelScalable.Show(immediately: false, duration: 0.3f);
            });

            BrickUIController.OnPageOpened(this);

            AdsAdapter.hideBanner();
            //AdsManager.HideBanner();
        }

        public override void PlayHideAnimation()
        {
            backFade.Hide(0.2f);
            panelScalable.Hide(immediately: false, duration: 0.4f, onCompleted: () =>
            {
                BrickUIController.OnPageClosed(this);
            });

            AdsAdapter.showBanner();
            //AdsManager.ShowBanner();
        }

        private void OnCloseButtonClicked()
        {
            AdsAdapter.showInterstitialWithDelayWithCloseEvent(() =>
            {
                BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);
                BrickUIController.HidePage(this);
            });
        }

        private void OnBuyButtonClicked()
        {
            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);
            //MonetizeManager.Instance.BuyNoAd();
            BrickUIController.HidePage(this);
        }

        private void OnBackgroundClicked(PointerEventData data)
        {
            BrickUIController.HidePage(this);
        }

        [BrickButton]
        private void Show()
        {
            BrickUIController.ShowPage(this);
        }

        [BrickButton]
        private void Hide()
        {
            BrickUIController.HidePage(this);
        }
    }
}