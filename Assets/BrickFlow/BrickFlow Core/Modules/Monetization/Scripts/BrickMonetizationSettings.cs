using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    public class BrickMonetizationSettings : ScriptableObject
    {
        [SerializeField, BrickHide] BrickIAPSettings iapSettings;
        public BrickIAPSettings BrickIAPSettings => iapSettings;

        [SerializeField, BrickHide] BrickAdsSettings adsSettings;
        public BrickAdsSettings BrickAdsSettings => adsSettings;

        [SerializeField, BrickHide] bool isModuleActive = true;
        public bool IsModuleActive => isModuleActive;

        [SerializeField] bool verboseLogging = false;
        public bool BrickVerboseLogging => verboseLogging;

        [SerializeField] bool debugMode = false;
        public bool DebugMode => debugMode;

        [BrickShowIf("debugMode")]
        [SerializeField] List<string> testDevices;
        public List<string> TestDevices => testDevices;

        [Space]
        [SerializeField] string privacyLink = "";
        public string PrivacyLink => privacyLink;

        [SerializeField] string termsOfUseLink = "";
        public string TermsOfUseLink => termsOfUseLink;
    }
}
