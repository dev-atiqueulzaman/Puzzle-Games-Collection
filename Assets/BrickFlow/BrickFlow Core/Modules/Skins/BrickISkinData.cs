using UnityEngine;

namespace BrickFlow
{
    public interface BrickISkinData
    {
        string ID { get; }
        int Hash { get; }
        bool IsUnlocked { get; }

        BrickAbstractSkinDatabase SkinsProvider { get; }
        Sprite PreviewSprite { get; }

        void Init(BrickAbstractSkinDatabase provider);
        void Unlock();
    }
}