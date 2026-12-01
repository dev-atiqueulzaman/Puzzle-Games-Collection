using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickSavedDataContainer
    {
        [SerializeField] int hash;
        public int Hash => hash;

        [SerializeField] string json;
        public bool Restored { get; set; }

        [System.NonSerialized] BrickISaveObject saveObject;
        public BrickISaveObject SaveObject => saveObject;

        public BrickSavedDataContainer(int hash, BrickISaveObject saveObject)
        {
            this.hash = hash;
            this.saveObject = saveObject;
            Restored = true;
        }

        public void Flush()
        {
            if (saveObject != null) saveObject.Flush();
            if (Restored) json = JsonUtility.ToJson(saveObject);
        }

        public void Restore<T>() where T : BrickISaveObject
        {
            saveObject = JsonUtility.FromJson<T>(json);
            Restored = true;
        }
    }
}