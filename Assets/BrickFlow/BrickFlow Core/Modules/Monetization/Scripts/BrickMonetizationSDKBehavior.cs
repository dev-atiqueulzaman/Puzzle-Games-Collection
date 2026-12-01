using UnityEngine;

namespace BrickFlow
{
    public sealed class BrickMonetizationSDKBehavior : BrickSDKBehavior
    {
        [SerializeField] BrickMonetizationSettings settings;

        public override void OnUserConsentReceived()
        {
            BrickMonetization.Init(settings);

            //AdsManager.Init(settings);
            //BrickIAPManager.Init(settings); // IAP not used in this build
        }
    }
}
