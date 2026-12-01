using System.Collections.Generic;
using UnityEngine;

#if MODULE_ADMOB
using GoogleMobileAds.Ump.Api;
#endif

namespace BrickFlow
{
    public sealed class BrickUMPTaskBehavior : BrickSDKTaskBehavior
    {
        [SerializeField] bool isUMPEnabled = true;
        public bool IsUMPEnabled => isUMPEnabled;

        [BrickShowIf("isUMPEnabled")]
        [Tooltip("Set TagForUnderAgeOfConsent (TFUA) to indicate whether a user is under the age of consent. Consent is not requested from the user when TFUA is set to true. Mixed audience apps should set this parameter for child users to ensure consent is not requested.")]
        [SerializeField] bool umpTagForUnderAgeOfConsent = false;
        public bool UMPTagForUnderAgeOfConsent => umpTagForUnderAgeOfConsent;

        [Space]
        [BrickShowIf("isUMPEnabled")]
        [SerializeField] bool umpDebugMode = false;
        public bool UMPDebugMode => umpDebugMode;

        [BrickShowIf("isUMPEnabled")]
        [SerializeField] DebugGeography umpDebugGeography;
        public DebugGeography UMPDebugGeography => umpDebugGeography;

        [BrickShowIf("isUMPEnabled")]
        [SerializeField] List<string> testDevices;
        public List<string> TestDevices => testDevices;

        private BrickSDKInitializer initializer;

        public override void Init(BrickSDKInitializer initializer)
        {
            this.initializer = initializer;

            Task = new UMPLoadingTask(initializer, this);
        }

        public sealed class UMPLoadingTask : BrickLoadingTask
        {
            private BrickSDKInitializer initializer;
            private BrickUMPTaskBehavior behavior;

            public UMPLoadingTask(BrickSDKInitializer initializer, BrickUMPTaskBehavior behavior) : base()
            {
                this.initializer = initializer;
                this.behavior = behavior;
            }

            public override void OnTaskActivated()
            {
                if(!behavior.isUMPEnabled)
                {
                    Debug.Log("[Loading]: UMP is disabled, skipping task.");

                    CompleteTask(CompleteStatus.Skipped);

                    return;
                }

#if MODULE_ADMOB
                if (ConsentInformation.CanRequestAds())
                {
                    Debug.Log("[Loading]: UMP is already completed, ad can be loaded.");

                    BrickConsentData.SetConsentGiven(true);

                    CompleteTask(CompleteStatus.Completed);

                    return;
                }

                ConsentRequestParameters requestParameters = GetRequestParameters();

                ConsentInformation.Update(requestParameters, (FormError updateError) =>
                {
                    if (updateError != null)
                    {
                        Debug.LogError("[Loading]: Failed to gather consent: " + updateError.Message);

                        CompleteTask(CompleteStatus.Failed);

                        return;
                    }

                    ConsentForm.LoadAndShowConsentFormIfRequired((FormError showError) =>
                    {
                        if (showError != null)
                        {
                            Debug.LogError("[Loading]: Failed to show consent: " + showError.Message);

                            CompleteTask(CompleteStatus.Failed);

                            return;
                        }

                        if (ConsentInformation.CanRequestAds())
                        {
                            Debug.Log("[Loading]: UMP successfully completed.");

                            BrickConsentData.SetConsentGiven(true);

                            CompleteTask(CompleteStatus.Completed);
                        }
                    });

#if UNITY_EDITOR
                    // Workaround for AdMob UMP canvas sorting order
                    GameObject canvasObject = GameObject.Find("ConsentForm(Clone)");
                    if (canvasObject != null)
                    {
                        Canvas canvas = canvasObject.GetComponent<Canvas>();
                        if (canvas != null)
                        {
                            canvas.sortingOrder = 9999;
                        }
                    }
#endif
                });
#else
                Debug.Log("[Loading]: UMP SDK is missing, skipping task.");

                CompleteTask(CompleteStatus.Skipped);
#endif
            }

#if MODULE_ADMOB
            private ConsentRequestParameters GetRequestParameters()
            {
                ConsentRequestParameters requestParameters = new ConsentRequestParameters();

                if (behavior.UMPDebugMode)
                {
                    requestParameters.ConsentDebugSettings = new ConsentDebugSettings()
                    {
                        DebugGeography = (GoogleMobileAds.Ump.Api.DebugGeography)behavior.UMPDebugGeography,
                        TestDeviceHashedIds = behavior.TestDevices
                    };
                }

                return requestParameters;
            }
#endif
        }

        public enum DebugGeography
        {
            Disabled = 0,
            EEA = 1,
            NotEEA = 2
        }
    }
}
