using System;
using UnityEngine;
using System.Collections.Generic;

namespace BrickFlow
{
    [Serializable]
    public class BrickGlobalSave
    {
        [SerializeField] BrickSavedDataContainer[] saveObjects;
        private List<BrickSavedDataContainer> saveObjectsList;

        [SerializeField] float gameTime;
        public float GameTime => gameTime + (Time - lastFlushTime);

        [SerializeField] DateTime lastExitTime;
        public DateTime LastExitTime => lastExitTime;

        private float lastFlushTime = 0;

        public float Time { get; set; }

        public void Init(float time)
        {
            if (saveObjects == null)
            {
                saveObjectsList = new List<BrickSavedDataContainer>();
            }
            else
            {
                saveObjectsList = new List<BrickSavedDataContainer>(saveObjects);
            }

            for (int i = 0; i < saveObjectsList.Count; i++)
            {
                saveObjectsList[i].Restored = false;
            }

            Time = time;
            lastFlushTime = Time;
        }

        public void Flush(bool updateLastExitTime)
        {
            saveObjects = saveObjectsList.ToArray();

            for (int i = 0; i < saveObjectsList.Count; i++)
            {
                BrickSavedDataContainer saveObject = saveObjectsList[i];

                saveObject.Flush();
            }

            gameTime += Time - lastFlushTime;

            lastFlushTime = Time;

            if(updateLastExitTime) lastExitTime = DateTime.Now;
        }

        public T GetSaveObject<T>(int hash) where T : BrickISaveObject, new()
        {
            BrickSavedDataContainer container = saveObjectsList.Find((container) => container.Hash == hash);

            if (container == null)
            {
                container = new BrickSavedDataContainer(hash, new T());

                saveObjectsList.Add(container);

            }
            else
            {
                if (!container.Restored) container.Restore<T>();
            }
            return (T)container.SaveObject;
        }

        public T GetSaveObject<T>(string uniqueName) where T : BrickISaveObject, new()
        {
            return GetSaveObject<T>(uniqueName.GetHashCode());
        }

        public T GetSaveObject<T>() where T : BrickISaveObject, new()
        {
            return GetSaveObject<T>(typeof(T).ToString().GetHashCode());
        }

        public void Info()
        {
            foreach (var container in saveObjectsList)
            {
                Debug.Log("Hash: " + container.Hash);
                Debug.Log("Save Object: " + container.SaveObject);
            }
        }
    }
}