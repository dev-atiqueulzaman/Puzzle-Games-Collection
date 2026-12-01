using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow.SkinStore
{
    [System.Serializable]
    public class BrickSkinStoreProductData
    {
        [SerializeField, BrickUniqueID] string uniqueId;
        public string UniqueId => uniqueId;

        // Editor
        [SerializeField] bool isExpanded;

        [Space]
        [SerializeField] int id;
        [SerializeField] int tabId;

        public int Id => id;
        public int TabId => tabId;
        public BrickSkinTab Tab => (BrickSkinTab)tabId;

        [Space]
        [SerializeField] bool isDummy;
        public bool IsDummy => isDummy;

        [Space]
        [SerializeField] string name;
        public string Name => name;

        [Space]
        [SerializeField] Sprite openedSprite;
        [SerializeField] Sprite lockedSprite;
        [SerializeField] Sprite preview2DSprite;

        public Sprite OpenedSprite => openedSprite;
        public Sprite LockedSprite => lockedSprite;
        public Sprite Preview2DSprite => preview2DSprite == null ? openedSprite : preview2DSprite;

        [Space]
        [SerializeField, BrickSkinPicker] string skinId;
        [SerializeField] GameObject previewPrefab;

        public string SkinId => skinId;
        public GameObject PreviewPrefab => previewPrefab;

        [Space]
        [SerializeField] PurchaseType purchaseType;
        [SerializeField] BrickCurrencyType currency;
        [SerializeField] int cost = 1;

        public PurchaseType PurchType => purchaseType;
        public BrickCurrencyType BrickCurrency => currency;
        public int Cost => cost;

        private BrickSkinSave save;

        public int RewardedVideoWatchedAmount
        {
            get => save.rewardedVideoWatchedAmount;
            set => save.rewardedVideoWatchedAmount = value;
        }

        public class BrickSkinSave : BrickISaveObject
        {
            public int rewardedVideoWatchedAmount;

            public BrickSkinSave()
            {
                rewardedVideoWatchedAmount = 0;
            }

            public void Flush()
            {
            }
        }

        public void Init()
        {
            save = BrickSaveController.GetSaveObject<BrickSkinSave>("Skin Store Product :" + uniqueId);
        }

        public enum PurchaseType
        {
            InGameCurrency = 0,
            RewardedVideo = 1,
        }
    }
}