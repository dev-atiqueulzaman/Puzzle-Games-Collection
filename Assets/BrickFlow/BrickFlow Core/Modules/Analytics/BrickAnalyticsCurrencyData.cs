using System.Collections.Generic;

namespace BrickFlow
{
    public class BrickAnalyticsCurrencyData : BrickIAnalyticsEventData
    {
        public string Source;
        public Dictionary<BrickCurrencyType, int> CurrenciesDelta;
    }
}
