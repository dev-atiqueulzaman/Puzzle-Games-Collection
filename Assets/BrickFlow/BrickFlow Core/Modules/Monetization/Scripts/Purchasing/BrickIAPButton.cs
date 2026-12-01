using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow
{
    public class BrickIAPButton : MonoBehaviour
    {
        [SerializeField] Image backImage;
        [SerializeField] Button button;
        [SerializeField] TMP_Text priceText;
        [SerializeField] GameObject loadingObject;

        [Space]
        [SerializeField] Sprite activeBackSprite;
        [SerializeField] Sprite unactiveBackSprite;

        private BrickProductKeyType key;

        private void Awake()
        {
            button.onClick.AddListener(OnButtonClicked);
        }

        public void Init(BrickProductKeyType key)
        {
            this.key = key;

            UpdateState();
        }

        public void UpdateState()
        {
            UpdateState(BrickIAPManager.GetProductData(key));
        }

        public void UpdateState(BrickProductData product)
        {
            if (loadingObject == null || priceText == null || backImage == null)
            {
                Debug.LogWarning($"[BrickIAPButton] UI references are not assigned. Skipping UpdateState. Key: {key}");

                return;
            }

            if (product != null)
            {
                loadingObject.SetActive(false);
                priceText.gameObject.SetActive(true);

                backImage.sprite = activeBackSprite;

                if (product.Price != 0.01m)
                {
                    priceText.text = product.GetLocalPrice();
                }
                else
                {
                    BrickIAPItem iapItem = BrickIAPManager.GetIAPItem(key);
                    if(iapItem != null)
                    {
                        priceText.text = $"USD {iapItem.DefaultUSDPrice}";
                    }
                    else
                    {
                        priceText.text = product.GetLocalPrice();
                    }
                }
            }
            else
            {
                SetDisabledState();
            }
        }

        private void SetDisabledState()
        {
            if (loadingObject != null)
                loadingObject.SetActive(true);

            if (priceText != null)
                priceText.gameObject.SetActive(false);

            if (backImage != null && unactiveBackSprite != null)
                backImage.sprite = unactiveBackSprite;
        }

        private void OnButtonClicked()
        {
#if MODULE_HAPTIC
            BrickHaptic.Play(BrickHaptic.HAPTIC_HARD);
#endif

            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

            BrickIAPManager.BuyProduct(key);
        }
    }
}