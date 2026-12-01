using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickCurrency
    {
        [SerializeField] BrickCurrencyType currencyType;
        public BrickCurrencyType BrickCurrencyType => currencyType;

        [SerializeField] int defaultAmount = 0;
        public int DefaultAmount => defaultAmount;

        [SerializeField] Sprite icon;
        public Sprite Icon => icon;

        [SerializeField] BrickCurrencyData data;
        public BrickCurrencyData Data => data;

        [SerializeField] FloatingCloudCase floatingCloud;
        public FloatingCloudCase BrickFloatingCloud => floatingCloud;

        [SerializeField] BrickCurrencyRewardPreviewSettings previewSettings;
        public BrickCurrencyRewardPreviewSettings PreviewSettings => previewSettings;

        public int Amount { get => save.Amount; set => save.Amount = value; }

        public string AmountFormatted => BrickCurrencyHelper.Format(save.Amount);

        public event BrickCurrencyCallback OnCurrencyChanged;

        private Save save;

        public void Init()
        {
            data.Init(this);

            // Initialize preview settings if available
            previewSettings?.Init(this);
        }

        public void SetSave(Save save)
        {
            this.save = save;
        }

        public void InvokeChangeEvent(int difference)
        {
            OnCurrencyChanged?.Invoke(this, difference);
        }

        [System.Serializable]
        public class Save : BrickISaveObject
        {
            [SerializeField] int amount = -1;
            public int Amount { get => amount; set => amount = value; }

            public void Flush()
            {

            }
        }

        [System.Serializable]
        public class FloatingCloudCase
        {
            [SerializeField] bool addToCloud;
            public bool AddToCloud => addToCloud;

            [SerializeField] float radius = 200;
            public float Radius => radius;

            [SerializeField] GameObject specialPrefab;
            public GameObject SpecialPrefab => specialPrefab;

            [SerializeField] AudioClip appearAudioClip;
            public AudioClip AppearAudioClip => appearAudioClip;

            [SerializeField] AudioClip collectAudioClip;
            public AudioClip CollectAudioClip => collectAudioClip;
        }
    }
}