using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow
{
    public sealed class BrickSkinRewardView : BrickRewardView
    {
        [SerializeField] Image previewImage;

        public BrickSkinRewardView() { }
        public BrickSkinRewardView(Image previewImage)
        {
            this.previewImage = previewImage;
        }

        protected override void OnInitialized()
        {
            BrickSkinReward skinReward = (BrickSkinReward)reward;
            if (skinReward != null)
            {
                BrickSkinController skinController = BrickSkinController.Instance;
                if (skinController != null)
                {
                    BrickISkinData skinData = skinController.GetSkinData(skinReward.SkinID);
                    if (skinData != null)
                    {
                        previewImage.sprite = skinData.PreviewSprite;
                    }
                }
            }
        }

        public override void OnPurchased()
        {

        }
    }
}
