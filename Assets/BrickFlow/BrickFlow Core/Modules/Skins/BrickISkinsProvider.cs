namespace BrickFlow
{
    public interface BrickISkinsProvider
    {
        BrickISkinData GetSkinData(string skinId);

        void UnlockSkin(BrickISkinData skinData, bool select = false);
        void UnlockSkin(string skinId, bool select = false);

        bool IsSkinSelected(BrickISkinData skinData);
        bool IsSkinSelected(string skinId);

        void SelectSkin(BrickISkinData data);
        void SelectSkin(string skinId);
    }
}
