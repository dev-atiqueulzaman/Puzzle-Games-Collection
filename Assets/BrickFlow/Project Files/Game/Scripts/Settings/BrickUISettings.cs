using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BrickFlow
{
    public class BrickUISettings : BrickUIPage, BrickIPopupWindow, BrickIPausePopup
    {
        [BrickBoxGroup("References", "References")]
        [SerializeField] Image backgroundImage;
        [BrickBoxGroup("References", "References")]
        [SerializeField] RectTransform panelRectTransform;
        [BrickBoxGroup("References", "References")]
        [SerializeField] RectTransform contentRectTransform;
        public RectTransform ContentRectTransform => contentRectTransform;

        [BrickBoxGroup("Buttons", "Buttons")]
        [SerializeField] Button closeButton;

        private float fadeIntensity;

        public bool IsOpened => canvas.enabled;

        public override void Init()
        {
            closeButton.onClick.AddListener(OnCloseButtonClicked);
            backgroundImage.AddEvent(EventTriggerType.PointerDown, OnBackgroundClicked);

            fadeIntensity = backgroundImage.color.a;
        }

        public override void PlayShowAnimation()
        {
            RecalculatePanelSize();

            panelRectTransform.anchoredPosition = Vector2.down * 2000;
            panelRectTransform.DOAnchoredPosition(Vector2.zero, 0.3f, unscaledTime: true).SetEasing(BrickEase.Type.SineOut);

            backgroundImage.SetAlpha(0f);
            backgroundImage.DOFade(fadeIntensity, 0.3f, unscaledTime: true).OnComplete(() => 
            {
                BrickUIController.OnPageOpened(this);
            });
        }

        public override void PlayHideAnimation()
        {
            panelRectTransform.DOAnchoredPosition(Vector2.down * 2000, 0.3f, unscaledTime: true).SetEasing(BrickEase.Type.SineIn);

            backgroundImage.DOFade(0f, 0.3f, unscaledTime: true).OnComplete(() =>
            {
                BrickUIController.OnPageClosed(this);
            });
        }

        private void RecalculatePanelSize()
        {
            float height = Mathf.Abs(contentRectTransform.sizeDelta.y);

            int childCount = contentRectTransform.childCount;
            for(int i = 0; i < childCount; i++)
            {
                Transform childTransform = contentRectTransform.GetChild(i);
                if (childTransform != null)
                {
                    BrickSettingsElementsGroup settingsElementsGroup = childTransform.GetComponent<BrickSettingsElementsGroup>();
                    if(settingsElementsGroup != null)
                    {
                        if (settingsElementsGroup.IsGroupActive())
                        {
                            height += ((RectTransform)childTransform).sizeDelta.y;

                            settingsElementsGroup.gameObject.SetActive(true);
                        }
                        else
                        {
                            settingsElementsGroup.gameObject.SetActive(false);
                        }
                    }
                    else
                    {
                        if(childTransform.gameObject.activeSelf)
                        {
                            height += ((RectTransform)childTransform).sizeDelta.y;
                        }
                    }
                }
            }

            panelRectTransform.sizeDelta = new Vector2(panelRectTransform.sizeDelta.x, height);
        }

        public void OnCloseButtonClicked()
        {
            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

            BrickUIController.HidePage<BrickUISettings>();
        }

        private void OnBackgroundClicked(PointerEventData data)
        {
            BrickUIController.HidePage<BrickUISettings>();
        }
    }
}
