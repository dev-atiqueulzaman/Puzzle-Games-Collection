using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow
{
    public class BrickUIRewardsConfirmation : BrickUIPage, BrickIPopupWindow
    {
        [SerializeField] Image backgroundImage;
        [SerializeField] RectTransform rewardsContainerTransform;
        [SerializeField] GridLayoutGroup rewardsGridLayoutGroup;
        [SerializeField] GameObject rewardUIPrefab;
        [SerializeField] TMP_Text tapToClaimText;

        [Space]

        [Space]
        [SerializeField] Sprite defaultRewardSprite;

        [Space]
        [SerializeField] AudioClip displayAudioClip;

        public bool IsOpened => canvas.enabled;

        private SimpleCallback closeCallback;
        private RewardUIData[] rewards;

        private BrickTweenCase fadeTweenCase;

        private float rewardItemScale = 1f;

        public override void Init()
        {
            backgroundImage.AddEvent(UnityEngine.EventSystems.EventTriggerType.PointerUp, (data) => OnCloseButtonClicked());
        }

        public override void PlayShowAnimation()
        {
            float appearanceDelay = 0.1f;

            if (!rewards.IsNullOrEmpty())
            {
                UpdateDynamicSize();

                for (int i = 0; i < rewards.Length; i++)
                {
                    RewardUIData reward = rewards[i];

                    BrickUIRewardPreviewBehavior behavior = reward.Behavior;
                    behavior.transform.localScale = Vector3.one * rewardItemScale;

                    behavior.CanvasGroup.alpha = 0.0f;

                    reward.FadeTweenCase = behavior.CanvasGroup.DOFade(1.0f, 0.45f, appearanceDelay * (i + 1), unscaledTime: true);

                    reward.ScaleTweenCase = behavior.Image.DOScale(1.1f, 0.15f, appearanceDelay * (i + 1), unscaledTime: true).SetEasing(BrickEase.Type.SineOut).OnComplete(() =>
                    {
                        reward.ScaleTweenCase = behavior.Image.DOScale(0.95f, 0.2f, unscaledTime: true).OnComplete(() =>
                        {
                            reward.ScaleTweenCase = behavior.Image.DOScale(1f, 0.1f, unscaledTime: true).SetEasing(BrickEase.Type.SineOut);
                        });
                    });
                }
            }

            float tapTextDelay = rewards.IsNullOrEmpty() ? 0f : appearanceDelay * rewards.Length + 0.5f;

            tapToClaimText.color = tapToClaimText.color.SetAlpha(0f);
            fadeTweenCase = tapToClaimText.DOFade(1f, 0.2f, tapTextDelay, unscaledTime: true).SetEasing(BrickEase.Type.CubicInOut);

            if(displayAudioClip != null)
                BrickAudioController.PlaySound(displayAudioClip);

            BrickUIController.OnPageOpened(this);
        }

        public void UpdateDynamicSize()
        {
            if (rewards.Length <= 6)
            {
                rewardsGridLayoutGroup.cellSize = new Vector2(300f, 300f);
                rewardItemScale = 1f;
            }
            else
            {
                rewardsGridLayoutGroup.cellSize = new Vector2(200f, 200f);
                rewardItemScale = 0.8f;
            }
        }

        public override void PlayHideAnimation()
        {
            float animationDuration = 0f;

            if (!rewards.IsNullOrEmpty())
            {
                animationDuration = 0.3f;

                for (int i = 0; i < rewards.Length; i++)
                {
                    RewardUIData reward = rewards[i];

                    BrickUIRewardPreviewBehavior behavior = reward.Behavior;
                    behavior.CanvasGroup.alpha = 1f;

                    reward.FadeTweenCase = behavior.CanvasGroup.DOFade(0f, 0.28f, unscaledTime: true);

                    reward.ScaleTweenCase = behavior.Image.DOScaleY(1.1f, 0.05f, 0.1f, unscaledTime: true).SetEasing(BrickEase.Type.SineIn).OnComplete(() =>
                    {
                        reward.ScaleTweenCase = behavior.Image.DOScaleY(0f, 0.15f, unscaledTime: true).SetEasing(BrickEase.Type.SineOut);
                    });
                }
            }

            Tween.DelayedCall(animationDuration, () =>
            {
                closeCallback?.Invoke();
                BrickUIController.OnPageClosed(this);
            }, unscaledTime: true);
        }

        private void OnDestroy()
        {
            fadeTweenCase.KillActive();

            if(!rewards.IsNullOrEmpty())
            {
                foreach (RewardUIData reward in rewards)
                {
                    reward?.Destroy();
                }
            }
        }

        public static bool Display(List<BrickIRewardPreview> previews, SimpleCallback closeCallback = null)
        {
            if (previews.IsNullOrEmpty())
                return false;

            BrickUIRewardsConfirmation rewardsConfirmation = BrickUIController.GetPage<BrickUIRewardsConfirmation>();
            if (rewardsConfirmation != null)
            {
                rewardsConfirmation.closeCallback = closeCallback;

                RewardUIData[] oldRewards = rewardsConfirmation.rewards;
                if (!oldRewards.IsNullOrEmpty())
                {
                    foreach (RewardUIData reward in oldRewards)
                    {
                        reward?.Destroy();
                    }
                }

                previews = previews.OrderBy(x => x.SortingOrder).ToList();

                RewardUIData[] newRewards = new RewardUIData[previews.Count];
                for (int i = 0; i < newRewards.Length; i++)
                {
                    BrickIRewardPreview preview = previews[i];

                    GameObject uiPrefab = preview.GetCustomUIPrefab();
                    if (uiPrefab == null)
                        uiPrefab = rewardsConfirmation.rewardUIPrefab;

                    GameObject uiObject = Instantiate(uiPrefab, rewardsConfirmation.rewardsContainerTransform);
                    uiObject.transform.ResetLocal();

                    BrickUIRewardPreviewBehavior previewBehavior = uiObject.GetComponent<BrickUIRewardPreviewBehavior>();
                    previewBehavior.Init(preview, rewardsConfirmation.defaultRewardSprite);

                    newRewards[i] = new RewardUIData(previewBehavior, preview);
                }

                rewardsConfirmation.rewards = newRewards;

                BrickUIController.ShowPage<BrickUIRewardsConfirmation>();

                return true;
            }

            return false;
        }

        private void OnCloseButtonClicked()
        {
            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

            BrickUIController.HidePage(this);
        }

        public class RewardUIData
        {
            public readonly BrickUIRewardPreviewBehavior Behavior;
            public readonly BrickIRewardPreview Preview;

            public BrickTweenCase FadeTweenCase;
            public BrickTweenCase ScaleTweenCase;

            public RewardUIData(BrickUIRewardPreviewBehavior behavior, BrickIRewardPreview preview)
            {
                Behavior = behavior;
                Preview = preview;
            }

            public void Destroy()
            {
                if (Behavior != null && Behavior.gameObject != null)
                    GameObject.Destroy(Behavior.gameObject);

                FadeTweenCase.KillActive();
                ScaleTweenCase.KillActive();
            }
        }
    }
}
