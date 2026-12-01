namespace BrickFlow
{
    public static class BrickDefineSettings
    {
        public static readonly BrickRegisteredDefine[] STATIC_REGISTERED_DEFINES = new BrickRegisteredDefine[]
        {
            // System
            new BrickRegisteredDefine("MODULE_INPUT_SYSTEM", "UnityEngine.InputSystem.InputManager", "com.unity.inputsystem/package.json"),
            new BrickRegisteredDefine("MODULE_TMP", "TMPro.TMP_Text", "com.unity.textmeshpro/package.json"),
            new BrickRegisteredDefine("MODULE_CINEMACHINE", "Cinemachine.CinemachineBrain", "com.unity.cinemachine/package.json"),
            new BrickRegisteredDefine("MODULE_IDFA", "Unity.Advertisement.IosSupport.ATTrackingStatusBinding", "com.unity.ads.ios-support/package.json"),
            new BrickRegisteredDefine("MODULE_IAP", "UnityEngine.Purchasing.UnityPurchasing", "com.unity.purchasing/package.json"),

            // Core
            new BrickRegisteredDefine("MODULE_MONETIZATION", "BrickFlow.BrickMonetization", "Modules/BrickMonetization/Scripts/BrickMonetizationSDKBehavior.cs"),
            new BrickRegisteredDefine("MODULE_POWERUPS", "BrickFlow.BrickPUController", "Scripts/BrickPUController.cs"),
            new BrickRegisteredDefine("MODULE_HAPTIC", "BrickFlow.BrickHaptic", "Scripts/BrickHaptic.cs"),
        };
    }
}