using UnityEngine;

namespace BrickFlow
{
    [RequireComponent(typeof(Animator))]
    public class BrickMagnetVisualsBehavior : MonoBehaviour
    {
        [SerializeField] ParticleSystem magnetParticleSystem;

        private Animator animator;
        private BrickPUMagnetBehavior magnetBehavior;

        public void Init(BrickPUMagnetBehavior magnetBehavior)
        {
            this.magnetBehavior = magnetBehavior;

            animator = GetComponent<Animator>();

            gameObject.SetActive(false);
        }

        public void PlayAnimation(Vector3 magnetPosition)
        {
            gameObject.SetActive(true);

            transform.position = magnetPosition;

            animator.Play("Appear", -1, 0);
        }

        public void StopAnimation()
        {
            magnetParticleSystem.Stop();

            animator.SetTrigger("Disappear");
        }

        public void ActivateParticle()
        {
            magnetParticleSystem.Play();
        }

        public void OnDisappeared()
        {
            animator.Play("Default", -1, 0);

            gameObject.SetActive(false);
        }
    }
}
