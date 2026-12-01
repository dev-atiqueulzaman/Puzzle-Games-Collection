using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickSkinsHandler
    {
        [SerializeField] BrickAbstractSkinDatabase[] skinProviders;
        public BrickAbstractSkinDatabase[] SkinsProviders => skinProviders;

        public int ProvidersCount => skinProviders.Length;

        public BrickAbstractSkinDatabase GetSkinsProvider(int index)
        {
            return skinProviders[index];
        }

        public BrickAbstractSkinDatabase GetSkinsProvider(System.Type providerType)
        {
            if (!skinProviders.IsNullOrEmpty())
            {
                foreach (BrickAbstractSkinDatabase skinProvider in skinProviders)
                {
                    if (skinProvider.GetType() == providerType)
                        return skinProvider;
                }
            }

            return null;
        }

        public bool HasSkinsProvider(System.Type providerType)
        {
            if (!skinProviders.IsNullOrEmpty())
            {
                foreach (BrickAbstractSkinDatabase skinProvider in skinProviders)
                {
                    if (skinProvider.GetType() == providerType)
                        return true;
                }
            }

            return false;
        }

        public bool HasSkinsProvider(BrickAbstractSkinDatabase provider)
        {
            if(!skinProviders.IsNullOrEmpty())
            {
                foreach (BrickAbstractSkinDatabase skinProvider in skinProviders)
                {
                    if (skinProvider == provider)
                        return true;
                }
            }

            return false;
        }
    }
}
