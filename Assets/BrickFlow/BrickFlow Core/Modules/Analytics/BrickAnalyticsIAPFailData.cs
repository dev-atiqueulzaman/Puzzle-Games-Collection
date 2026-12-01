namespace BrickFlow
{
    public class BrickAnalyticsIAPFailData : BrickIAnalyticsEventData
    {
        public BrickIAPItem Item;
        public BrickFlow.BrickPurchaseFailureReason FailureReason;
    }
}
