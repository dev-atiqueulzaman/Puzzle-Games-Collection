using UnityEngine;
//#if USE_ADMOB
using GoogleMobileAds.Api;
using System.Diagnostics;
//#endif
public class AdMobAdsManager : MonoBehaviour, IAdsManager
{
    public bool justLoadOnDemand = false;
    public BannerAdHandler bannerHandler;
    public InterstitialAdHandler interstitialHandler;
    public RewardedAdHandler rewardedHandler;
    public AppOpenAdHandler appOpenAdHandler;
    //public NativeAdHandler nativeAdHandler;
    private void Awake()
    {
        if (bannerHandler == null)
        {
            bannerHandler = GetComponentInChildren<BannerAdHandler>();
        }
        if (interstitialHandler == null)
        {
            interstitialHandler = GetComponentInChildren<InterstitialAdHandler>();
        }
        if (rewardedHandler == null)
        {
            rewardedHandler = GetComponentInChildren<RewardedAdHandler>();
        }
        //if(nativeAdHandler == null)
        //{
        //    nativeAdHandler = GetComponentInChildren<NativeAdHandler>();
        //}

        interstitialHandler.justLoadOnDemand = justLoadOnDemand;  //*123 to control loading/not loading another ad on interstitial ad close event...
        rewardedHandler.justLoadOnDemand = justLoadOnDemand;  //*123 to control loading/not loading another ad on rewarded ad close event...
        appOpenAdHandler.justLoadOnDemand = justLoadOnDemand;  //*123 to control loading/not loading another ad on appopen ad close event...
        //nativeAdHandler.justLoadOnDemand = justLoadOnDemand;
    }

    public void Initialize()
    {

//#if USE_ADMOB
        // No ad requests until the consent flow allows them
        if (!ConsentController.CanRequestAds) return;

        MobileAds.Initialize(initStatus => {

            if (!AdsAdapter._remove_ads && !NoAdsPass.Active)
            {
                bannerHandler.LoadAd();
            }
            // Preload so ads are ready when the player reaches them
            UnityMainThreadDispatcher.Enqueue(() =>
            {
                if (!justLoadOnDemand)
                {
                    rewardedHandler.LoadAd();
                    if (!AdsAdapter._remove_ads)
                    {
                        interstitialHandler.LoadAd();
                        appOpenAdHandler.LoadAd();
                    }
                }
            });
            //LoadInterstitial();
            //interstitialHandler.LoadAd();
            //rewardedHandler.LoadAd();
            //appOpenAdHandler.LoadAd();


        });
//#endif

       
    }


    public void ShowInterstitialWithPostCloseEvent(System.Action postCloseEvent = null)
    {
        if (Prefs.RemoveAds)
            return;
        if (IsInterstitialReady())
        {
            //interstitialHandler._interstitialAd.OnAdFullScreenContentClosed+=postCloseEvent;
            interstitialHandler._interstitialAd.OnAdFullScreenContentClosed+=()=>UnityMainThreadDispatcher.Enqueue(postCloseEvent);
            ShowInterstitial();

            //*123 CAS.AI code...
            //interstitialAdObject.OnAdClosed.RemoveAllListeners();
            //if (postCloseEvent != null)
            //{
            //    interstitialAdObject.OnAdClosed.AddListener(postCloseEvent.Invoke);
            //}
            //interstitialAdObject.Present();
        }
    }


    public void ShowAppOpenWithPostCloseEvent(System.Action postCloseEvent = null)
    {
        if (IsAppOpenReady())
        {
            var ad = appOpenAdHandler._appOpenAd;
    if (ad == null) return;

    //System.Action onClosed = null;
    //onClosed = () =>
    //{
    //    try { postCloseEvent?.Invoke(); } catch {}
    //    // Unsubscribe our one-shot delegate
    //    ad.OnAdFullScreenContentClosed -= onClosed;
    //};
            postCloseEvent += () =>  ShowBanner();
    //ad.OnAdFullScreenContentClosed += postCloseEvent;
    ad.OnAdFullScreenContentClosed += ()=>UnityMainThreadDispatcher.Enqueue(postCloseEvent);

            HideBanner();
            ShowAppOpen();
        }
    }

    public void LoadBanner() => bannerHandler.LoadAd();
    public void ShowBanner() => bannerHandler.ShowAd();
    public void HideBanner() => bannerHandler.HideAd();

    public void LoadInterstitial() => interstitialHandler.LoadAd();
    
    public bool IsInterstitialReady() => interstitialHandler.IsReady();
    public void ShowInterstitial() => interstitialHandler.ShowAd();

    public void LoadRewarded() => rewardedHandler.LoadAd();
    public bool IsRewardedReady() => rewardedHandler.IsReady();
    public bool IsAppOpenReady() => appOpenAdHandler.IsReady();
    public void ShowRewarded(System.Action onAdResult = null) => rewardedHandler.ShowAd(onAdResult);

    //public void LoadNativeAd() => nativeAdHandler.LoadNativeOverlayAd();
    //public void ShowNativeAd() => nativeAdHandler.ShowNativeOverlayAd();
    //public void HideNativeAd() => nativeAdHandler.HideNativeOverlayAd();


    public void LoadAppOpen()
    {
        if (Prefs.RemoveAds)
            return;


        appOpenAdHandler.LoadAd();
        

    }

  
    public void ShowAppOpen()
    {
        if (Prefs.RemoveAds)
            return;

        if (IsAppOpenReady())
        {
            appOpenAdHandler.ShowAd();
        }
        //throw new NotImplementedException();
        //if (IsAppOpenReady())
        //{
        //    appOpenAdObject.Show();
        //}
    }
}