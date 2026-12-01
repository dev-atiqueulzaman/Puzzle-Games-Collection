using System;
using UnityEngine;

namespace BrickFlow
{
    /// <example>
    /// [CreateAssetMenu(fileName = "Type Skin Database", menuName = "Data/Skins/Type Skin Database")]
    /// </example>
    public abstract class BrickGenericSkinDatabase<T> : BrickAbstractSkinDatabase where T : BrickISkinData
    {
        [SerializeField] T[] skins;
        public T[] Skins => skins;

        public override int SkinsCount => skins.Length;

        public override Type SkinType => typeof(T);

        public override void Init()
        {
            for (int i = 0; i < skins.Length; i++)
            {
                skins[i].Init(this);
            }
        }

        public override BrickISkinData GetSkinData(int index)
        {
            return skins[index];
        }

        public override BrickISkinData GetSkinData(string id)
        {
            for (int i = 0; i < skins.Length; i++)
            {
                BrickISkinData data = skins[i];

                if (data.ID == id) return data;
            }

            return null;
        }
    }
}
