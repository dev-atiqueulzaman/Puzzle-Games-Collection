using UnityEngine;

namespace BrickFlow
{
    public sealed class BrickDoorsGateDefaultVisualsBehavior : BrickDoorsGateVisualsBehavior
    {
        [SerializeField] Transform leftDoorTransform;
        [SerializeField] Transform rightDoorTransform;

        [Space]
        [SerializeField] float openedSize = 0.1f;

        [Space]
        [SerializeField] BrickEase.Type openingEasing;
        [SerializeField] float openingDelay = 0.15f;
        [SerializeField] float openingDuration = 0.3f;

        [Space]
        [SerializeField] BrickEase.Type closingEasing;
        [SerializeField] float closingDelay = 0.15f;
        [SerializeField] float closingDuration = 0.3f;

        private BrickTweenCase openingTweenCase;
        private BrickTweenCase closingTweenCase;

        public override void Init(BrickDoorsGateEffectBehavior doorsGateEffect, int doorsSize)
        {
            base.Init(doorsGateEffect, doorsSize);

            int gateRealSize = doorsSize;
            float halfSize = gateRealSize / 2f;

            float gateSize = doorsGateEffect.IsOpened ? openedSize : 1.0f;

            leftDoorTransform.localPosition = new Vector3(0, 0, -halfSize);
            leftDoorTransform.localScale = new Vector3(leftDoorTransform.localScale.x, leftDoorTransform.localScale.y, gateSize);

            rightDoorTransform.localPosition = new Vector3(0, 0, halfSize);
            rightDoorTransform.localScale = new Vector3(rightDoorTransform.localScale.x, rightDoorTransform.localScale.y, gateSize);
        }

        public override void Close()
        {
            openingTweenCase.KillActive();
            closingTweenCase.KillActive();

            openingTweenCase = leftDoorTransform.DOScaleZ(1.0f, closingDuration, closingDelay).SetEasing(closingEasing);
            closingTweenCase = rightDoorTransform.DOScaleZ(1.0f, closingDuration, closingDelay).SetEasing(closingEasing);
        }

        public override void Open()
        {
            openingTweenCase.KillActive();
            closingTweenCase.KillActive();

            openingTweenCase = leftDoorTransform.DOScaleZ(openedSize, openingDuration, openingDelay).SetEasing(openingEasing);
            closingTweenCase = rightDoorTransform.DOScaleZ(openedSize, openingDuration, openingDelay).SetEasing(openingEasing);
        }

        public override void Unload()
        {
            openingTweenCase.KillActive();
            closingTweenCase.KillActive();
        }
    }
}