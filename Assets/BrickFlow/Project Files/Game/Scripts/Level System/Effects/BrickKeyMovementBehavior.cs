using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickKeyMovementBehavior : MonoBehaviour
    {
        [SerializeField] float yOffset = 0.5f;
        [SerializeField] float yDuration = 0.3f;

        [Space]
        [SerializeField] float moveDuration = 0.3f;
        [SerializeField] Vector3 moveOffset;
        [SerializeField] BrickEase.Type moveEasing;

        [Space]
        [SerializeField] Vector3 baseRotation;
        [SerializeField] float baseRotationDuration = 0.2f;
        [SerializeField] Vector3 targetRotation;
        [SerializeField] float targetRotationDuration = 0.2f;

        private BrickTweenCaseCollection tweenCaseCollection;

        private BrickIChainElement linkedChainElement;
        private bool isLinked;

        private void Update()
        {
            if (!isLinked) return;

            if(linkedChainElement == null || linkedChainElement.BrickChainVisualsBehavior == null)
            {
                tweenCaseCollection.KillActive();

                Destroy(transform.gameObject);
            }
        }

        public void StartMovement(BrickIChainElement chainElement)
        {
            isLinked = true;
            linkedChainElement = chainElement;

            tweenCaseCollection.KillActive();
            tweenCaseCollection = new BrickTweenCaseCollection();

            chainElement?.OnKeyLinked();

            transform.SetParent(null);

            Vector3 localPosition = transform.localPosition;
            tweenCaseCollection += transform.DOLocalMoveY(localPosition.y + yOffset, yDuration).OnComplete(() =>
            {
                if (linkedChainElement == null || linkedChainElement.BrickChainVisualsBehavior == null)
                {
                    tweenCaseCollection.KillActive();

                    Destroy(transform.gameObject);

                    return;
                }

                Vector3 lockPosition = linkedChainElement.BrickChainVisualsBehavior.LockObject.transform.position + moveOffset;
                tweenCaseCollection += transform.DORotate(Quaternion.Euler(baseRotation), baseRotationDuration);
                tweenCaseCollection += transform.DOBezierMove(lockPosition, 1.5f, 0, 0, moveDuration).SetEasing(moveEasing).OnComplete(() =>
                {
                    tweenCaseCollection += transform.DORotate(Quaternion.Euler(targetRotation), targetRotationDuration, 0.1f).OnComplete(() =>
                    {
                        tweenCaseCollection += Tween.DelayedCall(0.2f, () =>
                        {
                            linkedChainElement?.OnKeyReached();

                            Destroy(transform.gameObject);
                        });
                    });
                });
            });
        }

        private void OnDestroy()
        {
            tweenCaseCollection.KillActive();
        }
    }
}
