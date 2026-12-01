namespace BrickFlow
{
    public class BrickAnalyticsIAPData : BrickIAnalyticsEventData
    {
        public BrickIAPItem Item;

        public string Receipt;
        public float LocalizedPrice;
        public string StoreSpecificId;
        public string IsoCurrencyCode;
    }
}
