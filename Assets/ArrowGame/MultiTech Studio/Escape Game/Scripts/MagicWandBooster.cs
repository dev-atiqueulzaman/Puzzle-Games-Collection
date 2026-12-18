using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MultiTechStudio.EscapeGame
{
    /// <summary>
    /// Magic Wand booster: on activation, auto-executes several correct moves in sequence.
    ///
    /// Deliberately a self-contained sibling to FeatureManager rather than an addition to it, per
    /// the add-only constraint this was built under - reuses existing systems without modifying
    /// any of them:
    ///  - move finding: LevelManager.FindNextRemovableLine() (a new, additive method placed next to
    ///    the existing Hint entry point FindLineCanBeRemove(), which stays untouched).
    ///  - move execution/animation: ArrowInputManager.TryAutoAdvance(ArrowLine) - the same entry
    ///    point the Wrong-Move auto-resolve feature already uses, which itself calls the ordinary
    ///    ArrowLine.TryAdvance() a manual tap would.
    ///  - currency/UI pattern: mirrors FeatureManager's Hint/Grid/Destroyer boosters exactly
    ///    (CanShowX/AddX, PlayerPrefs-backed count, buy-panel with coin + ad options) but as its own
    ///    component with its own fields, so FeatureManager.cs needs no changes at all.
    /// </summary>
    public class MagicWandBooster : MonoBehaviour
    {
        [Header("Booster Bar")]
        [SerializeField] private Button magicWandButton;
        [SerializeField] private TextMeshProUGUI magicWandCountText;
        [Tooltip("Shown instead of magicWandCountText, and magicWandButton made non-interactable, while the Magic Wand booster is FTUE-locked.")]
        [SerializeField] private GameObject magicWandLockedIndicator;
        [SerializeField] private GameObject magicWandCounterParent;
        [Tooltip("Shown instead of magicWandCountText while a subscription grants unlimited boosters.")]
        [SerializeField] private GameObject magicWandInfinityIcon;

        [Header("Visual/Audio Polish")]
        [Tooltip("Cast animation, magic trails, and landing feedback. Auto-found via GetComponent " +
            "if left empty; polish is skipped cleanly (no error) if this is null.")]
        [SerializeField] private MagicWandVFX vfx;
        [Tooltip("While a sequence is running, a screen tap instantly finishes all remaining moves " +
            "(skipping their trail/landing animations only - every move still executes).")]
        [SerializeField] private bool allowSkipAhead = true;

        [Header("Buy Magic Wand UI")]
        [SerializeField] private GameObject buyMagicWandUI;
        [SerializeField] private TextMeshProUGUI magicWandPriceText;
        [SerializeField] private Button buyMagicWandButton;
        [SerializeField] private Button buyMagicWandByAdsButton;
        [SerializeField] private Button closeBuyMagicWandButton;

        [Header("Tuning")]
        [Tooltip("Coin cost to buy 1 Magic Wand charge.")]
        [SerializeField] private int magicWandPrice = 150;
        [Tooltip("How many correct moves one Magic Wand use auto-executes.")]
        [SerializeField, Min(1)] private int movesPerUse = 6;
        [Tooltip("Brief stagger between each back-to-back exit once the simultaneous trail/highlight burst has landed - just enough that SFX/haptics don't all fire on the same frame, not a readable pause.")]
        [SerializeField, Min(0f)] private float delayBetweenMoves = 0.15f;
        [Tooltip("Safety cap on how long to wait for a move's input lock to free up before giving up " +
            "on the sequence. A normal arrow step/exit settles in well under this - this only guards " +
            "against an unexpected stuck lock, so the booster can never soft-lock the board.")]
        [SerializeField, Min(1f)] private float perMoveTimeout = 5f;

        private UiManager uiManager;
        private LevelState previousLevelState;
        private int magicWandCount = 0;
        private bool isRunning = false;

        /// <summary>Read-only so RainbowArrowManager can check it before starting its own chain, without touching this booster's private state.</summary>
        public bool IsRunning => isRunning;

        // Polish-only state - never read by the core sequence's control flow, only by the new
        // trail/skip insertions inside it.
        private bool skipRequested = false;
        private Vector3 lastTrailOrigin;
        private int moveIndexInActivation = 0;

        private const string MagicWandCountKey = "MagicWandCount";

        void Start()
        {
            if (vfx == null) vfx = GetComponent<MagicWandVFX>();

            uiManager = LevelManager.Instance.uiManager;

            magicWandCount = PlayerPrefs.GetInt(MagicWandCountKey, 2);
            UpdateMagicWandCountText();

            //if (magicWandPriceText != null) magicWandPriceText.text = magicWandPrice.ToString();

            magicWandButton?.onClick.AddListener(MagicWandButtonClicked);
            RefreshLockUI();

            buyMagicWandButton?.onClick.AddListener(BuyMagicWandButtonClicked);
            buyMagicWandByAdsButton?.onClick.AddListener(BuyMagicWandByAdsButtonClicked);
            closeBuyMagicWandButton?.onClick.AddListener(CloseBuyMagicWandUI);
        }

        /// <summary>
        /// FTUE lock/unlock UI only - does not touch magicWandCount or any existing button-listener/
        /// UI logic. Fails open (booster treated as unlocked) if FTUEManager.Instance is missing, so
        /// a missing manager can never soft-lock the player. Called by BoosterManager on every level
        /// load, and after the Magic Wand tutorial completes.
        /// </summary>
        public void RefreshLockUI()
        {
            bool unlocked = FTUEManager.Instance == null || FTUEManager.Instance.IsMagicWandUnlocked();

            if (magicWandButton != null) magicWandButton.interactable = unlocked;
            if (magicWandLockedIndicator != null) magicWandLockedIndicator.SetActive(!unlocked);
            if (magicWandCounterParent != null) magicWandCounterParent.SetActive(unlocked);
            if (magicWandCountText != null) magicWandCountText.gameObject.SetActive(unlocked && !false);
        }

        // Unlimited while unlock_everything is active - mirrors FeatureManager's Hint/Grid/Destroyer
        // bypass exactly (see its CanShowHint/Grid/Destroyer for the shared rationale).
        public bool CanShowMagicWand() => false || magicWandCount > 0;

        public void AddMagicWand(int amount = 1)
        {
            magicWandCount += amount;
            PlayerPrefs.SetInt(MagicWandCountKey, magicWandCount);
            PlayerPrefs.Save();
            UpdateMagicWandCountText();
        }

        private void MagicWandButtonClicked()
        {
            if (isRunning) return; // already mid-sequence - ignore extra taps rather than stacking runs

            if (CanShowMagicWand())
            {
                if (!false)
                {
                    magicWandCount--;
                    PlayerPrefs.SetInt(MagicWandCountKey, magicWandCount);
                    PlayerPrefs.Save();
                }
                // Unconditional - see the matching comment in FeatureManager.ShowHint().
                UpdateMagicWandCountText();

                LevelManager.Instance?.NotifyBoosterUsed();
                FirebaseManager.LogEvent("arrow_wand_used");

                FTUEManager.Instance?.CompleteMagicWandTutorial();
                LevelManager.Instance?.HideTutorial();

                StartCoroutine(CastThenRunSequence());
            }
            else
            {
                if (BoosterWallet.TryUse(BoosterWallet.Type.Magnet)) { AddMagicWand(); MagicWandButtonClicked(); } else ShowBuyMagicWandUI();
            }
        }

        /// <summary>
        /// Wraps the existing RunMagicWandSequence() with the cast wind-up, without changing that
        /// method itself: plays the cast animation/SFX first (a real ~0.3-0.4s beat, since it awaits
        /// the animation rather than firing it fire-and-forget), THEN starts the unmodified sequence.
        ///
        /// The whole body runs inside try/finally so isRunning is GUARANTEED to reset even if
        /// something throws partway through (the cast tween, a VFX call, or RunMagicWandSequence
        /// itself) - previously an exception anywhere in that chain would skip RunMagicWandSequence's
        /// own trailing `isRunning = false;` and permanently block every future tap, since
        /// MagicWandButtonClicked's very first check is `if (isRunning) return;`. This is a pure
        /// safety net around the existing flow, not a change to its control flow/timing/order.
        /// </summary>
        private IEnumerator CastThenRunSequence()
        {
            skipRequested = false;
            moveIndexInActivation = 0;

            try
            {
                if (vfx != null && magicWandButton != null)
                {
                    var icon = (RectTransform)magicWandButton.transform;
                    lastTrailOrigin = vfx.GetIconWorldPosition(icon);
                    yield return vfx.PlayCastAnimation(icon);
                }

                yield return RunMagicWandSequence();
            }
            finally
            {
                isRunning = false;
            }
        }

        void Update()
        {
            if (!isRunning || !allowSkipAhead || skipRequested) return;

            if (Input.GetMouseButtonDown(0))
            {
                skipRequested = true;
                return;
            }
            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
            {
                skipRequested = true;
            }
        }

        /// <summary>
        /// Wave-based burst, matching the reference animation: each wave (1) selects as many
        /// currently-removable distinct arrows as it can (up to however many moves are still owed for
        /// this activation) and fires all their trails + gold highlight concurrently, then (2)
        /// executes those exits back-to-back. Phase 2 can't be truly simultaneous - ArrowInputManager's
        /// single ActiveArrow lock (shared, core input-gating infrastructure used by every arrow move
        /// in the game, not something this booster owns) hard-rejects TryAutoAdvance while another
        /// arrow is already active - so exits still execute one at a time, just with the slow "wait
        /// for trail, wait for landing, readable pause" per-move beat removed, since that beat now
        /// happens once per wave instead.
        ///
        /// Looping in waves (rather than selecting all movesPerUse targets in one upfront snapshot)
        /// is what makes this reliably remove exactly movesPerUse arrows: how many arrows are
        /// immediately removable is a snapshot of the CURRENT board, and removing one can open up a
        /// path for another (e.g. an arrow whose exit was blocked by the one that just left). A single
        /// upfront snapshot only ever sees what's removable before anything moves - if the board
        /// happens to offer fewer than movesPerUse simultaneously-removable arrows at that instant
        /// (very common - most boards don't have 5 independent exits free at once), the old
        /// single-snapshot version would stop short and never look again, which is exactly the "picks
        /// 1, sometimes 2, sometimes 3" inconsistency reported. Re-scanning after each wave's removals
        /// settle lets subsequent waves pick up newly-freed arrows, matching the old sequential
        /// version's reliability while still bursting several trails at once whenever the board allows it.
        /// </summary>
        private IEnumerator RunMagicWandSequence()
        {
            isRunning = true;
            SoundManager.Instance?.PlaySound("magicwand");

            var levelManager = LevelManager.Instance;
            var inputManager = ArrowInputManager.Instance;
            if (levelManager == null || inputManager == null) { isRunning = false; yield break; }

            int movesRemaining = movesPerUse;

            while (movesRemaining > 0)
            {
                if (levelManager._spawnedLines.Count == 0) break; // already solved

                // ---- Phase 1: pick up to movesRemaining distinct targets from the CURRENT board. ----
                var targets = new List<ArrowLine>(movesRemaining);
                var picked = new HashSet<ArrowLine>();
                for (int i = 0; i < movesRemaining; i++)
                {
                    if (levelManager._spawnedLines.Count == 0) break;

                    ArrowLine next = levelManager.FindNextRemovableLine(picked);
                    if (next == null) break; // nothing else removable right now

                    targets.Add(next);
                    picked.Add(next);
                }

                if (targets.Count == 0)
                {
                    if (movesRemaining == movesPerUse) // never found even a first move this activation
                        Debug.LogWarning("[MagicWandBooster] No valid move found - stopping sequence early.");
                    break; // board genuinely has nothing removable right now - further waves won't help
                }

                // ---- Phase 2: fire this wave's trail + gold highlight concurrently. ----
                if (vfx != null)
                {
                    int remaining = targets.Count;
                    foreach (ArrowLine t in targets)
                    {
                        int index = moveIndexInActivation++;
                        StartCoroutine(vfx.PlayMoveVFXParallel(lastTrailOrigin, t, index, skipRequested, () => remaining--));
                    }
                    yield return new WaitUntil(() => remaining <= 0);
                }

                // ---- Phase 3: execute this wave's exits back-to-back (still one at a time - see ActiveArrow above). ----
                foreach (ArrowLine t in targets)
                {
                    if (!t) continue; // already gone somehow (e.g. erased by another system) - nothing to do

                    // Wait for the input lock to be free (something else - the player's own tap, a
                    // Wrong-Move auto-resolve - might still be mid-move) before triggering this one, so
                    // TryAutoAdvance doesn't silently no-op because ActiveArrow is already held.
                    yield return WaitForInputLockFree(inputManager);

                    string tName = t.name; // cached: t may be destroyed by the time the log line below runs
                    if (!inputManager.TryAutoAdvance(t))
                    {
                        Debug.LogWarning($"[MagicWandBooster] TryAutoAdvance rejected '{tName}' - skipping it.");
                        continue;
                    }

                    yield return WaitForInputLockFree(inputManager);
                    movesRemaining--;

                    if (levelManager._spawnedLines.Count == 0) break; // solved by that move - stop early

                    yield return SkippableDelay(delayBetweenMoves);
                }
            }

            isRunning = false;
        }

        private IEnumerator WaitForInputLockFree(ArrowInputManager inputManager)
        {
            float waited = 0f;
            while (inputManager.ActiveArrow != null && waited < perMoveTimeout)
            {
                waited += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        /// <summary>Skip-ahead QOL (Step 2E): a normal wait unless skipRequested, in which case it's a no-op.</summary>
        private IEnumerator SkippableDelay(float seconds)
        {
            if (skipRequested) yield break;
            yield return new WaitForSecondsRealtime(seconds);
        }

        #region Buy UI (mirrors FeatureManager's ShowBuyHintUI / BuyHintButtonClicked pattern)

        private void ShowBuyMagicWandUI()
        {
            SoundManager.Instance?.PlaySound("button");

            previousLevelState = LevelManager.Instance.levelState;
            LevelManager.Instance.levelState = LevelState.Paused;

            if (buyMagicWandUI != null) buyMagicWandUI.SetActive(true);
        }

        private void CloseBuyMagicWandUI()
        {
            if (buyMagicWandUI != null) buyMagicWandUI.SetActive(false);

            SoundManager.Instance?.PlaySound("close");
            LevelManager.Instance.levelState = previousLevelState;
        }

        private void BuyMagicWandButtonClicked()
        {
            SoundManager.Instance?.PlaySound("button");

            if (uiManager.coins >= magicWandPrice)
            {
                uiManager.SpendCoins(magicWandPrice);
                AddMagicWand();
                CloseBuyMagicWandUI();
            }
            else
            {
                BoosterWallet.RequestMore(BoosterWallet.Type.Magnet, () => { if (BoosterWallet.TryUse(BoosterWallet.Type.Magnet)) { AddMagicWand(); CloseBuyMagicWandUI(); } });
            }
        }

        private void BuyMagicWandByAdsButtonClicked()
        {
            AdsAdapter.showRewardedVideoWithDelay(() =>
            {
                AddMagicWand(1);
                CloseBuyMagicWandUI();
            });
        }

        #endregion

        private void UpdateMagicWandCountText()
        {
            bool unlimited = false;
            if (magicWandCountText != null)
            {
                magicWandCountText.gameObject.SetActive(!unlimited);
                if (!unlimited) magicWandCountText.text = magicWandCount.ToString();
            }
            if (magicWandInfinityIcon != null) magicWandInfinityIcon.SetActive(unlimited);
        }

        /// <summary>Re-renders the Magic Wand count text with the current subscription state, without
        /// changing the stored count - call this right after a subscription activates or is
        /// cancelled/expires so the display flips between the number and the infinity sign immediately
        /// (SubscriptionManager.ActivateSubscription/ClearSubscription call this).</summary>
        public void RefreshCountText()
        {
            UpdateMagicWandCountText();
        }
    }
}
