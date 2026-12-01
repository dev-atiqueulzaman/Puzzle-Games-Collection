using BrickFlow.IAPStore;
using BrickFlow.SkinStore;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BrickFlow
{
    public class BrickUIMainMenu : BrickUIPage
    {
        public readonly float BUTTONS_RIGHT_OFFSET_X = 300F;

        [BrickBoxGroup("References", "References")]
        [SerializeField] RectTransform safeAreaRectTransform;
        [BrickBoxGroup("References")]
        [SerializeField] RectTransform tapToPlayRect;

        [BrickBoxGroup("Top Panel", "Top Panel")]
        [SerializeField] BrickCurrencyUIPanelSimple coinsPanel;

        [BrickBoxGroup("Side Buttons", "Side Buttons")]
        [SerializeField] BrickUIMainMenuButton noAdsButton;
        [BrickBoxGroup("Side Buttons")]
        [SerializeField] BrickUIMainMenuButton storeButton;
        [BrickBoxGroup("Side Buttons")]
        [SerializeField] BrickUIMainMenuButton skinsStoreButton;

        [BrickBoxGroup("Static Map", "Static Map")]
        [SerializeField] BrickStaticMapPanel staticMapPanel;
                
        private BrickUIScaleAnimation coinsLabelScalable;

        private void OnEnable()
        {
            //AdsManager.ForcedAdDisabled += ForceAdPurchased;
        }

        private void OnDisable()
        {
            //AdsManager.ForcedAdDisabled -= ForceAdPurchased;
        }

        public override void Init()
        {
            coinsLabelScalable = new BrickUIScaleAnimation(coinsPanel);
            coinsPanel.Init();

            staticMapPanel.Init();

            noAdsButton.Init(BUTTONS_RIGHT_OFFSET_X);
            storeButton.Init(BUTTONS_RIGHT_OFFSET_X);
            skinsStoreButton.Init(BUTTONS_RIGHT_OFFSET_X);

            noAdsButton.Button.onClick.AddListener(NoAdButton);
            storeButton.Button.onClick.AddListener(StoreButton);
            skinsStoreButton.Button.onClick.AddListener(OnSkinsStoreButtonClicked);
            coinsPanel.AddButton.onClick.AddListener(AddCoinsButton);

            BrickNotchSaveArea.RegisterRectTransform(safeAreaRectTransform);
        }

        #region Show/Hide

        public override void PlayShowAnimation()
        {
            HideAdButton(true);

            coinsLabelScalable.Show();

            ShowAdButton();

            storeButton.Show();
            skinsStoreButton.Show();

            BrickUIController.OnPageOpened(this);
        }

        public override void PlayHideAnimation()
        {
            BrickUIController.OnPageClosed(this);
        }

        #endregion

        #region Side Buttons

        private void ShowAdButton(bool immediately = false)
        {
            if (!AdsAdapter._remove_ads/*AdsManager.IsForcedAdEnabled()*/)
            {
                noAdsButton.Show(immediately);
            }
            else
            {
                noAdsButton.Hide(immediately: true);
            }
        }

        private void HideAdButton(bool immediately = false)
        {
            if(!AdsAdapter._remove_ads/*AdsManager.IsForcedAdEnabled()*/)
            {
                noAdsButton.Hide(immediately);
            }
        }

        private void ForceAdPurchased()
        {
            noAdsButton.Hide(true);
        }

        #endregion


        #region Buttons

        public void NoAdButton()
        {
            BrickUIController.ShowPage<BrickUINoAdsPopUp>();
            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);
        }

        public void StoreButton()
        {
            BrickUIController.ShowPage<BrickUIStore>();

            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);
        }

        public void AddCoinsButton()
        {
            BrickUIController.ShowPage<BrickUIStore>();

            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);
        }

        private void OnSkinsStoreButtonClicked()
        {
            BrickUIController.ShowPage<BrickUISkinStore>();

            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);
        }

        public void OnBackButton()
        {
            Debug.Log("Back button pressed in Main Menu");

            DestroyBrickFlowPersistentObjects();

            SceneManager.LoadScene("GameSelectionScene");
        }

        // BrickFlow marks its bootstrap objects as DontDestroyOnLoad, so they would
        // otherwise leak into the GameSelectionScene and other minigames. Clean them
        // up explicitly before leaving BrickFlow.
        private void DestroyBrickFlowPersistentObjects()
        {
            GameObject audioListener = GameObject.Find("[AUDIO LISTENER]");
            if (audioListener != null)
                Destroy(audioListener);

            GameObject initializer = GameObject.Find("Initializer");
            if (initializer != null)
                Destroy(initializer);

            foreach (GameObject sceneObject in GameObject.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
            {
                if (sceneObject.name == "[AUDIO SOURCE OBJECT]")
                    Destroy(sceneObject);
            }
        }

        #endregion
    }
}
