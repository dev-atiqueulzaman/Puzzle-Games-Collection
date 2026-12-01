using UnityEngine;

namespace BrickFlow
{
    public sealed class BrickIAPRewardsHolder : BrickRewardsHolder
    {
        [BrickGroup("Settings")]
        [SerializeField] BrickProductKeyType productKey;

        [Space]
        [BrickGroup("Settings")]
        [SerializeField] BrickIAPButton purchaseButton;

        private BrickIAPItem.Save save;
        private BrickProductData product;

        private void Start()
        {
            InitializeComponents();

            // Link the product type to purchase button
            purchaseButton.Init(productKey);

            // Wait for IAP Manager initialisation or call method immediately if the module is already Initialized
            BrickIAPManager.SubscribeOnPurchaseModuleInitted(OnIAPManagerLoaded);
        }

        private void OnEnable()
        {
            // Subscribe to purchase callback
            BrickIAPManager.PurchaseCompleted += OnPurchaseComplete;
        }

        private void OnDisable()
        {
            // Unsubscribe from purchase callback
            BrickIAPManager.PurchaseCompleted -= OnPurchaseComplete;
        }

        private void OnIAPManagerLoaded()
        {
            // Get the product save file to check if it was previously purchased
            // This data is stored only locally so after the game reinstall it will be reset
            save = BrickSaveController.GetSaveObject<BrickIAPItem.Save>($"iap_{productKey}");

            // Get product data wrapper
            // To acess Unity IAP product use product.Product property
            product = BrickIAPManager.GetProductData(productKey);
            Debug.Log($"{productKey} isPurchased: " + save.IsPurchased);
            // Update button state
            // If there is problem with the internet connection or server didn't return product data loading animation appeared
            purchaseButton.UpdateState(product);

            if (BrickIAPManager.IsPurchased(productKey) || product.BrickProductType == BrickProductType.NonConsumable && save.IsPurchased)
            {
                // Disable holder if it's an one time purchase (non-consumable) product 
                if (product.BrickProductType == BrickProductType.NonConsumable)
                {
                    // Disable holder game object
                    gameObject.SetActive(false);
                    Debug.Log("============ purchased " + productKey);
                    return;
                }
            }

            // Check if holder needs to be disabled
            if (CheckDisableState())
            {
                // Disable holder game object
                gameObject.SetActive(false);
            }
        }

        private void OnPurchaseComplete(BrickProductKeyType key)
        {
            if (!isPageActive) return;

            // Check if the purchased product type is equal to holder's product type
            if (productKey == key)
            {
                // Disable holder if it's an one time purchase (non-consumable) product 
                if (product.BrickProductType == BrickProductType.NonConsumable)
                {
                    // Disable holder game object
                    gameObject.SetActive(false);
                    Debug.Log("+++++++++++ purchased " + productKey);
                }
            }

            // Check if holder needs to be disabled
            if (CheckDisableState())
            {
                // Disable holder game object
                gameObject.SetActive(false);
            }
        }
    }
}
