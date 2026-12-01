using UnityEngine;

namespace BrickFlow
{
    [RequireComponent(typeof(Animator))]
    public class BrickHammerAnimationBehavior : MonoBehaviour
    {
        private Animator animator;
        private BrickPUHammerBehavior hammerBehavior;

        private SimpleCallback onCompletedCallback;
        private BrickLevelBlockBehavior levelBlockBehavior;

        private bool isPlaying;

        public void Init(BrickPUHammerBehavior hammerBehavior)
        {
            this.hammerBehavior = hammerBehavior;

            animator = GetComponent<Animator>();

            gameObject.SetActive(false);

            isPlaying = false;
            levelBlockBehavior = null;
        }

        public void PlayHitAnimation(Vector3 position, BrickLevelBlockBehavior levelBlockBehavior, SimpleCallback onCompletedCallback)
        {
            if (isPlaying) return;

            this.levelBlockBehavior = levelBlockBehavior;
            this.onCompletedCallback = onCompletedCallback;

            isPlaying = true;

            gameObject.SetActive(true);

            transform.position = position;
            animator.Play("Hit", -1, 0);
        }

        public void OnHitAnimationEnded()
        {
            gameObject.SetActive(false);

            onCompletedCallback?.Invoke();
            onCompletedCallback = null;

            isPlaying = false;

            levelBlockBehavior = null;
        }
    }
}
