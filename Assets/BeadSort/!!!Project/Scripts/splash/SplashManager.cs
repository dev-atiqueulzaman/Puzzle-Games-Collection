using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class SplashManager : MonoBehaviour
{
    public Slider slider;
    private int value = 15;

    private void Awake()
    {
        AudioListener.pause = true;
    }

    private void Start()
    {
        if (PlayerPrefs.GetInt("RemoveAds") == 1)
        {
            value = 4;
        }

        slider.DOValue(1, value).OnComplete(() =>
        {
            //   AdsManager.Instance.HideBanner();
            //   AdsManager.Instance.ShowAppOpenAd();
            Debug.LogError("HideBannerHere");
            Debug.LogError("ShowAppOpenHere");
            Invoke(nameof(Loadscene), 0.3f);
        });
    }

    public void Loadscene()
    {
       // FireBaseAnalytics.instance.CustomEvent("Splash");
        DOTween.KillAll();
        SceneManager.LoadScene(1);
    }
}