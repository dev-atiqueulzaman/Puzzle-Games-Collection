using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow.SkinStore
{
    public class BrickSkinStoreProductContainer
    {
        public BrickSkinStoreProductData BrickProductData { get; private set; }
        public BrickISkinData SkinData { get; private set; }

        public bool IsUnlocked => BrickProductData.IsDummy ? false : SkinData.IsUnlocked;

        public BrickSkinStoreProductContainer(BrickSkinStoreProductData data, BrickISkinData skinData)
        {
            BrickProductData = data;
            SkinData = skinData;
        }
    }
}
