#pragma warning disable 0649

using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickLevelBlockEffectData
    {
        [SerializeField] BrickBlockEffectType type;
        public BrickBlockEffectType Type => type;

        [SerializeField] BrickBlockEffectBehavior behavior;
        public BrickBlockEffectBehavior Behavior => behavior;

        [SerializeField] BrickFeatureAnnouncementPopupData announcementPopupData;
        public BrickFeatureAnnouncementPopupData AnnouncementPopupData => announcementPopupData;

        private BrickLevelBlockEffectSave saveData;
        public BrickLevelBlockEffectSave SaveData => saveData;

        public void Init()
        {
            if(Application.isPlaying)
            {
                saveData = BrickSaveController.GetSaveObject<BrickLevelBlockEffectSave>(string.Format("effect_{0}", type));
            }
            else
            {
                saveData = new BrickLevelBlockEffectSave();
            }
        }
    }
}
