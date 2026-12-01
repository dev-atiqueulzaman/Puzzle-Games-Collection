using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    public class BrickPUMagnetBehavior : BrickPUBehavior
    {
        private const string TIMER_UNIQUE_NAME = "magnet";

        [SerializeField] BrickMagnetVisualsBehavior magnetVisuals;
        [SerializeField] float startDelay = 0.8f;

        [Space]
        [SerializeField] float moveSpeed = 0.6f;
        [SerializeField] BrickEase.Type moveEasingType = BrickEase.Type.Linear;
        [SerializeField] BrickEase.Type scaleEasingType = BrickEase.Type.Linear;

        [SerializeField] AudioClip magnetEffectSound;

        private bool isPlaying;

        public override void Init()
        {
            magnetVisuals.Init(this);

            isPlaying = false;
        }

        public override bool ApplyToElement(BrickIClickableObject clickableObject, Vector3 clickPosition)
        {
            if (clickableObject is BrickLevelBlockBehavior levelBlockBehavior)
            {
                if(!levelBlockBehavior.IsCollected)
                {
                    isPlaying = true;
                    IsBusy = true;

                    BrickLevelController.BrickGameplayTimer.Pause(TIMER_UNIQUE_NAME);

                    BrickLevelRepresentation levelRepresentation = BrickLevelController.BrickLevelRepresentation;

                    BrickBlockColor selectedColor = levelBlockBehavior.ColorData.Type;

                    List<BrickLevelBlockBehavior> selectedBlocks = new List<BrickLevelBlockBehavior>();
                    selectedBlocks.Add(levelBlockBehavior);

                    List<BrickLevelBlockBehavior> activeBlocks = levelRepresentation.ActiveBlocks;
                    foreach (BrickLevelBlockBehavior block in activeBlocks)
                    {
                        if (block.ColorData.Type == selectedColor && !block.IsCollected && block != levelBlockBehavior)
                        {
                            selectedBlocks.Add(block);
                        }
                    }

                    Bounds levelBounds = levelRepresentation.LevelBounds;
                    Vector3 magnetPosition = new Vector3(levelBounds.center.x, 1.5f, levelBounds.min.z - 1.0f);

                    magnetVisuals.PlayAnimation(magnetPosition);

                    Vector3 finalPosition = magnetPosition + new Vector3(0, 1f, 1.2f);
                    Vector3 magnetPointPosition = finalPosition + new Vector3(0, 0, 1);

                    int completedElements = 0;
                    float delay = startDelay;
                    foreach (BrickLevelBlockBehavior block in selectedBlocks)
                    {
                        block.OnBlockCollected();
                        block.DisableEffects();

                        BrickLevelController.OnBlockDestructed(block);

                        float distance = Vector3.Distance(block.transform.position, finalPosition);
                        float duration = distance / moveSpeed;

                        block.transform.DOScale(0, duration, delay).SetEasing(scaleEasingType);
                        block.transform.DOBezierMove(finalPosition, magnetPointPosition, duration, delay).SetEasing(moveEasingType).OnComplete(() =>
                        {
                            block.gameObject.SetActive(false);

                            completedElements++;
                            if (completedElements >= selectedBlocks.Count)
                            {
                                magnetVisuals.StopAnimation();

                                isPlaying = false;
                                IsBusy = false;

                                BrickLevelController.BrickGameplayTimer.Resume(TIMER_UNIQUE_NAME);

                                if (levelRepresentation.AllBlocksCleared)
                                {
                                    BrickGameController.GameComplete();
                                }
                            }
                        });

                        if (magnetEffectSound != null)
                        {
                            BrickAudioController.PlaySound(magnetEffectSound);
                        }

                        delay += 0.05f;
                    }

                    return true;
                }
            }

            return false;
        }

        public override bool Activate() => !isPlaying;
        public override bool IsSelectable() => true;
    }
}
