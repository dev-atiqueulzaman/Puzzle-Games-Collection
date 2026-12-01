using UnityEngine;

namespace BrickFlow
{
    public sealed class BrickScissorsEffectBehavior : BrickBlockEffectBehavior
    {
        [SerializeField] BrickScissorsMovementBehavior scissorsMovementBehavior;

        [Space]
        [SerializeField] float offsetY = 0.1f;

        private BrickBlockColor scissorsColor;

        private bool isCollected;

        public override int EffectSortingOrder => 2;

        public override void OnCreated(BrickLevelBlockBehavior blockBehavior)
        {
            Bounds bounds = blockBehavior.Figure.GetHorizontalCenterBounds();
            transform.position = blockBehavior.transform.position + bounds.center + new Vector3(0, offsetY * orderID, 0);

            scissorsColor = effectData.scissorsColor;

            BrickBlockColorData colorData = BrickLevelController.GetBlockColorData(scissorsColor);
            scissorsMovementBehavior.Init(colorData);
        }

        private void CollectScissors()
        {
            if (isCollected) return;

            BrickRopeBehavior ropeBehavior = BrickRopesManager.GetRopeBehavior(scissorsColor);
            if (ropeBehavior != null)
            {
                scissorsMovementBehavior.StartMovement(ropeBehavior);
            }

            DisableEffect();
        }

        public override void OnBlockCollected()
        {
            CollectScissors();
        }

        public override bool CanBeReapplied()
        {
            return false;
        }
    }
}
