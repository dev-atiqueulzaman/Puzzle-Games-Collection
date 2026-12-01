using System.Threading.Tasks;

namespace BrickFlow
{
    public abstract class BrickIAPWrapper
    {
        public abstract Task Init(BrickIAPSettings settings);
        public abstract void RestorePurchases();
        public abstract void BuyProduct(BrickProductKeyType productKeyType);
        public abstract BrickProductData GetProductData(BrickProductKeyType productKeyType);
        public abstract bool IsSubscribed(BrickProductKeyType productKeyType);
        public abstract bool IsPurchased(string id);
    }
}