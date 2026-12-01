using System;
using UnityEngine;

namespace BrickFlow
{
    public abstract class BrickAbstractSkinDatabase : ScriptableObject
    {
        public abstract int SkinsCount { get; }
        public abstract Type SkinType { get; }

        public abstract BrickISkinData GetSkinData(int index);
        public abstract BrickISkinData GetSkinData(string id);

        public abstract void Init();
    }
}
