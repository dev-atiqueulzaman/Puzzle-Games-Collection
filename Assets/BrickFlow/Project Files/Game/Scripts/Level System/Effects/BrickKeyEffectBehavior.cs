using UnityEngine;

namespace BrickFlow
{
    public sealed class BrickKeyEffectBehavior : BrickBlockEffectBehavior
    {
        [SerializeField] BrickKeyMovementBehavior keyBehavior;

        [Space]
        [SerializeField] float offsetY = 0.1f;

        private bool isKeyCollected;

        public override int EffectSortingOrder => 2;

        public override void OnCreated(BrickLevelBlockBehavior blockBehavior)
        {
            Bounds bounds = blockBehavior.Figure.GetVerticalCenterBounds();

            transform.position = blockBehavior.transform.position + bounds.center + new Vector3(0, offsetY * orderID, 0);
        }
         
        private void CollectKey()
        {
            if (isKeyCollected) return;

            isKeyCollected = true;

            BrickIChainElement chainElement = BrickChainManager.GetChainElement();
            if (chainElement != null)
            {
                keyBehavior.StartMovement(chainElement);
            }

            DisableEffect();
        }

        public override void OnBlockCollected()
        {
            CollectKey();
        }

        public override bool CanBeReapplied()
        {
            return false;
        }
    }
}
