using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickLevelGateEffectData
    {
        [SerializeField] BrickGateEffectType type;
        public BrickGateEffectType Type => type;

        [SerializeField] BrickGateEffectBehavior behavior;
        public BrickGateEffectBehavior Behavior => behavior;

        [SerializeField] BrickFeatureAnnouncementPopupData announcementPopupData;
        public BrickFeatureAnnouncementPopupData AnnouncementPopupData => announcementPopupData;

        private BrickLevelGateEffectSave saveData;
        public BrickLevelGateEffectSave SaveData => saveData;

        public void Init()
        {
            if (Application.isPlaying)
            {
                saveData = BrickSaveController.GetSaveObject<BrickLevelGateEffectSave>(string.Format("gate_effect_{0}", type));
            }
            else
            {
                saveData = new BrickLevelGateEffectSave();
            }
        }
    }
}