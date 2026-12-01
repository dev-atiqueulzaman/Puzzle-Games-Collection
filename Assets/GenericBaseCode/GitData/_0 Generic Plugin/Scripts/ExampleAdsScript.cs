using UnityEngine;
using System.Collections;
public class ExampleAdsScript : MonoBehaviour
{
  

    //*123 call all ads related stuff same as like in this coroutine...
    public void adsDemoExample()
    {
        //AdsAdapter.showBanner();

        //yield return new WaitForSeconds(3);

        //AdsAdapter.hideBanner();

        //yield return new WaitForSeconds(1);

        //AdsAdapter.showInterstitial();

        //yield return new WaitForSeconds(10);

        AdsAdapter.showInterstitialWithDelayWithCloseEvent(() => {

            //add any code that you want to execute after interstitial is closed here...
            print("interstitial closed");
        });

        AdsAdapter.showRewardedVideo(() => {
            //*123 give your reward here...
            print("rewarded video reward given");
        });

        //*123 firebase log calling example...
        FirebaseManager.LogEvent("log event");
    }
}
