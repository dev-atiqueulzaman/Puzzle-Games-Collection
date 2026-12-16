using UnityEngine;

namespace MultiTechStudio.EscapeGame
{
    /// <summary>
    /// Single source of truth for booster unlock/tutorial progression. A strictly ordered stage
    /// enum, persisted as one PlayerPrefs int (matching every other manager's own-key convention -
    /// there is no central save system in this project). Ordinal comparison means reaching
    /// `Complete` automatically satisfies every earlier `>=` unlock/tutorial check with no
    /// special-casing.
    ///
    /// The stage only ever advances (see AdvanceTo) - safe to call every unlock/complete method
    /// repeatedly, from any level load or booster use, without ever downgrading progression.
    /// </summary>
    public enum FTUEStage
    {
        None = 0,
        CoreTutorialComplete = 1,
        HintUnlocked = 2,
        HintTutorialComplete = 3,
        EraserUnlocked = 4,
        EraserTutorialComplete = 5,
        MagicWandUnlocked = 6,
        MagicWandTutorialComplete = 7,
        Complete = 8
    }

    public class FTUEManager : MonoBehaviour
    {
        public static FTUEManager Instance { get; private set; }

        private const string FTUEStageKey = "FTUEStage";

        [Header("Booster Unlock Levels")]
        [Tooltip("Player-facing level number (the 'Level N' shown in the UI) at which the Hint booster unlocks. Also the level its one-time tutorial triggers on.")]
        [SerializeField, Min(1)] private int hintUnlockLevel = 2;
        [Tooltip("Player-facing level number at which the Eraser booster unlocks.")]
        [SerializeField, Min(1)] private int eraserUnlockLevel = 4;
        [Tooltip("Player-facing level number at which the Magic Wand booster unlocks.")]
        [SerializeField, Min(1)] private int magicWandUnlockLevel = 7;

        // currentLevelIndex is 0-based; the Inspector fields above are the 1-based "Level N" a
        // designer thinks in, so every comparison against currentLevelIndex converts here, in one
        // place, rather than requiring every caller to remember to subtract 1.
        public int HintUnlockLevelIndex => hintUnlockLevel - 1;
        public int EraserUnlockLevelIndex => eraserUnlockLevel - 1;
        public int MagicWandUnlockLevelIndex => magicWandUnlockLevel - 1;

        private FTUEStage stage;

        void Awake()
        {
            Instance = this;
            stage = (FTUEStage)PlayerPrefs.GetInt(FTUEStageKey, (int)FTUEStage.None);
        }

        private void AdvanceTo(FTUEStage newStage)
        {
            if (newStage <= stage) return;
            stage = newStage;
            PlayerPrefs.SetInt(FTUEStageKey, (int)stage);
            PlayerPrefs.Save();
        }

        private int CurrentLevelIndex => LevelManager.Instance != null ? LevelManager.Instance.currentLevelIndex : 0;

        public bool IsHintUnlocked() => stage >= FTUEStage.HintUnlocked || CurrentLevelIndex >= HintUnlockLevelIndex;
        public bool IsEraserUnlocked() => stage >= FTUEStage.EraserUnlocked || CurrentLevelIndex >= EraserUnlockLevelIndex;
        public bool IsMagicWandUnlocked() => stage >= FTUEStage.MagicWandUnlocked || CurrentLevelIndex >= MagicWandUnlockLevelIndex;

        /// <summary>True once the first gameplay (Core) tutorial is done.
        public bool IsCoreTutorialCompleted() => stage >= FTUEStage.CoreTutorialComplete;

        public bool IsHintTutorialCompleted() => stage >= FTUEStage.HintTutorialComplete;
        public bool IsEraserTutorialCompleted() => stage >= FTUEStage.EraserTutorialComplete;
        public bool IsMagicWandTutorialCompleted() => stage >= FTUEStage.MagicWandTutorialComplete;

        public void UnlockHint() => AdvanceTo(FTUEStage.HintUnlocked);
        public void UnlockEraser() => AdvanceTo(FTUEStage.EraserUnlocked);
        public void UnlockMagicWand() => AdvanceTo(FTUEStage.MagicWandUnlocked);

        public void CompleteCoreTutorial() => AdvanceTo(FTUEStage.CoreTutorialComplete);
        public void CompleteHintTutorial() => AdvanceTo(FTUEStage.HintTutorialComplete);
        public void CompleteEraserTutorial() => AdvanceTo(FTUEStage.EraserTutorialComplete);
        public void CompleteMagicWandTutorial() => AdvanceTo(FTUEStage.MagicWandTutorialComplete);

        /// <summary>
        /// The one place that checks the current level against the Inspector-configurable unlock
        /// levels above and unlocks accordingly. Called by BoosterManager on every level load -
        /// idempotent (see AdvanceTo), so re-checking every load is always safe.
        /// </summary>
        public void CheckLevelUnlocks(int levelIndex)
        {
            if (levelIndex >= HintUnlockLevelIndex) UnlockHint();
            if (levelIndex >= EraserUnlockLevelIndex) UnlockEraser();
            if (levelIndex >= MagicWandUnlockLevelIndex) UnlockMagicWand();
        }
    }
}
