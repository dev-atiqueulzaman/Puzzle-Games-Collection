using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickIAPItem
    {
        [SerializeField] string androidID;
        [SerializeField] string iOSID;

        [SerializeField] BrickProductKeyType productKeyType;
        [SerializeField] BrickProductType productType;

        [SerializeField] float defaultUSDPrice = 0.99f;

        [BrickCreateScriptableObject]
        [SerializeField] BrickRewardsSet rewardsSet;

        public string ID
        {
            get
            {
#if UNITY_ANDROID
                return androidID;
#elif UNITY_IOS
                return iOSID;
#else
                return string.Format("unknown_platform_{0}", productKeyType);
#endif
            }
        }

        public BrickProductType BrickProductType { get => productType; set => productType = value; }
        public BrickProductKeyType BrickProductKeyType { get => productKeyType; set => productKeyType = value; }
        public float DefaultUSDPrice { get => defaultUSDPrice; }

        public int TimesPurchased => save.TimesPurchased;
        public BrickRewardsSet BrickRewardsSet => rewardsSet;

        private Save save;

        public void Init()
        {
            save = BrickSaveController.GetSaveObject<Save>($"iap_{productKeyType}");
        }

        public void OnProductPurchased()
        {
            save.TimesPurchased++;

            rewardsSet?.ApplyReward();
        }

        public void OverrideDefaultPrice(BrickIAPRemoteConfigData.IAP remoteConfigItem)
        {
            if (remoteConfigItem != null)
                defaultUSDPrice = remoteConfigItem.price;
        }

        public class Save : BrickISaveObject
        {
            public int TimesPurchased;

            public bool IsPurchased => TimesPurchased > 0;

            public void Flush()
            {

            }
        }
    }
}
