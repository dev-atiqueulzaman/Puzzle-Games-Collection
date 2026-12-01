using UnityEngine;
using DG.Tweening;

public class FloatingAnimation : MonoBehaviour
{
    public float minscale = 1f;
    public float maxscale = 1.08f;
    public float yDiff = 10f;

    private void Start()
    {
        Sequence seq = DOTween.Sequence();

        seq.Append(transform.DOScale(maxscale, 0.8f));
        seq.Append(transform.DOScale(minscale, 0.8f));
        seq.SetLoops(-1);

        transform.DOLocalRotate(new Vector3(0, 0, 3f), 1.2f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);

        transform.DOLocalMoveY(transform.localPosition.y + yDiff, 1.5f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }
}