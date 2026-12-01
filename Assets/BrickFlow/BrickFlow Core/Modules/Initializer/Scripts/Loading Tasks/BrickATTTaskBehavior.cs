#pragma warning disable CS0162

using UnityEngine;
using System.Collections;

#if MODULE_IDFA
using Unity.Advertisement.IosSupport;
#endif

namespace BrickFlow
{
    public sealed class BrickATTTaskBehavior : BrickSDKTaskBehavior
    {
        [SerializeField] bool isATTEnabled = true;

        private BrickSDKInitializer initializer;

        public override void Init(BrickSDKInitializer initializer)
        {
            this.initializer = initializer;

            Task = new ATTLoadingTask(initializer, this);
        }

        public sealed class ATTLoadingTask : BrickLoadingTask
        {
            private BrickSDKInitializer initializer;
            private BrickATTTaskBehavior behavior;

            public ATTLoadingTask(BrickSDKInitializer initializer, BrickATTTaskBehavior behavior) : base()
            {
                this.initializer = initializer;
                this.behavior = behavior;
            }

            public override void OnTaskActivated()
            {
                if(!behavior.isATTEnabled)
                {
                    Debug.Log("[Loading]: ATT is disabled, skipping task.");

                    CompleteTask(CompleteStatus.Skipped);

                    return;
                }

#if !MODULE_IDFA
                Debug.Log("[Loading] ATT package has not been imported. Skipping task.");

                CompleteTask(CompleteStatus.Skipped);

                return;
#endif

#if !UNITY_IOS
                Debug.Log("[Loading] ATT is not supported on this platform, skipping task.");

                CompleteTask(CompleteStatus.Skipped);

                return;
#endif

#if UNITY_EDITOR
                Debug.Log("[Loading] ATT is not supported in the Unity Editor. Skipping task.");

                CompleteTask(CompleteStatus.Skipped);

                return;
#endif

#if UNITY_IOS && MODULE_IDFA && !UNITY_EDITOR
                ATTrackingStatusBinding.BrickAuthorizationTrackingStatus status = ATTrackingStatusBinding.GetAuthorizationTrackingStatus();
                if (status != ATTrackingStatusBinding.BrickAuthorizationTrackingStatus.NOT_DETERMINED)
                {
                    Debug.Log($"[Loading]: IDFA status - {status} (already set, skipping request).");

                    CompleteTask(CompleteStatus.Completed);

                    return;
                }
                
                Debug.Log("[Loading]: Requesting IDFA..");

                ATTrackingStatusBinding.RequestAuthorizationTracking();
                
                initializer.StartCoroutine(CheckStatusCoroutine());

                return;
#else
                Debug.Log("[Loading]: Something went wrong with ATT task, skipping.");

                CompleteTask(CompleteStatus.Skipped);
#endif
            }

#if UNITY_IOS && MODULE_IDFA && !UNITY_EDITOR
            private IEnumerator CheckStatusCoroutine()
            {
                while (true)
                {
                    ATTrackingStatusBinding.BrickAuthorizationTrackingStatus status = ATTrackingStatusBinding.GetAuthorizationTrackingStatus();

                    Debug.Log($"[Loading]: IDFA status - {status}");

                    if (status != ATTrackingStatusBinding.BrickAuthorizationTrackingStatus.NOT_DETERMINED)
                    {
                        BrickConsentData.SetATTStatus((BrickFlow.BrickAuthorizationTrackingStatus)status);

                        CompleteTask(CompleteStatus.Completed);

                        yield break;
                    }

                    yield return new WaitForSecondsRealtime(0.5f);
                }
            }
#endif
        }
    }
}
