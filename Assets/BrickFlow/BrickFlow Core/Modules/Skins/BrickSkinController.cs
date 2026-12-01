using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    public class BrickSkinController : MonoBehaviour, BrickISkinsProvider
    {
        public static BrickSkinController Instance { get; private set; }

        [BrickUnpackNested]
        [SerializeField] BrickSkinsHandler handler;
        public BrickSkinsHandler Handler => handler;

        private BrickSkinControllerSave save;

        private Dictionary<BrickAbstractSkinDatabase, BrickISkinData> selectedSkins;

        public static event SkinCallback SkinUnlocked;
        public static event SkinCallback SkinSelected;

        public delegate void SkinCallback(BrickISkinData skinData);

        public void Init()
        {
            Instance = this;

            save = BrickSaveController.GetSaveObject<BrickSkinControllerSave>("Skin Controller Save");

            selectedSkins = new Dictionary<BrickAbstractSkinDatabase, BrickISkinData>();

            for (int i = 0; i < handler.ProvidersCount; i++)
            {
                BrickAbstractSkinDatabase provider = handler.GetSkinsProvider(i);

                InitProvider(provider);
            }

            UpdateSave();
        }

        private void InitProvider(BrickAbstractSkinDatabase provider)
        {
            provider.Init();

            for (int i = 0; i < provider.SkinsCount; i++)
            {
                BrickISkinData skinData = provider.GetSkinData(i);

                for (int j = 0; j < save.SelectedSkinsCount; j++)
                {
                    int selectedSkinHash = save.GetSelectedSkin(j);

                    if (skinData.Hash == selectedSkinHash)
                    {
                        selectedSkins.Add(provider, skinData);

                        return;
                    }
                }
            }

            UnlockAndSelectDefaultSkin(provider);
        }

        public BrickISkinData GetSelectedSkin<T>() where T : BrickAbstractSkinDatabase
        {
            BrickAbstractSkinDatabase provider = GetProvider<T>();

            return GetSelectedSkin(provider);
        }

        public List<BrickISkinData> GetUnlockedSkins<T>() where T : BrickAbstractSkinDatabase
        {
            BrickAbstractSkinDatabase provider = GetProvider<T>();

            List<BrickISkinData> unlockedSkins = new List<BrickISkinData>();
            if (provider != null)
            {
                for(int i = 0; i < provider.SkinsCount; i++)
                {
                    BrickISkinData skin = provider.GetSkinData(i);
                    if(skin.IsUnlocked)
                    {
                        unlockedSkins.Add(skin);
                    }
                }
            }

            return unlockedSkins;
        }

        public BrickISkinData GetRandomSkin<T>() where T : BrickAbstractSkinDatabase
        {
            BrickAbstractSkinDatabase provider = GetProvider<T>();

            if (provider != null)
            {
                return provider.GetSkinData(Random.Range(0, provider.SkinsCount));
            }

            return null;
        }

        private BrickISkinData GetSelectedSkin(BrickAbstractSkinDatabase provider)
        {
            if (provider == null || !selectedSkins.ContainsKey(provider)) return null;

            return selectedSkins[provider];
        }

        public bool IsSkinSelected(string skinId)
        {
            BrickISkinData skinData = GetSkinData(skinId);

            if (skinData == null) return false;

            return IsSkinSelected(skinData);
        }

        public bool IsSkinSelected(BrickISkinData skinData)
        {
            foreach (BrickISkinData selectedSkin in selectedSkins.Values)
            {
                if(skinData == selectedSkin) return true;
            }

            return false;
        }

        private BrickISkinData UnlockAndSelect<T>() where T : BrickAbstractSkinDatabase
        {
            BrickAbstractSkinDatabase provider = GetProvider<T>();

            if (provider == null) return null;

            return UnlockAndSelectDefaultSkin(provider);
        }

        private BrickISkinData UnlockAndSelectDefaultSkin(BrickAbstractSkinDatabase provider)
        {
            if (provider.SkinsCount == 0) return null;

            BrickISkinData defaultSkin = provider.GetSkinData(0);

            defaultSkin.Unlock();

            if (selectedSkins.ContainsKey(provider))
            {
                selectedSkins[provider] = defaultSkin;
            }
            else
            {
                selectedSkins.Add(provider, defaultSkin);
            }

            return defaultSkin;
        }

        public void SelectSkin(string skinId)
        {
            BrickISkinData skinData = GetSkinData(skinId);

            if (skinData != null)
            {
                SelectSkin(skinData);
            }
        }

        public void SelectSkin(BrickISkinData data)
        {
            BrickAbstractSkinDatabase provider = data.SkinsProvider;

            if (selectedSkins.ContainsKey(provider))
            {
                selectedSkins[provider] = data;
            }
            else
            {
                selectedSkins.Add(provider, data);
            }

            UpdateSave();

            SkinSelected?.Invoke(data);
        }

        public void UnlockSkin(string skinId, bool select = false)
        {
            BrickISkinData skinData = GetSkinData(skinId);

            if (skinData != null)
            {
                UnlockSkin(skinData, select);
            }
        }

        public void UnlockSkin(BrickISkinData skinData, bool select = false)
        {
            skinData.Unlock();
            SkinUnlocked?.Invoke(skinData);

            if (select)
            {
                SelectSkin(skinData);
            }
        }

        public BrickISkinData GetSkinData(string skinId)
        {
            int hash = skinId.GetHashCode();

            for (int i = 0; i < handler.ProvidersCount; i++)
            {
                BrickAbstractSkinDatabase provider = handler.GetSkinsProvider(i);

                for (int j = 0; j < provider.SkinsCount; j++)
                {
                    BrickISkinData skinData = provider.GetSkinData(j);

                    if (skinData.Hash == hash)
                    {
                        return skinData;
                    }
                }
            }

            Debug.LogError($"[Skin Controller] There are no skin with id:'{skinId}' in any connected skin databases");

            return null;
        }

        public bool IsSkinUnlocked(string skinId)
        {
            int hash = skinId.GetHashCode();

            for (int i = 0; i < handler.ProvidersCount; i++)
            {
                BrickAbstractSkinDatabase provider = handler.GetSkinsProvider(i);

                for (int j = 0; j < provider.SkinsCount; j++)
                {
                    BrickISkinData skin = provider.GetSkinData(j);

                    if (skin.Hash == hash)
                    {
                        return skin.IsUnlocked;
                    }
                }
            }

            return false;
        }

        private BrickAbstractSkinDatabase GetProvider<T>() where T : BrickAbstractSkinDatabase
        {
            for (int i = 0; i < handler.ProvidersCount; i++)
            {
                BrickAbstractSkinDatabase provider = handler.GetSkinsProvider(i);

                if (provider is T)
                {
                    return provider;
                }
            }

            return null;
        }

        private void UpdateSave()
        {
            int[] selectedHashes = new int[selectedSkins.Count];

            int i = 0;

            foreach (BrickISkinData data in selectedSkins.Values)
            {
                selectedHashes[i++] = data.Hash;
            }

            save.Update(selectedHashes);
        }
    }

    [System.Serializable]
    public class BrickSkinControllerSave : BrickISaveObject
    {
        [SerializeField] int[] selectedSkins;

        public int SelectedSkinsCount => selectedSkins != null ? selectedSkins.Length : 0;

        public int GetSelectedSkin(int index)
        {
            return selectedSkins[index];
        }

        public void Update(int[] newSelectedSkins)
        {
            selectedSkins = newSelectedSkins;
        }

        public void Flush()
        {

        }
    }
}
