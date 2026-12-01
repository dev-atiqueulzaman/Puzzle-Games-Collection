using UnityEngine;

namespace BrickFlow
{
    public sealed class BrickCurrencyRewardsHolder : BrickRewardsHolder
    {
        [BrickGroup("Settings"), BrickUniqueID]
        [SerializeField] string rewardID;

        [BrickGroup("Settings")]
        [SerializeField] BrickUICurrencyButton currencyButton;

        [BrickGroup("Settings")]
        [SerializeField] BrickCurrencyAmount price;

        [BrickGroup("Settings"), Space]
        [SerializeField] bool disableAfterPurchase;

        private BrickSimpleBoolSave save;

        private void Start()
        {
            InitializeComponents();

            save = BrickSaveController.GetSaveObject<BrickSimpleBoolSave>($"CurrencyProduct_{rewardID}");

            if(disableAfterPurchase && save.Value)
            {
                // Disable offer game object
                gameObject.SetActive(false);

                return;
            }

            currencyButton.Init(price.Amount, price.BrickCurrencyType);
            currencyButton.Purchased += OnPurchased;
        }

        private void OnPurchased()
        {
            rewardSet.ApplyReward();

            save.Value = true;

            if(disableAfterPurchase)
            {
                // Disable holder game object
                gameObject.SetActive(false);
            }

            BrickSaveController.MarkAsSaveIsRequired();
        }
    }
}
