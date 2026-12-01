using System;
using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    [BrickStaticUnload]
    public static class BrickAnalyticsController
    {
        public static event AnalyticsEventCallback EventFired;

        public static void OnCurrencySource(string source, Dictionary<BrickCurrencyType, int> currenciesDelta)
        {
            BrickAnalyticsCurrencyData analyticsCurrencyData = new BrickAnalyticsCurrencyData();
            analyticsCurrencyData.Source = source;
            analyticsCurrencyData.CurrenciesDelta = currenciesDelta;

            TrackEvent(BrickAnalyticsEventType.CurrencySource, analyticsCurrencyData);
        }

        public static void OnCurrencySink(string sink, Dictionary<BrickCurrencyType, int> currenciesDelta)
        {
            BrickAnalyticsCurrencyData analyticsCurrencyData = new BrickAnalyticsCurrencyData();
            analyticsCurrencyData.Source = sink;
            analyticsCurrencyData.CurrenciesDelta = currenciesDelta;

            TrackEvent(BrickAnalyticsEventType.CurrencySink, analyticsCurrencyData);
        }

        public static void OnIAPClicked(BrickIAPItem item)
        {
            BrickAnalyticsIAPData analyticsData = new BrickAnalyticsIAPData();
            analyticsData.Item = item;

            TrackEvent(BrickAnalyticsEventType.IAPClicked, analyticsData);
        }

        public static void OnRVClicked(string source)
        {
            BrickAnalyticsRVData analyticsData = new BrickAnalyticsRVData();
            analyticsData.Source = source;

            TrackEvent(BrickAnalyticsEventType.RVClicked, analyticsData);
        }

        public static void OnInterstitialDisplayed(string source)
        {
            BrickAnalyticsIntData analyticsData = new BrickAnalyticsIntData();
            analyticsData.Source = source;

            TrackEvent(BrickAnalyticsEventType.InterstitialDisplayed, analyticsData);
        }

#if MODULE_IAP
        public static void OnIAPPurchased(BrickAnalyticsIAPData analyticsIAPData)
        {
            TrackEvent(BrickAnalyticsEventType.IAPPurchased, analyticsIAPData);
        }

        public static void OnIAPFailed(BrickIAPItem item, BrickFlow.BrickPurchaseFailureReason failureReason)
        {
            BrickAnalyticsIAPFailData analyticsData = new BrickAnalyticsIAPFailData();
            analyticsData.Item = item;
            analyticsData.FailureReason = failureReason;

            TrackEvent(BrickAnalyticsEventType.IAPFailed, analyticsData);
        }
#endif

        public static void TrackEvent(BrickAnalyticsEventType analyticsEventType, BrickIAnalyticsEventData eventData = null)
        {
#if DEBUG_LOGS
            Debug.Log(string.Format("[Analytics]: Event <b>\"{0}\"</b> fired.", analyticsEventType));

#endif

            EventFired?.Invoke(analyticsEventType, eventData);
        }

        private static void UnloadStatic()
        {
            EventFired = null;
        }

        public delegate void AnalyticsEventCallback(BrickAnalyticsEventType type, BrickIAnalyticsEventData analyticsEventData);
    }
}
