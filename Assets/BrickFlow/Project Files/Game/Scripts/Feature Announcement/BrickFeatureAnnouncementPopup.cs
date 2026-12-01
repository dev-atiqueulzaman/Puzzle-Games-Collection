#pragma warning disable 0649

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow
{
    public class BrickFeatureAnnouncementPopup : BrickUIPage, BrickIPopupWindow, BrickIPausePopup
    {
        [SerializeField] RectTransform safeAreaTransform;

        [Space]
        [SerializeField] TMP_Text titleText;
        [SerializeField] Transform shinesHolderTransform;
        [SerializeField] Image previewImage;
        [SerializeField] TMP_Text descriptionText;
        [SerializeField] TMP_Text actionText;

        [Space(5)]
        [SerializeField] Button closeButton1;
        [SerializeField] Button closeButton2;

        public bool IsOpened => canvas.enabled;

        private List<BrickFeatureAnnouncementPopupData> activeFeatures;
        private int pageIndex = 0;

        private static List<BrickFeatureAnnouncementPopupData> newFeatures = new List<BrickFeatureAnnouncementPopupData>();

        public override void Init()
        {
            closeButton1.onClick.AddListener(ClosePanel);
            closeButton2.onClick.AddListener(ClosePanel);

            BrickNotchSaveArea.RegisterRectTransform(safeAreaTransform);
        }

        public override void PlayShowAnimation()
        {
            if (newFeatures.IsNullOrEmpty())
                return;

            activeFeatures = new List<BrickFeatureAnnouncementPopupData>();
            foreach (BrickFeatureAnnouncementPopupData feature in newFeatures)
            {
                activeFeatures.Add(feature);
            }
            newFeatures.Clear();

            pageIndex = 0;

            PreparePage(pageIndex);

            BrickUIController.OnPageOpened(this);
        }

        public override void PlayHideAnimation()
        {
            titleText.transform.DOScale(0f, 0.25f, unscaledTime: true).SetEasing(BrickEase.Type.CubicIn);

            previewImage.transform.DOScale(0f, 0.25f, 0.1f, unscaledTime: true).SetEasing(BrickEase.Type.CubicIn);

            shinesHolderTransform.transform.DOScale(0f, 0.25f, 0f, unscaledTime: true).SetEasing(BrickEase.Type.CubicIn);

            descriptionText.DOFade(0f, 0.25f, 0.15f, unscaledTime: true).SetEasing(BrickEase.Type.CubicIn);

            Tween.DelayedCall(0.4f, () =>
            {
                BrickUIController.OnPageClosed(this);
            }, unscaledTime: true);
        }

        private void PreparePage(int index)
        {
            if (!activeFeatures.IsInRange(index))
                return;

            closeButton1.interactable = false;
            closeButton2.interactable = false;

            BrickFeatureAnnouncementPopupData featureData = activeFeatures[index];

            previewImage.sprite = featureData.PreviewSprite;
            descriptionText.text = featureData.Description;

            titleText.transform.localScale = Vector3.zero;
            titleText.transform.DOScale(1.0f, 0.25f, 0.4f, unscaledTime: true).SetEasing(BrickEase.Type.BackOut);

            previewImage.transform.localScale = Vector3.zero;
            previewImage.transform.DOScale(1.0f, 0.25f, 0.65f, unscaledTime: true).SetEasing(BrickEase.Type.BackOut);

            shinesHolderTransform.transform.localScale = Vector3.zero;
            shinesHolderTransform.transform.DOScale(1.0f, 0.5f, 0.8f, unscaledTime: true).SetEasing(BrickEase.Type.BackOut);

            descriptionText.color = descriptionText.color.SetAlpha(0);
            descriptionText.DOFade(1f, 0.5f, 0.8f, unscaledTime: true).SetEasing(BrickEase.Type.SineIn).OnComplete(() =>
            {
                closeButton1.interactable = true;
                closeButton2.interactable = true;
            });
        }

        public void ClosePanel()
        {
            pageIndex++;

            if (pageIndex >= activeFeatures.Count)
            {
                BrickUIController.HidePage<BrickFeatureAnnouncementPopup>();
            }
            else
            {
                PreparePage(pageIndex);
            }

            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);
        }

        public static void ShowAnnouncementIfExists()
        {
            if (newFeatures.IsNullOrEmpty())
                return;

            BrickUIController.ShowPage<BrickFeatureAnnouncementPopup>();
        }

        public static void RegisterFeature(BrickFeatureAnnouncementPopupData feature)
        {
            if (!Application.isPlaying || !feature.ShowAnnouncementPopup)
                return;

            newFeatures.Add(feature);
        }
    }
}
