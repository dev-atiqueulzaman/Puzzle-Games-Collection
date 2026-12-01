using UnityEngine;

namespace BrickFlow
{
    public class BrickPUHammerBehavior : BrickPUBehavior
    {
        private const string TIMER_UNIQUE_NAME = "hammer";

        [SerializeField] ParticleSystem hitParticle;
        [SerializeField] BrickHammerAnimationBehavior hammerAnimation;
        [SerializeField] AudioClip hammerHitSound;

        public override void Init()
        {
            hammerAnimation.Init(this);
        }

        public override bool Activate()
        {
            return true;
        }

        public override bool ApplyToElement(BrickIClickableObject clickableObject, Vector3 clickPosition)
        {
            if (clickableObject is BrickLevelBlockBehavior levelBlockBehavior)
            {
                if (levelBlockBehavior != null && !levelBlockBehavior.IsCollected)
                {
                    IsBusy = true;

                    BrickLevelController.BrickGameplayTimer.Pause(TIMER_UNIQUE_NAME);

                    Vector3 centerPosition = levelBlockBehavior.transform.position + levelBlockBehavior.Figure.GetHorizontalCenterBounds().center;

                    ParticleSystem.MainModule main = hitParticle.main;
                    main.startColor = levelBlockBehavior.ColorData.Color;

                    levelBlockBehavior.OnBlockCollected();

                    BrickLevelRepresentation levelRepresentation = BrickLevelController.BrickLevelRepresentation;

                    BrickLevelController.OnBlockDestructed(levelBlockBehavior);

                    hammerAnimation.PlayHitAnimation(centerPosition + new Vector3(0, 1.1f, 0), levelBlockBehavior, () =>
                    {
                        hitParticle.gameObject.SetActive(true);
                        hitParticle.transform.position = centerPosition + new Vector3(0, 1.1f, 0);

                        hitParticle.Play();

                        levelBlockBehavior.gameObject.SetActive(false);

                        levelBlockBehavior.DisableEffects();

                        BrickLevelController.BrickGameplayTimer.Resume(TIMER_UNIQUE_NAME);

                        if (levelRepresentation.AllBlocksCleared)
                        {
                            BrickGameController.GameComplete();
                        }

                        BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.blockDestroy);

                        if (hammerHitSound != null)
                        {
                            BrickAudioController.PlaySound(hammerHitSound);
                        }

                        IsBusy = false;
                    });

                    return true;
                }
            }

            return false;
        }

        public override bool IsSelectable() => true;
    }
}
