using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow.IAPStore
{
    public class BrickUIStore : BrickUIPage
    {
        private const int OVERLAY_SORTING_LAYER = 110;
        private const float DEFAULT_STORE_HEIGHT_OFFSET = 300;

        [BrickBoxGroup("References", "References")]
        [SerializeField] RectTransform safeAreaTransform;
        [BrickBoxGroup("References")]
        [SerializeField] BrickCurrencyUIPanelSimple coinsUI;

        [BrickBoxGroup("Scroll View", "Scroll View")]
        [SerializeField] VerticalLayoutGroup layout;
        [BrickBoxGroup("Scroll View")]
        [SerializeField] RectTransform content;

        [BrickBoxGroup("Buttons", "Buttons")]
        [SerializeField] Button closeButton;
        
        private BrickIStoreElement[] offersElements;

        private void Awake()
        {
            offersElements = new BrickIStoreElement[content.childCount];
            for (int i = 0; i < offersElements.Length; i++)
            {
                Transform child = content.GetChild(i);

                BrickIStoreElement storeElement = child.GetComponent<BrickIStoreElement>();
                if(storeElement == null)
                {
                    storeElement = new BrickDefaultStoreElement((RectTransform)child);
                }

                storeElement.Init();

                offersElements[i] = storeElement;
            }

            closeButton.onClick.AddListener(OnCloseButtonClicked);
        }

        public override void Init()
        {
           // BrickNotchSaveArea.RegisterRectTransform(safeAreaTransform);

          //  coinsUI.Init();
        }

        public override void PlayHideAnimation()
        {
            BrickUIController.OnPageClosed(this);
        }

        public override void PlayShowAnimation()
        {
            float height = layout.padding.top + layout.padding.bottom + DEFAULT_STORE_HEIGHT_OFFSET;

            BrickIStoreElement[] activeOffers = offersElements.Where(x => x.IsActive).ToArray();
            for (int i = 0; i < activeOffers.Length; i++)
            {
                BrickIStoreElement offer = activeOffers[i];

                offer.KillTweenCases();
                offer.PlayAnimation(i);

                height += offer.Height;
            }

            height += activeOffers.Length * layout.spacing;

            closeButton.transform.localScale = Vector3.zero;
            closeButton.transform.DOScale(1.0f, 0.3f, 0.2f, unscaledTime: true).SetEasing(BrickEase.Type.BackOut);

            content.sizeDelta = new Vector2(0, height);
            content.anchoredPosition = Vector2.zero;

            BrickUIController.OnPageOpened(this);
        }

        public void Hide()
        {
            foreach(BrickIStoreElement offer in offersElements)
            {
                offer.KillTweenCases();
            }

            BrickUIController.HidePage<BrickUIStore>();
        }

        private void OnCloseButtonClicked()
        {
#if MODULE_HAPTIC
            BrickHaptic.Play(BrickHaptic.HAPTIC_HARD);
#endif

            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

            BrickUIController.HidePage<BrickUIStore>();
        }

        public void SpawnCurrencyCloud(RectTransform spawnRectTransform, BrickCurrencyType currencyType, int amount, SimpleCallback completeCallback = null)
        {
            BrickFloatingCloud.SpawnCurrency(currencyType.ToString(), spawnRectTransform, coinsUI.RectTransform, amount, null, completeCallback);
        }
    }
}