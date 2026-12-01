using UnityEngine;

namespace BrickFlow
{
    public abstract class BrickPUSettings : ScriptableObject
    {
        [BrickOrder(-1)]
        [SerializeField] BrickPUType type;
        public BrickPUType Type => type;

        [BrickGroup("Refs")]
        [Space]
        [SerializeField] Sprite icon;
        public Sprite Icon => icon;

        [BrickGroup("Refs")]
        [SerializeField] GameObject behaviorPrefab;
        public GameObject BehaviorPrefab => behaviorPrefab;

        [BrickGroup("Refs")]
        [SerializeField] BrickAudioClipToggle customAudioClip;
        public BrickAudioClipToggle CustomAudioClip => customAudioClip;

        [BrickGroup("Refs")]
        [SerializeField] BrickFeatureAnnouncementPopupData announcementPopupData;
        public BrickFeatureAnnouncementPopupData AnnouncementPopupData => announcementPopupData;

        [BrickGroup("Variables")]
        [SerializeField] int defaultAmount;
        public int DefaultAmount => defaultAmount;

        [BrickGroup("Variables")]
        [SerializeField] string description;
        public string Description => description;

        [BrickGroup("Variables")]
        [SerializeField] int requiredLevel;
        public int RequiredLevel => requiredLevel;

        [BrickLineSpacer("UI")]
        [BrickGroup("UI")]
        [SerializeField] bool visualiseActiveState = false;
        public bool VisualiseActiveState => visualiseActiveState;

        [BrickGroup("UI")]
        [SerializeField] Color backgroundColor = Color.white;
        public Color BackgroundColor => backgroundColor;

        [BrickLineSpacer("Purchase")]
        [BrickGroup("Purchase")]
        [SerializeField] PurchaseType purchaseOption;
        public PurchaseType PurchaseOption => purchaseOption;

        [BrickGroup("Purchase"), BrickShowIf("IsCurrencyPurchaseType")]
        [SerializeField] BrickCurrencyType currencyType;
        public BrickCurrencyType BrickCurrencyType => currencyType;

        [BrickGroup("Purchase"), BrickShowIf("IsCurrencyPurchaseType")]
        [SerializeField] int price;
        public int Price => price;

        [BrickGroup("Purchase")]
        [SerializeField] int purchaseAmount;
        public int PurchaseAmount => purchaseAmount;

        [BrickLineSpacer("Floating Text")]
        [SerializeField] string floatingMessage;
        public string FloatingMessage => floatingMessage;

        [System.NonSerialized]
        private BrickPUSave save;
        public BrickPUSave Save => save;

        public bool IsUnlocked { get => save.IsUnlocked; set => save.IsUnlocked = value; }

        public void InitialiseSave()
        {
            save = BrickSaveController.GetSaveObject<BrickPUSave>(string.Format("powerUp_{0}", type));

            // Set default amount if amount is equal -1
            if (save.Amount == -1)
            {
                save.Amount = defaultAmount;
            }
        }

        public abstract void Init();

        public bool HasEnoughCurrency()
        {
            return BrickCurrencyController.HasAmount(currencyType, price);
        }

        private bool IsCurrencyPurchaseType()
        {
            return purchaseOption == PurchaseType.BrickCurrency;
        }

        public enum PurchaseType { BrickCurrency, RewardedVideo }
    }
}
