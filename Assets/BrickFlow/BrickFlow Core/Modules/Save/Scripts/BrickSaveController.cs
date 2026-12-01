using System;
using System.Collections;
using UnityEngine;
using System.Threading;

namespace BrickFlow
{
    [BrickStaticUnload]
    public static class BrickSaveController
    {
        private const string SAVE_FILE_NAME = "save";

        private static BrickGlobalSave globalSave;

        private static bool isSaveLoaded;
        public static bool IsSaveLoaded => isSaveLoaded;

        private static bool isSaveRequired;

        public static float GameTime => globalSave.GameTime;

        public static DateTime LastExitTime => globalSave.LastExitTime;

        public static event SimpleCallback OnSaveLoaded;

        public static void Init(float autoSaveDelay, bool clearSave = false, float overrideTime = -1f)
        {
            BrickSerializer.Init();

            GameObject saveCallbackReciever = new GameObject("[SAVE CALLBACK RECIEVER]");
            saveCallbackReciever.hideFlags = HideFlags.HideInHierarchy;

            GameObject.DontDestroyOnLoad(saveCallbackReciever);

            UnityCallbackReciever unityCallbackReciever = saveCallbackReciever.AddComponent<UnityCallbackReciever>();

            if (clearSave)
            {
                InitClear(overrideTime != -1f ? overrideTime : Time.time);
            }
            else
            {
                Load(overrideTime != -1f ? overrideTime : Time.time);
            }

            if (autoSaveDelay > 0)
            {
                // Enable auto-save coroutine
                unityCallbackReciever.StartCoroutine(AutoSaveCoroutine(autoSaveDelay));
            }
        }

        public static void UpdateTime(float time)
        {
            globalSave.Time = time;
        }

        public static T GetSaveObject<T>(int hash) where T : BrickISaveObject, new()
        {
            if (!isSaveLoaded)
            {
                Debug.LogError("Save controller has not been initialized");
                return default;
            }

            return globalSave.GetSaveObject<T>(hash);
        }

        public static T GetSaveObject<T>() where T : BrickISaveObject, new()
        {
            return GetSaveObject<T>(typeof(T).ToString().GetHashCode());
        }

        public static T GetSaveObject<T>(string uniqueName) where T : BrickISaveObject, new()
        {
            return GetSaveObject<T>(uniqueName.GetHashCode());
        }

        private static void InitClear(float time)
        {
            globalSave = new BrickGlobalSave();
            globalSave.Init(time);

            Debug.Log("[Save Controller]: Created clear save!");

            isSaveLoaded = true;
        }

        private static void Load(float time)
        {
            if (isSaveLoaded)
                return;

            // Try to read and deserialize file or create new one
            globalSave = BrickBaseSaveWrapper.ActiveWrapper.Load(SAVE_FILE_NAME);

            globalSave.Init(time);

            Debug.Log("[Save Controller]: Save is loaded!");

            isSaveLoaded = true;

            OnSaveLoaded?.Invoke();
        }

        public static void Save(bool forceSave = false, bool useThreads = true)
        {
            if (!forceSave && !isSaveRequired) return;
            if (globalSave == null) return;

            globalSave.Flush(true);

            BrickBaseSaveWrapper saveWrapper = BrickBaseSaveWrapper.ActiveWrapper;
            if(useThreads && saveWrapper.UseThreads())
            {
                Thread saveThread = new Thread(() => BrickBaseSaveWrapper.ActiveWrapper.Save(globalSave, SAVE_FILE_NAME));
                saveThread.Start();
            }
            else
            {
                BrickBaseSaveWrapper.ActiveWrapper.Save(globalSave, SAVE_FILE_NAME);
            }

            Debug.Log("[Save Controller]: Game is saved!");

            isSaveRequired = false;
        }

        public static void SaveCustom(BrickGlobalSave globalSave)
        {
            if(globalSave != null)
            {
                globalSave.Flush(false);

                BrickBaseSaveWrapper.ActiveWrapper.Save(globalSave, SAVE_FILE_NAME);
            }
        }

        public static void MarkAsSaveIsRequired()
        {
            isSaveRequired = true;
        }

        private static IEnumerator AutoSaveCoroutine(float saveDelay)
        {
            WaitForSeconds waitForSeconds = new WaitForSeconds(saveDelay);

            while (true)
            {
                yield return waitForSeconds;

                Save();
            }
        }

        public static void PresetsSave(string fullFileName)
        {
            globalSave.Flush(false);

            BrickBaseSaveWrapper.ActiveWrapper.Save(globalSave, fullFileName);
        }

        public static void Info()
        {
            globalSave.Info();
        }

        public static void DeleteSaveFile()
        {
            BrickBaseSaveWrapper.ActiveWrapper.Delete(SAVE_FILE_NAME);
        }

        public static BrickGlobalSave GetGlobalSave()
        {
            BrickGlobalSave tempGlobalSave = BrickBaseSaveWrapper.ActiveWrapper.Load(SAVE_FILE_NAME);

            tempGlobalSave.Init(Time.time);

            return tempGlobalSave;
        }

        private static void UnloadStatic()
        {
            globalSave = null;

            isSaveLoaded = false;
            isSaveRequired = false;

            OnSaveLoaded = null;
        }

        private class UnityCallbackReciever : MonoBehaviour
        {
            private void OnDestroy()
            {
#if UNITY_EDITOR
                BrickSaveController.Save(true);
#endif
            }

            private void OnApplicationFocus(bool focus)
            {
#if !UNITY_EDITOR
                if(!focus) BrickSaveController.Save();
#endif
            }
        }
    }
}