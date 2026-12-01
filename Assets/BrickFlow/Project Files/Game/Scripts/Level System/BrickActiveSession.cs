#pragma warning disable 0649

using UnityEngine;

namespace BrickFlow
{
    [BrickStaticUnload]
    public class BrickActiveSession
    {
        private readonly BrickLevelSave levelSave;

        public BrickLevelSave Save => levelSave;

        public int DisplayLevelIndex => levelSave.DisplayLevelIndex;
        public int LevelIndex => levelSave.RealLevelIndex;
        public int MaxReachedLevelIndex => levelSave.MaxReachedLevelIndex;

        public bool FirstStart => levelSave.FirstStart;
        public bool FirstTimeCompletedLevel => levelSave.CompletedLevelIndex < levelSave.DisplayLevelIndex;

        private BrickLevelData levelData;
        public BrickLevelData BrickLevelData => levelData;

        private static BrickActiveSession currentSession;
        public static BrickActiveSession Current
        {
            get
            {
                if (currentSession == null)
                    currentSession = new BrickActiveSession();

                return currentSession;
            }
        }

        public BrickActiveSession()
        {
            levelSave = BrickSaveController.GetSaveObject<BrickLevelSave>();
        }

        public void OnLevelStarted(BrickLevelData levelData)
        {
            this.levelData = levelData;

            levelSave.FirstStart = false;
        }

        public void OnLevelCompleted()
        {
            levelSave.IsPlayingRandomLevel = false;
            levelSave.LastPlayerLevelIndex = -1;

            if (FirstTimeCompletedLevel)
            {
                levelSave.CompletedLevelIndex = levelSave.RealLevelIndex;
            }
        }

        public static void SetEditorLevelIndex(int levelIndex)
        {
            if(Application.isPlaying)
            {
                BrickActiveSession activeSession = Current;
                activeSession.SetLevelIndex(levelIndex);

                return;
            }

#if UNITY_EDITOR
            BrickGlobalSave globalSave = BrickSaveController.GetGlobalSave();

            BrickLevelSave editorLevelSave = globalSave.GetSaveObject<BrickLevelSave>();
            editorLevelSave.DisplayLevelIndex = levelIndex;
            editorLevelSave.FirstStart = true;

            if (levelIndex > editorLevelSave.MaxReachedLevelIndex)
            {
                editorLevelSave.MaxReachedLevelIndex = levelIndex;
            }

            BrickSaveController.SaveCustom(globalSave);
#endif
        }

        public void SetLevelIndex(int levelNumber)
        {
            if(levelSave.DisplayLevelIndex != levelNumber)
                levelSave.IsPlayingRandomLevel = false;

            levelSave.DisplayLevelIndex = levelNumber;
            levelSave.FirstStart = true;

            if (levelNumber > levelSave.MaxReachedLevelIndex)
            {
                levelSave.MaxReachedLevelIndex = levelNumber;
            }
        }

        public int GetLevelIndex(int levelIndex)
        {
            int realLevelIndex;
            if (levelSave.IsPlayingRandomLevel && levelIndex == levelSave.DisplayLevelIndex && levelSave.RealLevelIndex != -1)
            {
                realLevelIndex = levelSave.RealLevelIndex;
            }
            else
            {
                realLevelIndex = BrickLevelController.BrickLevelDatabase.GetRandomLevelIndex(levelIndex, levelSave.LastPlayerLevelIndex, false);

                levelSave.LastPlayerLevelIndex = realLevelIndex;
                levelSave.RealLevelIndex = realLevelIndex;

                if (realLevelIndex != levelIndex)
                {
                    levelSave.IsPlayingRandomLevel = true;
                }
            }

            return realLevelIndex;
        }

        private static void UnloadStatic()
        {
            currentSession = null;
        }
    }
}