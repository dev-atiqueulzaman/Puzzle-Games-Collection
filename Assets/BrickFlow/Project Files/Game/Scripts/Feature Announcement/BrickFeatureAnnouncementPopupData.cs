#pragma warning disable 0649

using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickFeatureAnnouncementPopupData
    {
        [SerializeField] bool showAnnouncementPopup;
        public bool ShowAnnouncementPopup => showAnnouncementPopup;

        [SerializeField] Sprite previewSprite;
        public Sprite PreviewSprite => previewSprite;

        [SerializeField] string description;
        public string Description => description;
    }
}
