using System;
using UnityEngine;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;

public class NativeAdController : MonoBehaviour
{
    public bool justLoadOnDemand = false;
    /// <summary>
    /// UI element activated when an ad is ready to show.
    /// </summary>
    //public GameObject AdLoadedStatus;

    public string _adUnitId = ""; // set in inspector or by code before calling Initialize().
    private NativeOverlayAd nativeOverlayAd;
    [SerializeField] private AdPosition overlayPosition = AdPosition.Top;
    [SerializeField] private string templateId = NativeTemplateId.Small;
    private bool isRendered = false;
    private bool isAdLoaded = false;
    public event Action OnAdLoaded;


    #region Native Ad Portion

    public void LoadNativeOverlayAd()
    {
        if (string.IsNullOrWhiteSpace(_adUnitId))
        {
            Debug.Log("NativeOverlay: nativeOverlayAdUnitId is EMPTY");
            return;
        }

        Debug.Log("NativeOverlay: load requested");

        isAdLoaded = false;   // reset on new load
        isRendered = false;   // reset on new load
        nativeOverlayAd?.Destroy();
        nativeOverlayAd = null;
        var adRequest = new AdRequest();
        //var options = new NativeAdOptions();
        var options = new NativeAdOptions
        {
            AdChoicesPlacement = AdChoicesPlacement.TopRightCorner,
            MediaAspectRatio = MediaAspectRatio.Unknown,
        };

        NativeOverlayAd.Load(_adUnitId, adRequest, options,
         (NativeOverlayAd ad, LoadAdError error) =>
         {
             Debug.Log("NativeOverlay: callback received");

             if (error != null)
             {
                 Debug.Log("NativeOverlay: failed " + error);
                 nativeOverlayAd = null;
                 return;
             }

             nativeOverlayAd = ad;
             // dispatch to main thread
             MobileAdsEventExecutor.ExecuteInUpdate(() =>
             {
                 isAdLoaded = true;
                 OnAdLoaded?.Invoke();
             });
             nativeOverlayAd.OnAdClicked += () =>
             {
                 Debug.Log("NativeOverlay: ad clicked");
             };
             nativeOverlayAd.OnAdFullScreenContentClosed += () =>
             {
                 Debug.Log("NativeOverlay: ad closed");
             };
             nativeOverlayAd.OnAdFullScreenContentOpened += () =>
             {
                 Debug.Log("NativeOverlay: ad opened");
             };
             nativeOverlayAd.OnAdImpressionRecorded += () =>
             {
                 Debug.Log("NativeOverlay: ad impression recorded");
             };
             nativeOverlayAd.OnAdPaid += (adValue) =>
             {
                 Debug.Log("NativeOverlay: ad paid event");
             };
             Debug.Log("NativeOverlay: loaded");

         });
    }

    public void HandleAdLoaded()
    {
            ShowNativeOverlayAd();
    }
    public void ShowNativeOverlayAd()
    {
        if (AdsAdapter._remove_ads)
            return;
        if (nativeOverlayAd == null || !isAdLoaded)
        {
            Debug.LogWarning("NativeOverlay: not ready yet!");
            return;
        }
        //var style = new NativeTemplateStyle();
        //style.TemplateId = templateId;
        if (!isRendered)  // only render once
        {
            var style = new NativeTemplateStyle
            {
                TemplateId = templateId,
                MainBackgroundColor = Color.white,
                PrimaryText = new NativeTemplateTextStyle
                {
                    TextColor = Color.black,
                    FontSize = 14,
                },
                SecondaryText = new NativeTemplateTextStyle
                {
                    TextColor = Color.gray,
                    FontSize = 11,
                },
                TertiaryText = new NativeTemplateTextStyle
                {
                    TextColor = Color.gray,
                    FontSize = 11,
                },
                CallToActionText = new NativeTemplateTextStyle
                {
                    BackgroundColor = Color.blue,
                    TextColor = Color.white,
                    FontSize = 12,
                }
            };
            //nativeOverlayAd.RenderTemplate(style, overlayPosition);
            // With this — fixed size prevents blank expansion:
            nativeOverlayAd.RenderTemplate(style/*, new AdSize(320, 80)*/, overlayPosition);
            isRendered = true;
        }
        else
        {
            nativeOverlayAd.Show(); // just show if already rendered
        }
        Debug.Log("NativeOverlay: shown");
    }

    public void HideNativeOverlayAd()
    {
        try
        {
            if (nativeOverlayAd != null)
            {
                nativeOverlayAd?.Hide();
                Debug.Log("NativeOverlay: hidden");
            }
        }
        catch (System.Exception ex)
        {
            Debug.Log("Error hiding native overlay ad: " + ex.Message);
        }
    }

    public void DestroyNativeOverlayAd()
    {
        if (nativeOverlayAd != null)
        {
            nativeOverlayAd.Destroy();
            nativeOverlayAd = null;
            isAdLoaded = false;  // reset
            isRendered = false;  // reset
            Debug.Log("NativeOverlay: destroyed");
        }
    }

    private void OnDestroy()
    {
        OnAdLoaded -= HandleAdLoaded; // clean unsubscribe
        DestroyNativeOverlayAd();
    }
    #endregion

}
