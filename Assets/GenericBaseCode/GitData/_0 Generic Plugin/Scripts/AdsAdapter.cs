// Assets/_0 Generic Plugin/Scripts/AdsAdapter.cs
//using CarStunts3D.Systems;
using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
//using UnityEngine.UI;

public enum AdsProvider
{
    Auto,      // Use build flags first, then Inspector, then runtime override.
    AdMob,
    CAS
}

public class AdsAdapter : MonoBehaviour
{
    public CountdownController adsLoadingPanel;
    public GameObject adFailedToShowPanel, bannerBg;
    public GameObject adBg;
    public static IAdsManager Instance { get; private set; }
    public static AdsAdapter _self;  //runner instance
    [Header("Provider Selection")]
    [Tooltip("Auto will choose by build flags (USE_ADMOB/USE_CAS), then Inspector, then runtime override key.")]
    public AdsProvider provider = AdsProvider.Auto;

    [Tooltip("Optional: read PlayerPrefs/remote key (\"admob\"/\"cas\"). If non-empty, it overrides Auto/Inspector.")]
    public string runtimeOverrideKey = "ads_provider";

    [Header("Managers (assign in Inspector or keep as children)")]
    public AdMobAdsManager admobManager;          // from your package
#if CAS_AVAILABLE
    public CasAdsManager casManager;              // the new CAS manager
#endif

    [Header("Auto Create If Missing")]
    public bool createIfMissing = true;           // try to find/add at runtime
    public bool testMode = false;
    public bool enableLogs = true;                // enable debug logs
    public int interstitialsCount = 0;
    public bool canShowinterestitialOrRewarded = true;

    public static bool _remove_ads = false;
    public static bool canShowAppOpen = true;

    /// <summary>
    /// True when the player has an active subscription (weekly/monthly/yearly).
    /// Suppresses all ad types exactly like _remove_ads does.
    /// Set via InAppManager after every purchase / restore / validation check.
    /// </summary>
    public static bool isSubscribed = false;

    // Convenience: ads should be hidden whenever either flag is set
    private static bool AdsDisabled => _remove_ads || isSubscribed || NoAdsPass.Active;

    // Interstitial pacing: none for the first few chances, then at most one per interval
    private const int FreeInterstitialChances = 3;
    private const float InterstitialInterval = 90f;
    private static float lastFullScreenAd = -InterstitialInterval;

    private static bool InterstitialAllowed()
    {
        int chances = PlayerPrefs.GetInt("ads_free_chances", 0);
        if (chances < FreeInterstitialChances)
        {
            PlayerPrefs.SetInt("ads_free_chances", chances + 1);
            return false;
        }
        return Time.realtimeSinceStartup - lastFullScreenAd >= InterstitialInterval;
    }

    private static void MarkFullScreenAd() => lastFullScreenAd = Time.realtimeSinceStartup;

    public static bool isAppOpenReady()
    {
        return !AdsDisabled && Instance != null && Instance.IsAppOpenReady();
    }

    private void Awake()
    {
        _remove_ads = Prefs.RemoveAds;
        _self = this;
        if (_self != null && _self != this) { Destroy(gameObject); return; }

        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
        UnityEngine.Debug.unityLogger.logEnabled = enableLogs;
        if (testMode)
        {
            admobManager.bannerHandler._adUnitId = "ca-app-pub-3940256099942544/6300978111";
            admobManager.interstitialHandler._adUnitId = "ca-app-pub-3940256099942544/1033173712";
            admobManager.appOpenAdHandler.adUnitId = "ca-app-pub-3940256099942544/9257395921";
            admobManager.rewardedHandler._adUnitId = "ca-app-pub-3940256099942544/5224354917";
            //admobManager.nativeAdHandler._adUnitId = "ca-app-pub-3940256099942544/2247696110";
        }

        // Resolve selection
        var selected = ResolveProvider();

        // Find or create backing managers
        EnsureManagers();

        // Activate selected manager and set Instance
        SwitchTo(selected);

        // Initialize selected SDK
        Instance?.Initialize();
        if (AdsDisabled)
        {
            hideBanner();
        }
        else
        {
            showBanner();
        }
    }

    private AdsProvider ResolveProvider()
    {
        // 1) Runtime override via PlayerPrefs/remote config
        if (!string.IsNullOrEmpty(runtimeOverrideKey))
        {
            var v = GetRuntimeOverrideValue(runtimeOverrideKey);
            if (!string.IsNullOrEmpty(v))
            {
                if (v.Equals("admob", StringComparison.OrdinalIgnoreCase))
                    return AdsProvider.AdMob;
                if (v.Equals("cas", StringComparison.OrdinalIgnoreCase))
                    return AdsProvider.CAS;
            }
        }

        // 2) Build flags
#if USE_ADMOB
        return AdsProvider.AdMob;
#elif USE_CAS
        return AdsProvider.CAS;
#endif

        // 3) Inspector choice (or fallback)
        if (provider != AdsProvider.Auto)
            return provider;

        // 4) Fallback preference: try CAS then AdMob (change order if you prefer)
#if CAS_AVAILABLE
        return AdsProvider.CAS;
#else
        return AdsProvider.AdMob;
#endif
    }

    private string GetRuntimeOverrideValue(string key)
    {
        // First try PlayerPrefs
        if (PlayerPrefs.HasKey(key))
            return PlayerPrefs.GetString(key, string.Empty);

        // Plug your remote-config fetch here if desired.
        return null;
    }

    private void EnsureManagers()
    {
        // Find existing in scene/children if not assigned
        if (admobManager == null)
            admobManager = GetComponentInChildren<AdMobAdsManager>(true);

#if CAS_AVAILABLE
        if (casManager == null)
            casManager = GetComponentInChildren<CasAdsManager>(true);
#endif

        if (!createIfMissing) return;

        // Create if still missing
        if (admobManager == null)
        {
            var go = new GameObject("AdMobAdsManager");
            go.transform.SetParent(transform, false);
            admobManager = go.AddComponent<AdMobAdsManager>();
        }

#if CAS_AVAILABLE
        if (casManager == null)
        {
            var go = new GameObject("CasAdsManager");
            go.transform.SetParent(transform, false);
            casManager = go.AddComponent<CasAdsManager>();
        }
#endif
    }

    private void SwitchTo(AdsProvider selected)
    {
        // Enable only the chosen manager
        if (admobManager != null) admobManager.gameObject.SetActive(false);
#if CAS_AVAILABLE
        if (casManager != null) casManager.gameObject.SetActive(false);
#endif

        switch (selected)
        {
            case AdsProvider.AdMob:
                if (admobManager == null)
                {
                    Debug.LogError("[AdsAdapter] AdMob selected but AdMobAdsManager missing.");
                    return;
                }
                admobManager.gameObject.SetActive(true);
                Instance = admobManager as IAdsManager;
                Debug.Log("[AdsAdapter] Using AdMob");
                break;

            case AdsProvider.CAS:
#if CAS_AVAILABLE
                if (casManager == null)
                {
                    Debug.LogError("[AdsAdapter] CAS selected but CasAdsManager missing.");
                    return;
                }
                casManager.gameObject.SetActive(true);
                Instance = casManager as IAdsManager;
                Debug.Log("[AdsAdapter] Using CAS");
                break;
#else
                Debug.LogError("[AdsAdapter] CAS selected but CAS_AVAILABLE define or SDK is missing.");
                break;
#endif

            default:
                Debug.LogError("[AdsAdapter] Provider resolution failed.");
                break;
        }
    }

    // ------------------ Static facade (keeps your current API) ------------------
    public static void loadBanner()
    {
        Instance?.LoadBanner();
    }

    public static void showBanner()
    {
        if (AdsDisabled || !ConsentController.CanRequestAds)
            return;
        Instance?.ShowBanner();
    }

    public static void hideBanner()
    {
        _self.bannerBg.SetActive(false);
        Instance?.HideBanner();
    }

    public static void loadInterstitial()
    {
        if (AdsDisabled)
            return;
        Instance?.LoadInterstitial();

    }

    public static bool isInterstitialReady()
    {

        return Instance != null && Instance.IsInterstitialReady() && !AdsDisabled;
    }

    public static void showInterstitial()
    {
        if (AdsDisabled || !isInterstitialReady() || !InterstitialAllowed())
            return;
        MarkFullScreenAd();
        hideBanner();
        Instance?.ShowInterstitial();
    }

    //static void showInterstitialWithPostCloseEvent(Action postCloseEvent=null)
    //{
    //    if (_remove_ads)
    //        return;

    //    Instance?.ShowInterstitialWithPostCloseEvent(postCloseEvent);
    //}

    public static void loadRewardedVideo()
    {
        Instance?.LoadRewarded();
    }

    public static bool isRewardedReady()
    {
        return Instance != null && Instance.IsRewardedReady();
    }

    public static void showRewardedVideo(Action processReward = null)
    {

        if (Instance != null && Instance.IsRewardedReady())
        {
            MarkFullScreenAd();
            hideBanner();
            Instance?.ShowRewarded(() => UnityMainThreadDispatcher.Enqueue(processReward));
        }
        else
        {
            loadRewardedVideo();
            _self.StartCoroutine(_self.adFailedToShow());
        }
    }

    public static void loadAppOpen()
    {
        if (AdsDisabled)
            return;
        Instance?.LoadAppOpen();
    }

    public static void showAppOpen()
    {
        if (AdsDisabled || !canShowAppOpen)
            return;
        if (Instance != null && Instance.IsAppOpenReady())
        {
            hideBanner();
            Instance.ShowAppOpen();
        }
    }

    //public static void loadNativeAd()
    //{
    //    if(AdsDisabled)
    //        return;
    //    Instance?.LoadNativeAd();
    //}

    //public static void showNativeAd()
    //{
    //    if (AdsDisabled)
    //        return;
    //    Instance?.ShowNativeAd();
    //}

    //public static void hideNativeAd()
    //{
    //    Instance?.HideNativeAd();
    //}

    public static void showAppOpenWithDelay(Action closeEvent = null, bool isInSplash = false)
    {
        if (AdsDisabled || !canShowAppOpen)
            return;
        if (Instance != null && Instance.IsAppOpenReady() && !AdsDisabled)
        {
            closeEvent += () =>
            {
                Debug.Log("interstitial close event invoked after delay");
                _self.adsLoadingPanel.HideCountDownPanel();
            };
            if (!isInSplash)
            {
                _self.adsLoadingPanel.panel.SetActive(true);
                _self.adsLoadingPanel.Begin(3, () => Instance.ShowAppOpenWithPostCloseEvent(closeEvent));
            }
            else
            {
                Instance.ShowAppOpenWithPostCloseEvent(closeEvent);
            }
            AdSafetyManager.Instance.PrepareForAdLoad();
        }
        else
        {
            if (!_self.admobManager.justLoadOnDemand)
            {
                closeEvent?.Invoke();
            }
            else
            {
                if (Instance != null && !AdsDisabled && HasInternet() && !isInSplash)
                {
                    _self._loadAndShowRoutine = _self.StartCoroutine(_self.loadAndShowAppOpenAd(closeEvent));
                    _self.adsLoadingPanel.Begin(_self.stopLoadAndShowRoutine);
                    AdSafetyManager.Instance.PrepareForAdLoad();

                }
                else
                {
                    closeEvent?.Invoke();
                }
            }
        }

    }

    //public static void showInterstitialWithDelay()
    //{
    //    if (_remove_ads)
    //        return;
    //    if (Instance != null && Instance.IsInterstitialReady())
    //    {

    //        _self.adsLoadingPanel.Begin(showInterstitial);
    //    }


    //}
    public static void showInterstitialWithDelayWithCloseEvent(Action closeEvent = null, bool SceneWillChange = false)
    {
        if (_self == null || AdsDisabled)
        {
            closeEvent?.Invoke();
            return;
        }

        if (!_self.canShowinterestitialOrRewarded)
        {
            closeEvent?.Invoke();
            return;
        }

        if (!InterstitialAllowed())
        {
            closeEvent?.Invoke();
            return;
        }

        if (Instance != null && Instance.IsInterstitialReady() && !AdsDisabled)
        {
            MarkFullScreenAd();
            closeEvent += () =>
            {
                Debug.Log("interstitial close event invoked after delay");
                _self.adsLoadingPanel.StopAndHide();
            };
            canShowAppOpen = false;
            _self.adsLoadingPanel.Begin(3, () => Instance.ShowInterstitialWithPostCloseEvent(closeEvent));
            AdSafetyManager.Instance.PrepareForAdLoad(SceneWillChange);
        }
        else
        {
            if (!_self.admobManager.justLoadOnDemand)
            {
                loadInterstitial();
                closeEvent?.Invoke();
            }
            else
            {
                if (Instance != null && !AdsDisabled && HasInternet())
                {
                    canShowAppOpen = false;
                    Action backupOfCloseEvent = closeEvent;
                    closeEvent += _self.stopLoadAndShowRoutine;
                    _self.adsLoadingPanel.Begin(closeEvent);
                    _self._loadAndShowRoutine = _self.StartCoroutine(_self.loadAndShowInterstitial(backupOfCloseEvent));
                    AdSafetyManager.Instance.PrepareForAdLoad(SceneWillChange);

                }
                else
                {
                    closeEvent?.Invoke();
                }
            }
        }

    }


    public void showInterstitialForButton()
    {
        showInterstitialWithDelayWithCloseEvent(() => { Debug.Log("post close event interstitial from button..."); });
    }
    private void stopLoadAndShowRoutine()
    {
        if (_loadAndShowRoutine != null) StopCoroutine(_loadAndShowRoutine);
        _loadAndShowRoutine = null;
    }
    private Coroutine _loadAndShowRoutine = null;
    public IEnumerator loadAndShowInterstitial(Action closeEvent = null)
    {

        loadInterstitial();
        while (!isInterstitialReady())
        {
            yield return null;
        }

        Debug.Log("***********interstitial loaded in load and show interstitial coroutine.......");
        _self.adsLoadingPanel.StopCountDownCountDown();
        closeEvent += () =>
        {
            Debug.Log("***************interstitial close event invoked in load and show int coroutine...");
            _self.adsLoadingPanel.HideCountDownPanel();
        };

        //_self.adsLoadingPanel.StopAndHide();
        Instance.ShowInterstitialWithPostCloseEvent(closeEvent);
        _loadAndShowRoutine = null;
    }

    public IEnumerator loadAndShowAppOpenAd(Action closeEvent = null)
    {
        yield return new WaitForSecondsRealtime(0.5f);
        loadAppOpen();
        while (!Instance.IsAppOpenReady())
        {
            yield return null;
        }

        _self.adsLoadingPanel.StopCountDownCountDown();
        closeEvent += () =>
        {
            Debug.Log("AppOpenAd close event invoked in load and show AppOpen coroutine...");
            _self.adsLoadingPanel.HideCountDownPanel();
        };

        Instance.ShowAppOpenWithPostCloseEvent(closeEvent);
        _loadAndShowRoutine = null;
    }

    public IEnumerator loadAndShowRewarded(Action processReward = null)
    {

        loadRewardedVideo();
        while (!isRewardedReady())
        {
            yield return null;
        }

        _self.adsLoadingPanel.StopCountDownCountDown();
        processReward += () =>
        {
            Debug.Log("rewarded close event invoked in load and show int coroutine...");
            _self.adsLoadingPanel.HideCountDownPanel();
        };
        showRewardedVideo(() => processReward());
        //_self.adsLoadingPanel.StopAndHide();
        _loadAndShowRoutine = null;
    }


    public static bool HasInternet()
    {
        return Application.internetReachability != NetworkReachability.NotReachable;
    }
    public static void showRewardedVideoWithDelay(Action processReward = null)
    {
        if (_self == null || !_self.canShowinterestitialOrRewarded)
        {
            return;
        }

        if (Instance != null && Instance.IsRewardedReady())
        {
            canShowAppOpen = false;
            _self.adsLoadingPanel.Begin(3, () => showRewardedVideo(() => processReward()));
            AdSafetyManager.Instance.PrepareForAdLoad();
        }
        else
        {
            if (!_self.admobManager.justLoadOnDemand)
            {
                loadRewardedVideo();
                _self.StartCoroutine(_self.adFailedToShow());
            }
            else
            {
                if (Instance != null && HasInternet())
                {
                    canShowAppOpen = false;
                    _self._loadAndShowRoutine = _self.StartCoroutine(_self.loadAndShowRewarded(processReward));
                    _self.adsLoadingPanel.Begin(_self.stopLoadAndShowRoutine);
                    AdSafetyManager.Instance.PrepareForAdLoad();
                }
                else
                {
                    _self.StartCoroutine(_self.adFailedToShow());
                }
            }
        }
        /*
         else
        {
            if (!_self.admobManager.justLoadOnDemand)
            {
                closeEvent?.Invoke();
            }
            else
            {
                if (Instance != null && !_remove_ads && HasInternet())
                {
                    _self._loadAndShowRoutine = _self.StartCoroutine(_self.loadAndShowInterstitial(closeEvent));
                    _self.adsLoadingPanel.Begin(_self.stopLoadAndShowRoutine);

                }
                else
                {
                    closeEvent?.Invoke();
                }
            }
        }*/
    }


    public static void showAppOpenWithDelayForButton()
    {
        showAppOpenWithDelay();
    }

    public static void showRewardedVideoTestForButton()
    {
        showRewardedVideoWithDelay(() => { print("rewarded"); });
    }
    //public IEnumerator showAppOpenWithDelayCoroutine()
    //{
    //    adsLoadingPanel.SetActive(true);
    //    SelfCountdownAndHide sch=adsLoadingPanel.GetComponent<SelfCountdownAndHide>();
    //    if (sch != null)
    //    {
    //        yield return new WaitForSecondsRealtime(sch.defaultSeconds-3);
    //    }
    //    else
    //    {
    //        yield return new WaitForSecondsRealtime(3);
    //    }

    //    showAppOpen();
    //    yield return new WaitForSecondsRealtime(3);
    //    adsLoadingPanel.SetActive(false);

    //}

    public IEnumerator adFailedToShow()
    {
        adFailedToShowPanel.SetActive(true);
        yield return new WaitForSecondsRealtime(3);
        adFailedToShowPanel.SetActive(false);
    }

    public IEnumerator EnableAppOpenAfterDelay()
    {
        yield return new WaitForSecondsRealtime(2f);
        canShowAppOpen = true;
    }

    public IEnumerator EnableInterestitialAndRewardedAfterDelay()
    {
        yield return new WaitForSecondsRealtime(2f);
        canShowinterestitialOrRewarded = true;
    }
}
