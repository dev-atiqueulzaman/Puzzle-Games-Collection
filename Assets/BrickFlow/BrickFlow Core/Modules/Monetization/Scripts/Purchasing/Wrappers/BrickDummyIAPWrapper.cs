using System.Threading.Tasks;
using UnityEngine;

namespace BrickFlow
{
    public class BrickDummyIAPWrapper : BrickIAPWrapper
    {
        public override async Task Init(BrickIAPSettings settings)
        {
            await Task.Run(() =>
            {
                if (BrickMonetization.BrickVerboseLogging)
                    Debug.LogWarning("[IAP Manager]: Dummy mode is activated. Configure the module before uploading the game to stores!");

                BrickIAPManager.OnModuleInitialized();
            });
        }

        public override void BuyProduct(BrickProductKeyType productKeyType)
        {
            if (!BrickIAPManager.IsInitialized)
            {
                BrickSystemMessage.ShowMessage("Network error. Please try again later");

                return;
            }

            BrickIAPItem item = BrickIAPManager.GetIAPItem(productKeyType);

            BrickSystemMessage.ShowLoadingPanel();
            BrickSystemMessage.ChangeLoadingMessage("Payment in progress...");

            Tween.DelayedCall(1.0f, () =>
            {
                if (BrickMonetization.BrickVerboseLogging)
                    Debug.Log(string.Format("[BrickIAPManager]: Purchasing - {0} is completed!", productKeyType));

                BrickIAPManager.OnPurchaseCompleted(item);

                BrickSystemMessage.ChangeLoadingMessage("Payment complete!");
                BrickSystemMessage.HideLoadingPanel();
            }, unscaledTime: true);
        }

        public override BrickProductData GetProductData(BrickProductKeyType productKeyType)
        {
            BrickIAPItem iapItem = BrickIAPManager.GetIAPItem(productKeyType);
            if(iapItem != null)
            {
                return new BrickProductData(iapItem.BrickProductType);
            }

            return null;
        }

        public override bool IsSubscribed(BrickProductKeyType productKeyType)
        {
            return false;
        }

        public override bool IsPurchased(string id)
        {
            return false;
        }

        public override void RestorePurchases()
        {
            // DO NOTHING
        }
    }
}