using UnityEngine;
using GoogleMobileAds.Api;
using System;

public class NativeAdHandler : NativeAdController
{
    private void Start()
    {
        // Correct — wait for load to complete
        OnAdLoaded += HandleAdLoaded; // named method, not lambda
        Invoke(nameof(LoadNativeOverlayAd), 10);
    }
}
