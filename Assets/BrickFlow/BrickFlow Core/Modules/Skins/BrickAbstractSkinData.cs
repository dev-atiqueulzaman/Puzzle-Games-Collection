using UnityEngine;

namespace BrickFlow
{
    public abstract class BrickAbstractSkinData : BrickISkinData
    {
        [SerializeField, BrickUniqueID] string id;
        public string ID => id;

        [BrickSkinPreview]
        [SerializeField] 
        protected Sprite previewSprite;
        public Sprite PreviewSprite => previewSprite;

        public int Hash { get; private set; }

        public BrickAbstractSkinDatabase SkinsProvider { get; private set; }

        public bool IsUnlocked => save.IsUnlocked;

        private BrickSkinSave save;

        public virtual void Init(BrickAbstractSkinDatabase provider)
        {
            save = BrickSaveController.GetSaveObject<BrickSkinSave>(id);
            Hash = id.GetHashCode();

            SkinsProvider = provider;
        }

        public void Unlock()
        {
            save.IsUnlocked = true;
        }
    }
}
