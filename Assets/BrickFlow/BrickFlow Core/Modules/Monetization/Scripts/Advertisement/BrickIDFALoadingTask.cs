using UnityEngine;

#if UNITY_IOS && MODULE_IDFA
using Unity.Advertisement.IosSupport;
#endif

namespace BrickFlow
{
    public sealed class BrickIDFALoadingTask : BrickLoadingTask
    {
        private BrickTweenCase checkTweenCase;
        private BrickSDKInitializer initializer;

        public BrickIDFALoadingTask(BrickSDKInitializer initializer) : base()
        {
            this.initializer = initializer;
        }

        public override void OnTaskActivated()
        {
#if UNITY_IOS && MODULE_IDFA && !UNITY_EDITOR
            if (AdsManager.IsIDFADetermined())
            {
                CompleteTask(CompleteStatus.Completed);
            }

            if (BrickMonetization.BrickVerboseLogging)
                Debug.Log("[Ads Manager]: Requesting IDFA..");

            ATTrackingStatusBinding.RequestAuthorizationTracking();

            CheckStatus();
#else
            CompleteTask(CompleteStatus.Skipped);
#endif
        }

        private void CheckStatus()
        {
#if UNITY_IOS && MODULE_IDFA && !UNITY_EDITOR
            checkTweenCase.KillActive();

            ATTrackingStatusBinding.BrickAuthorizationTrackingStatus status = ATTrackingStatusBinding.GetAuthorizationTrackingStatus();

            if (BrickMonetization.BrickVerboseLogging)
                Debug.Log($"[Ads Manager]: IDFA status - {status}");

            if (status == ATTrackingStatusBinding.BrickAuthorizationTrackingStatus.NOT_DETERMINED)
            {
                checkTweenCase = Tween.DelayedCall(0.3f, CheckStatus, unscaledTime: true);
            }
            else
            {
                initializer.

                CompleteTask(CompleteStatus.Completed);
            }
#endif
        }
    }
}
