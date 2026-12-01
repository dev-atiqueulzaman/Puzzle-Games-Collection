using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickLevelInteractableObjectData
    {
        [SerializeField] BrickInteractableObjectType type;
        public BrickInteractableObjectType Type => type;

        [SerializeField] GameObject prefab;
        public GameObject Prefab => prefab;

        [SerializeField] BrickFeatureAnnouncementPopupData announcementPopupData;
        public BrickFeatureAnnouncementPopupData AnnouncementPopupData => announcementPopupData;

        private BrickLevelInteractableSave saveData;
        public BrickLevelInteractableSave SaveData => saveData;

        public void Init()
        {
            if (Application.isPlaying)
            {
                saveData = BrickSaveController.GetSaveObject<BrickLevelInteractableSave>(string.Format("interactable_{0}", type));
            }
            else
            {
                saveData = new BrickLevelInteractableSave();
            }
        }
    }
}
