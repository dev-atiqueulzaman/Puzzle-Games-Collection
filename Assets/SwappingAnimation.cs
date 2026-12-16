using UnityEngine;
using DG.Tweening;

public class SwappingAnimation : MonoBehaviour
{
    public RectTransform firstChild;
    public RectTransform secondChild;
    public RectTransform thirdChild;

    public Vector2 leftPosition = new Vector2(-400, 0);
    public Vector2 centerPosition = Vector2.zero;
    public Vector2 rightPosition = new Vector2(400, 0);

    public float moveDuration = 0.5f;
    public float autoSwapDelay = 2f;

    // Turned off in a new player's first session, so the Arrow card stays put
    [HideInInspector] public bool autoSwap = true;

    private float timer;
    private bool isAnimating;

    void Start()
    {
        firstChild.anchoredPosition = centerPosition;
        secondChild.anchoredPosition = rightPosition;
        thirdChild.anchoredPosition = rightPosition;
    }

    void Update()
    {
        if (isAnimating)
            return;

        if (!autoSwap) return;

        // Auto swap
        timer += Time.deltaTime;
        if (timer >= autoSwapDelay)
        {
            timer = 0;
            Swap();
        }

        // Press Space to swap immediately
        if (Input.GetKeyDown(KeyCode.Space))
        {
            timer = 0;
            Swap();
        }
    }

    void Swap()
    {
        if (isAnimating)
            return;

        isAnimating = true;

        Sequence seq = DOTween.Sequence();

        seq.Join(firstChild.DOAnchorPos(leftPosition, moveDuration));
        seq.Join(secondChild.DOAnchorPos(centerPosition, moveDuration));

        seq.OnComplete(() =>
        {
            // Rotate references: first -> exits to the queue, second becomes the new first, third becomes the new second
            RectTransform temp = firstChild;
            firstChild = secondChild;
            secondChild = thirdChild;
            thirdChild = temp;

            // Reset queued children to the right
            secondChild.anchoredPosition = rightPosition;
            thirdChild.anchoredPosition = rightPosition;

            isAnimating = false;
        });
    }
}