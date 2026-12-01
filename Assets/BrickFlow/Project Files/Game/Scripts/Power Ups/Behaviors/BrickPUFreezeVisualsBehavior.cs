using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow
{
    public class BrickPUFreezeVisualsBehavior : MonoBehaviour
    {
        [SerializeField] Image overlayImage;
        [SerializeField] float fadeInDuration = 0.5f;
        [SerializeField] BrickEase.Type fadeInEasingType = BrickEase.Type.Linear;
        [SerializeField] float fadeOutDuration = 0.5f;
        [SerializeField] BrickEase.Type fadeOutEasingType = BrickEase.Type.Linear;

        [Space]
        [SerializeField] AudioClip freezeSound;

        private Color defaultOverlayColor;

        private BrickTweenCase fadeTweenCase;

        private void Awake()
        {
            defaultOverlayColor = overlayImage.color;
        }

        private void OnDestroy()
        {
            fadeTweenCase.KillActive();
        }

        private void OnEnable()
        {
            BrickPUController.Used += OnPUUsed;
        }

        private void OnDisable()
        {
            BrickPUController.Used -= OnPUUsed;
        }

        private void OnPUUsed(BrickPUType powerUpType)
        {
            if(powerUpType == BrickPUType.FreezeTimer)
            {
                BrickPUBehavior behavior = BrickPUController.GetPowerUpBehavior(powerUpType);
                if(behavior != null)
                {
                    if(freezeSound != null)
                        BrickAudioController.PlaySound(freezeSound);

                    EnableVisuals();

                    BrickPUTimer timer = behavior.GetTimer();
                    timer.OnCompleted(() => DisableVisuals());
                }
            }
        }

        public void EnableVisuals()
        {
            overlayImage.gameObject.SetActive(true);
            overlayImage.color = defaultOverlayColor.SetAlpha(0);

            fadeTweenCase = overlayImage.DOColor(defaultOverlayColor, fadeInDuration).SetEasing(fadeInEasingType);
        }

        public void DisableVisuals()
        {
            fadeTweenCase = overlayImage.DOColor(defaultOverlayColor.SetAlpha(0), fadeOutDuration).SetEasing(fadeOutEasingType).OnComplete(() => 
            {   
                overlayImage.gameObject.SetActive(false); 
            });
        }
    }
}
