using System;
using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    [Serializable]
    [BrickRegisterReward(typeof(BrickSkinRewardView))]
    public sealed class BrickSkinReward : BrickReward
    {
        private const int PREVIEW_SORTING_ORDER = 0;

        [BrickSkinPicker]
        [SerializeField] string skinID;
        public string SkinID => skinID;

        [SerializeField] bool autoSelect = true;

        public BrickSkinReward() { }
        public BrickSkinReward(string skinID, bool autoSelect)
        {
            this.skinID = skinID;
            this.autoSelect = autoSelect;
        }

        public override void ApplyReward()
        {
            BrickSkinController.Instance?.UnlockSkin(skinID, autoSelect);
        }

        public override bool CheckDisableState()
        {
            BrickSkinController skinController = BrickSkinController.Instance;
            if(skinController != null)
            {
                return skinController.IsSkinUnlocked(skinID);
            }

            return false;
        }

        public override List<BrickIRewardPreview> GetRewardPreviews()
        {
            Sprite skinPreviewSprite = null;

            BrickSkinController skinController = BrickSkinController.Instance;
            if (skinController != null)
            {
                BrickISkinData skinData = skinController.GetSkinData(skinID);
                if (skinData != null)
                {
                    skinPreviewSprite = skinData.PreviewSprite;
                }
            }

            return new List<BrickIRewardPreview>()
            {
                new BrickRewardPreview(skinPreviewSprite, "NEW SKIN!", PREVIEW_SORTING_ORDER)
            };
        }
    }
}
