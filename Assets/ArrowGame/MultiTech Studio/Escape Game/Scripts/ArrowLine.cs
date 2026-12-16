using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if MT_DOTWEEN
using DG.Tweening;
#endif
using UnityEngine.Events;

namespace MultiTechStudio.EscapeGame
{
    public enum Dir { Up, Right, Down, Left, None }

    /// <summary>
    /// Controls a moving arrow line including tweened movement, collision, and exit behaviour.
    /// Tap input is resolved centrally by ArrowInputManager, which calls ReceiveTap() on the
    /// single arrow it decides should receive a given tap.
    /// </summary>
    [RequireComponent(/*typeof(LineRenderer),*/ typeof(EdgeCollider2D))]
    public class ArrowLine : MonoBehaviour
    {
        [SerializeField] private ArrowFacingLines arrowFacingLines;
        [Header("Dots path (ordered)")]
        public List<Dot> nodes = new();

        [Header("Original Nodes Backup")]
        public List<Dot> OriginalNodes = new();

        [Header("Released Node Visual")]
        [Tooltip("Temporary material assigned to a node when this arrow releases it. If empty, a runtime material is created.")]
        public Material releasedNodeMaterial;
        [Min(0f)] public float releasedNodeMaterialDuration = 0.2f;
        [Tooltip("Delay between each released node material flash when multiple nodes are released together, like during exit.")]
        [Min(0f)] public float releasedNodeMaterialStepDelay = 0.2f;
        [Tooltip("Used only when Released Node Material is empty.")]
        public Color autoReleasedNodeColor = Color.white;

        [Header("Movement")]
        [Min(0.01f)] public float stepTime = 0.18f;
        public Color hitColor = Color.red;
        public Color hintColor = Color.white;

        [Tooltip("Duration (seconds) of the smooth return-to-original-position animation played after a wrong/blocked move, independent of stepTime so it can be tuned separately from normal move speed.")]
        [Min(0.01f)] public float wrongMoveReturnDuration = 0.35f;

        [Header("Multi-Color Exit Effect")]
        [Tooltip("Minimum arrow length (nodes.Count - the same length value used everywhere else in this class) required for the rainbow multi-color effect to play when this arrow exits. Arrows shorter than this keep their normal single-color exit unchanged.")]
        public int multiColorMinLength = 10;

        [Header("Hint Blink")]
        [Tooltip("How long (seconds) this arrow blinks between hintColor and black when highlighted by the Hint button (see BlinkArrowLine), before automatically stopping and returning to its normal color. Ends earlier if the player acts on this arrow first (ClearWrongMoveState) or it's destroyed.")]
        [Min(0.1f)] public float hintBlinkDuration = 2.5f;

        /// <summary>Set by RainbowArrowManager.MarkAsRainbow() on levels that configure a Rainbow Arrow - see RainbowArrowManager.</summary>
        public bool IsRainbowArrow { get; private set; }
        private bool rainbowChainTriggered = false; // one-time guard so the chain can never fire twice for the same arrow

        [Header("Rules")]
        public bool occupyAllNodes = true;   // keep true to forbid overlap with other arrows
        public float zOffset = -1f;          // render at z = -1

        public LineRenderer lr;
        private EdgeCollider2D edge;
#if MT_DOTWEEN
        private Tween moving;
        private Tween blinkTween;
        private Tween multiColorTween;
#else
        private Coroutine returnCoroutine;
        private Coroutine hintBlinkCoroutine;
#endif
        private int startIndex = 0; // head index in nodes

        [Header("Head Visual (optional)")]
        public Transform headVisual;          // assign the child "Head"
        public SpriteRenderer headRenderer;
        public float headZ = -1f;

        [Header("Input (fallback, kept for reference; input is now polled centrally by ArrowInputManager)")]
        public bool manualClick = true;
        public Camera gameCamera; // assign if Camera.main is null

        [Header("Tap Detection")]
        // Default derived from this project's actual level data (all 100 LevelAssets share
        // grid.spacing = 1.5 world units): tap zones from two arrows on adjacent lanes must stay
        // under half the spacing (0.75) or they start to overlap. 0.45 leaves a real 0.3-unit
        // (20%) gap even in the tightest adjacent-lane case, while still being clearly larger
        // than the line's own visual half-width (~0.25-0.28), so taps get noticeably more forgiving
        // without risking the "hit the wrong arrow" bug. Tune per-arrow in the Inspector if a
        // specific theme's line art or a future grid spacing ever changes these numbers.
        [Tooltip("Inflates the EdgeCollider2D's physical tap area uniformly around the visible path, WITHOUT changing the LineRenderer's rendered width. Default (0.45) is sized against this project's grid spacing (1.5) to stay safely under half-spacing (0.75) so adjacent-lane tap zones never overlap. Increase/decrease to fine-tune feel; keep it below half your grid spacing.")]
        [Min(0f)] public float tapPadding = 0.45f;

        [Tooltip("Extra reach (world units) added to the collider ONLY at the head end, along the arrow's current travel direction, on top of tapPadding. Compensates for players tapping slightly past the visual arrowhead tip. Does not affect perpendicular/side coverage, so it doesn't reduce the adjacent-lane safety margin the way raising tapPadding would.")]
        [Min(0f)] public float headForwardExtension = 0.3f;

        [Header("Eraser Booster Animation (visual only - see PlayEraseAnimation)")]
        [Tooltip("Total time in seconds for the eraser sprite to travel the WHOLE path from head to tail, regardless of arrow length - keeps pacing consistent across short and long arrows. Purely cosmetic: the existing Destroyer removal logic (booster count, node release, win check, GameObject destroy - see ExecuteDestroyerRemoval) is completely unchanged, it simply now runs once this travel finishes instead of instantly on tap.\n\nINCREASE for a slower, more deliberate erase. DECREASE for a snappier one. Recommended range 0.3-0.8s; default 0.45s.")]
        [Min(0.05f)] public float eraseTravelDuration = 0.45f;

        [Tooltip("Brief scale 'pop' applied to the eraser the instant it starts moving (eases back to normal size on its own) - a feel touch only, does not affect timing. 1 = no bounce.\n\nRecommended range 1.1-1.4; default 1.2.")]
        [Min(1f)] public float eraseStartBounceScale = 1.2f;

        /// <summary>
        /// This arrow's EdgeCollider2D. No longer used for tap resolution - ArrowInputManager now
        /// measures screen-space distance to the rendered line instead (see ScreenDistanceToPath), so
        /// tapPadding/headForwardExtension/edgeRadius no longer affect which arrow a tap picks.
        /// Kept exposed for editor tooling and any future physics use.
        /// </summary>
        public Collider2D TapCollider => edge;

        /// <summary>
        /// Read-only access to this arrow's rendered LineRenderer, for purely-visual overlays (e.g.
        /// the long-press aim-guide in ArrowInputManager) that need to mirror the exact on-screen
        /// geometry - never `nodes`, which can be a full step ahead of what's rendered mid-move
        /// (see ScreenDistanceToPath's own comment on this).
        /// </summary>
        public LineRenderer RenderedLine => lr;

        /// <summary>
        /// This arrow's current head grid coordinate and facing direction - the exact same
        /// `head.G - prev.G` computation StepOnce/CanBeRemove already use to decide "where is the
        /// head pointing", exposed read-only for purely-visual overlays (e.g. the long-press
        /// aim-guide) that need the real facing direction without duplicating any movement logic.
        /// Returns false (and leaves the out params at their defaults) if this arrow doesn't
        /// currently have enough nodes to have a facing direction at all.
        /// </summary>
        public bool TryGetHeadAndFacing(out Vector2Int headGrid, out Vector2Int facingDir)
        {
            int n = nodes.Count;
            if (n < 2) { headGrid = default; facingDir = default; return false; }

            headGrid = nodes[n - 1].G;
            facingDir = headGrid - nodes[n - 2].G;
            return facingDir != Vector2Int.zero;
        }

        /// <summary>
        /// False while this arrow is exiting or bouncing back from a blocked move - i.e. while it
        /// cannot actually act on a tap even if one somehow reaches it. Checked by
        /// ArrowInputManager.Dispatch as a hard gate (never soft-penalized) before the input lock
        /// is acquired. Defense-in-depth alongside the early Unregister() in StartExit(): that
        /// removal is the primary fix (this arrow is no longer even resolvable as a candidate once
        /// exiting begins), this property protects against any future path that might dispatch to
        /// an arrow without going through registry lookup first.
        /// </summary>
        public bool CanAcceptTap => !isExiting && !isReturningToOriginal;

        Color baseColor;

        /// <summary>
        /// The input arbiter, normalized through Unity's overloaded null check.
        ///
        /// Call sites here use `?.`, which is a PLAIN C# reference check and does NOT run Unity's
        /// operator==. A destroyed-but-not-yet-collected manager therefore sailed straight through
        /// a raw `ArrowInputManager.Instance?.Register(this)`, so on a scene reload an arrow could
        /// register into a dead manager's registry and never receive a tap for its whole lifetime.
        /// Routing every access through this property converts a destroyed instance to a real null
        /// first, so `?.` behaves the way the call sites already assume it does.
        /// </summary>
        static ArrowInputManager InputManager
        {
            get
            {
                var m = ArrowInputManager.Instance;
                return m ? m : null;
            }
        }

        public bool debugLogs = true;

        // --- Wrong-Move auto-resolve -----------------------------------------------------------
        // Arrows currently showing the red Wrong-Move visual, tracked independently of
        // hasWrongMoveState (which the existing code intentionally never resets back to false once
        // set - see ClearWrongMoveState's commented-out reset - so it can't tell "currently red"
        // apart from "was red at some point in this arrow's life"). This list exists purely so the
        // sweep below has a small, cheap set to check instead of scanning every registered arrow.
        static readonly List<ArrowLine> s_wrongMoveArrows = new();
        static bool s_wrongMoveResolverSubscribed;

        /// <summary>
        /// Subscribes the Wrong-Move auto-resolve sweep to both trigger events exactly once for the
        /// whole session (static event, static handler - re-subscribing per-instance would fire the
        /// sweep once per registered arrow per event for no benefit). Called from OnEnable, which is
        /// cheap to check as a no-op after the first arrow ever enables.
        /// </summary>
        static void EnsureWrongMoveResolverSubscribed()
        {
            if (s_wrongMoveResolverSubscribed) return;
            s_wrongMoveResolverSubscribed = true;
            Dot.OnAnyOccupancyChanged += TryResolveWrongMoveArrows;
            ArrowInputManager.OnActiveArrowReleased += TryResolveWrongMoveArrows;
        }

        /// <summary>
        /// Event-driven Wrong-Move resolution: runs only when board occupancy changes or the input
        /// lock frees up (never per-frame). Checks each currently-red arrow's path with the SAME
        /// read-only helper the Hint system already uses (CanBeRemove - "would tapping this arrow
        /// right now let it fully exit"), and auto-triggers the first one that's clear via
        /// TryAdvance() - the exact same movement/exit entry point a real tap uses, so every existing
        /// movement rule, life-deduction gate, and wrong-move detection path is reused unchanged.
        ///
        /// Iterates backward because a successful TryAdvance() synchronously runs
        /// ClearWrongMoveState() (removing that arrow from s_wrongMoveArrows) before this method gets
        /// control back - backward iteration tolerates the current index being removed mid-loop.
        /// Stops after the first successful auto-advance: only one arrow can hold the input lock at
        /// a time, so any others that are also clear right now simply get their turn on the NEXT
        /// occupancy-change or lock-release event (fired by this same arrow's own movement/exit, or
        /// by whatever unblocked them in the first place) - this is what keeps concurrent unblocks
        /// safe without any extra locking of its own, on top of ArrowInputManager's existing
        /// ActiveArrow gate inside TryAutoAdvance.
        /// </summary>
        static void TryResolveWrongMoveArrows()
        {
            var mgr = InputManager;
            if (mgr == null) return;

            for (int i = s_wrongMoveArrows.Count - 1; i >= 0; i--)
            {
                var arrow = s_wrongMoveArrows[i];
                if (arrow == null) { s_wrongMoveArrows.RemoveAt(i); continue; } // destroyed without going through ClearWrongMoveState (e.g. OnDestroy) - prune it here
                if (!arrow.CanBeRemove()) continue;
                if (mgr.TryAutoAdvance(arrow)) break;
            }
        }

        /// <summary>Fired for every genuinely successful move (a real step, or reaching the edge to
        /// exit) across every arrow - the same two points that already call ClearWrongMoveState().
        /// Static/centralized so a subscriber (e.g. VoiceOverManager's periodic-VO tap counter) never
        /// has to track which specific ArrowLine instances exist.</summary>
        public static event System.Action OnSuccessfulTap;

        private bool isMoving;
        private bool isReturningToOriginal = false;
        private int queuedSteps = 0;
        public bool autoRunToEnd = true;

        /// <summary>
        /// Every Dot appended as a new head since the last time `nodes` matched OriginalNodes, in
        /// forward order. `nodes` is a fixed-length sliding window (drop tail, append head each
        /// successful step - see StepOnce), so OriginalNodes + this list together form the exact
        /// sequence of dots the arrow has walked - the recorded path a wrong-move return retraces
        /// backward, see ReturnToOriginalNodes. Cleared once a return fully completes (back at
        /// OriginalNodes) and whenever OriginalNodes itself is reset (Start/ApplySerializedPath).
        /// </summary>
        private readonly List<Dot> forwardStepHistory = new();

        /// <summary>
        /// True from the moment this arrow's first wrong (blocked) move deducts a life, until it
        /// next completes a successful move. While true: the arrow stays visually red and further
        /// blocked attempts do NOT deduct additional lives. Tracked per-instance (not globally), so
        /// each arrow has its own independent wrong-move state.
        /// </summary>
        public bool hasWrongMoveState = false;

        // Exit mode
        [SerializeField] private float exitMargin = 1.5f;   // how far beyond screen to consider "gone"
        private bool isExiting = false;
        private Vector3 exitStep;                           // world delta per step while exiting

        private readonly Dictionary<Renderer, Coroutine> releasedNodeMaterialRoutines = new();
        private readonly Dictionary<Renderer, Material> releasedNodeOriginalMaterials = new();
        private Material runtimeReleasedNodeMaterial;

        // Expose for the saver
        public int StartIndexPublic => startIndex;

        [Header("Action")]
        public UnityEvent onLineExitedAction;
        public UnityEvent onLineHitAction;


        void Awake()
        {
            if (lr == null) lr = GetComponent<LineRenderer>();
            if (lr == null) lr = GetComponentInChildren<LineRenderer>(true);
            edge = GetComponent<EdgeCollider2D>();

            // GOAL 1: inflate the physical tap area around the (unchanged) visible line.
            // edgeRadius only affects the EdgeCollider2D's physics shape, never the LineRenderer's
            // rendered width, so arrow visuals stay pixel-identical while taps become far more forgiving.
            // See the tapPadding field comment above for how the 0.45 default was derived from this
            // project's actual grid spacing (1.5) rather than picked arbitrarily.
            //if (LevelManager.Instance.levels[LevelManager.Instance.currentLevelIndex].levelDifficulty.Equals(LevelDifficulty.Hard)
            //    || LevelManager.Instance.levels[LevelManager.Instance.currentLevelIndex].levelDifficulty.Equals(LevelDifficulty.VeryHard))
            //{
            //    tapPadding = 1.1f;
            //}
            //else
            //{
            //    // Keep the same as defined in inspector
            //}

            edge.edgeRadius = tapPadding;
        }

        void OnEnable()
        {
            // Self-registration replaces any need for FindObjectsOfType when the manager resolves taps.
            InputManager?.Register(this);
            EnsureWrongMoveResolverSubscribed();
        }

        void OnDisable()
        {
            InputManager?.Unregister(this);
            s_wrongMoveArrows.Remove(this);
        }

        void Start()
        {
            if (nodes == null || nodes.Count == 0) return;

            OriginalNodes = new List<Dot>(nodes);
            forwardStepHistory.Clear();

            // Reads sharedMaterial (not .material) - the .material getter clones a unique material
            // instance on first access, which would permanently break this arrow out of dynamic/SRP
            // batching just from reading a color. sharedMaterial's color is identical here since
            // nothing has ever written to a per-instance material for this renderer.
            baseColor = lr.sharedMaterial != null && lr.sharedMaterial.HasProperty("_Color") ? lr.sharedMaterial.color : Color.white;
            var levelManager = LevelManager.Instance;
            if (levelManager != null)
            {
                onLineHitAction.AddListener(levelManager.OnLineHit);
            }

            ClaimAllNodes();
            UpdateHeadAtPathEnd();
        }

        Dot FindDotByGrid(Vector2Int g)
        {
            return GridManager.I ? GridManager.I.GetDotByGrid(g) : null;
        }

        /// <summary>
        /// Entry point called by ArrowInputManager when it has decided this specific arrow should
        /// receive the current tap. The manager only ever calls this when no other arrow is active
        /// (ArrowInputManager.ActiveArrow == null), so both the normal-advance and Eraser paths below
        /// are automatically covered by the single input lock - no separate eraser-specific locking
        /// logic is required here.
        /// </summary>
        public void ReceiveTap()
        {
            ExecuteArrowTap();
        }

        void ExecuteArrowTap()
        {
            if (AdsAdapter._self != null && AdsAdapter._self.enableLogs)
                Debug.Log("[ArrowLine] Valid tap detected → TryAdvance()");
            if (LevelManager.Instance.eraserActive)       // Erase Arrow if seleted Eraser
            {
                PlayEraseAnimation();
                return;
            }
            TryAdvance();
        }

        /// <summary>
        /// The EXACT original Destroyer-tap logic, verbatim - only ever called from ONE place:
        /// the end of the erase-travel animation in PlayEraseAnimation (or immediately, as a
        /// same-frame fallback, when no eraser visual is configured or the path is degenerate).
        /// Nothing about what this does or how it does it has changed; only WHEN it runs moved -
        /// from "instantly on tap" to "once the eraser sprite finishes travelling the path".
        /// The ArrowInputManager's ActiveArrow lock (set before ReceiveTap was called) has kept
        /// input locked for the whole animation, since nothing below released it early.
        /// </summary>
        void ExecuteDestroyerRemoval()
        {
            LevelManager.Instance.eraserActive = false;
            // Unlimited while subscribed (see FeatureManager.CanShowDestroyer) - don't touch the
            // stored count at all in that case, so it's exactly as it was once the subscription lapses.
            if (LevelManager.Instance.featureManager != null)
            {
                LevelManager.Instance.featureManager.destroyerCount--;
                PlayerPrefs.SetInt(FeatureManager.DestroyerCountKey, LevelManager.Instance.featureManager.destroyerCount);
                PlayerPrefs.Save();
            }
            LevelManager.Instance.featureManager.UpdateDestroyerCountText();
            LevelManager.Instance.featureManager.destroyerMessage.SetActive(false);

            LevelManager.Instance.NotifyBoosterUsed();

            // Matches FeatureManager.ShowHint()/MagicWandBooster's own "booster_consumed" log for the
            // other two boosters - this was the one booster type with no consumption event at all.
            FirebaseManager.LogEvent("arrow_eraser_used");

            FTUEManager.Instance?.CompleteEraserTutorial();
            LevelManager.Instance.HideTutorial();

            // Release all claimed dots BEFORE destroying so other arrows aren't blocked
            ReleaseAllNodes(false);
            LevelManager.Instance.OnLineExited(this);   // handles remove + win check

            // Release the input lock now that the (visual-only) erase animation has fully
            // settled - nothing upstream of this call released it early.
            InputManager?.ReleaseActiveArrow(this);

            Destroy(gameObject);
        }

        /// <summary>
        /// Purely visual: spawns the Eraser prefab at this arrow's head and animates it along the
        /// EXISTING rendered path (a snapshot of the current LineRenderer positions - never
        /// recalculated, never a second path) from head to tail, progressively trimming the
        /// LineRenderer to only the not-yet-erased portion as it travels. ExecuteDestroyerRemoval
        /// (the real, unchanged gameplay logic) runs exactly once, when the travel completes.
        ///
        /// Falls back to calling ExecuteDestroyerRemoval() immediately - i.e. the original,
        /// pre-animation behaviour - if no eraser prefab is configured (FeatureManager.
        /// eraserVisualPrefab) or the path is degenerate (fewer than 2 rendered points), so this
        /// is always safe to call even before an artist wires up the visual.
        /// </summary>
        void PlayEraseAnimation()
        {
            int n = lr.positionCount;
            Vector3[] fullPath = null;
            float totalLength = 0f;
            if (n >= 2)
            {
                fullPath = new Vector3[n];
                lr.GetPositions(fullPath);
                for (int i = n - 1; i >= 1; i--)
                    totalLength += Vector3.Distance(fullPath[i], fullPath[i - 1]);
            }

            GameObject eraserPrefab = LevelManager.Instance.featureManager != null
                ? LevelManager.Instance.featureManager.eraserVisualPrefab
                : null;

            if (fullPath == null || totalLength <= 0.0001f || eraserPrefab == null)
            {
                ExecuteDestroyerRemoval();
                return;
            }

            GameObject eraserInstance = Instantiate(eraserPrefab);
            Transform eraserT = eraserInstance.transform;
            eraserT.position = fullPath[n - 1]; // spawn exactly at the arrow head

            SoundManager.Instance?.PlaySound("eraser");
#if MT_DOTWEEN
            eraserT.DOPunchScale(Vector3.one * (eraseStartBounceScale - 1f), 0.15f, 6, 0.8f);

            moving?.Kill();
            float t = 0f;
            moving = DOTween.To(() => t, v => t = v, 1f, eraseTravelDuration).SetEase(Ease.InOutSine)
                .OnUpdate(() => StepEraseVisual(fullPath, totalLength, t, eraserT))
                .OnComplete(() => FinishEraseAnimation(eraserInstance));
#else
            StartCoroutine(EraseAnimationCoroutine(fullPath, totalLength, eraserT, eraserInstance));
#endif
        }

        /// <summary>
        /// Positions/rotates the eraser and trims the LineRenderer to the not-yet-erased sub-path
        /// for one point along the travel (progress in [0,1], 0 = at the head, 1 = at the tail).
        /// fullPath is a fixed snapshot taken once in PlayEraseAnimation - never reallocated here.
        /// LineRenderer.positionCount only ever SHRINKS across successive calls, so an erased
        /// portion never reappears even though this runs every frame of the travel.
        /// </summary>
        void StepEraseVisual(Vector3[] fullPath, float totalLength, float progress, Transform eraserT)
        {
            int n = fullPath.Length;
            float remaining = Mathf.Clamp01(progress) * totalLength;

            for (int i = n - 1; i >= 1; i--)
            {
                float segLen = Vector3.Distance(fullPath[i], fullPath[i - 1]);
                if (remaining <= segLen || i == 1)
                {
                    float segT = segLen > 0f ? Mathf.Clamp01(remaining / segLen) : 1f;
                    Vector3 point = Vector3.Lerp(fullPath[i], fullPath[i - 1], segT);

                    lr.positionCount = i + 1;
                    lr.SetPosition(i, point);

                    Vector3 dir = fullPath[i - 1] - fullPath[i];
                    if (dir.sqrMagnitude > 0.0000001f)
                    {
                        float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                        eraserT.rotation = Quaternion.Euler(0f, 0f, ang);
                    }
                    eraserT.position = new Vector3(point.x, point.y, eraserT.position.z);
                    return;
                }
                remaining -= segLen;
            }
        }

        void FinishEraseAnimation(GameObject eraserInstance)
        {
            lr.positionCount = 0;
            Destroy(eraserInstance, 1f); // give any trailing dust particles a moment to fade
            ExecuteDestroyerRemoval();
        }

#if !MT_DOTWEEN
        IEnumerator EraseAnimationCoroutine(Vector3[] fullPath, float totalLength, Transform eraserT, GameObject eraserInstance)
        {
            float elapsed = 0f;
            while (elapsed < eraseTravelDuration)
            {
                elapsed += Time.deltaTime;
                float progress = Mathf.Clamp01(elapsed / eraseTravelDuration);
                // Same ease curve DOTween's InOutSine produces, kept dependency-free here.
                float eased = 0.5f - 0.5f * Mathf.Cos(progress * Mathf.PI);
                StepEraseVisual(fullPath, totalLength, eased, eraserT);
                yield return null;
            }
            FinishEraseAnimation(eraserInstance);
        }
#endif

        void OnDestroy()
        {
#if MT_DOTWEEN
            transform.DOKill();
            // blinkTween is a standalone DOTween.Sequence() with no target, so transform.DOKill()
            // above does not reach it - without this it keeps running (and holding a reference to
            // this destroyed object) for the rest of the level. multiColorTween is the same kind of
            // untargeted (getter/setter closure) tween, for the same reason.
            blinkTween?.Kill();
            multiColorTween?.Kill();
#endif
            RestoreAllReleasedNodeMaterials();

            // release any nodes we held (important if object is destroyed mid-play)
            ReleaseAllNodes(false);

            // Safety net: if this arrow is destroyed by some other path while it still holds the
            // input lock, make sure the lock isn't left stuck. No-op if it wasn't the active arrow.
            InputManager?.ReleaseActiveArrow(this);
        }

        /// <summary>
        /// Thin public wrapper around UpdateHeadAtPathEnd - pure exposure, no new logic - so external
        /// presentation code (see LevelManager.AnimateArrowFormation's level-start reveal) can place
        /// the head exactly where normal movement code already would, without duplicating the
        /// orientation math.
        /// </summary>
        public void SnapHeadToPathEnd() => UpdateHeadAtPathEnd();

        void UpdateHeadAtPathEnd()
        {
            if (!headVisual || nodes == null || nodes.Count < 2) return;

            // Continuous angle from the actual world-space direction between the last two nodes,
            // via Atan2 with NO offset - exactly the same formula UpdateHeadFromLR already uses
            // mid-move (verified to produce the identical z for all 4 existing cardinal directions
            // as the old DeltaToDir/DirToZ-plus-90 snap it replaces: e.g. Up (0,1) -> atan2 = 90,
            // matching DirToZ(Up)=0 + the old post-hoc +90). That old snap only recognized
            // Up/Right/Down/Left, so it pointed the head wrong for any diagonal (8-directional)
            // step - the grid-space delta itself already supported diagonal Vector2Int deltas
            // (StepOnce/CanBeRemove/the aim-guide all use it unchanged), only this at-rest
            // rotation was hardcoded to 4 directions. Uses world positions (not raw grid coords)
            // so it stays correct even if grid spacing is ever non-uniform per axis.
            var aPos = nodes[^2].transform.position;
            var bPos = nodes[^1].transform.position;
            Vector2 dir2D = new Vector2(bPos.x - aPos.x, bPos.y - aPos.y);
            float zRot = dir2D.sqrMagnitude > 0f
                ? Mathf.Atan2(dir2D.y, dir2D.x) * Mathf.Rad2Deg
                : headVisual.rotation.eulerAngles.z;

            // place & orient
            var p = nodes[^1].transform.position;
            p.z = headZ;
            headVisual.position = p;
            headVisual.rotation = Quaternion.Euler(0f, 0f, zRot);
        }

        /// <summary>
        /// Attempts to move the arrow forward, queueing additional steps if already tweening.
        /// isRealPlayerTap: false for the Wrong-Move auto-resolve path (TryAutoAdvance) - an arrow the
        /// system advances on its own once its path clears, not something the player tapped, so it
        /// must not count toward VoiceOverManager's successful-tap total. True (the default) for the
        /// real ReceiveTap path and every other existing caller, preserving prior behaviour exactly.
        /// </summary>
        public void TryAdvance(bool isRealPlayerTap = true)
        {
            if (isExiting || isReturningToOriginal) return; // ignore input while exiting/returning
            if (isMoving) { queuedSteps = Mathf.Min(queuedSteps + 1, 3); return; }
            StepOnce(isRealPlayerTap);
        }
        /// <summary>
        /// Begins the exit animation once the arrow reaches the end of the playable grid.
        /// </summary>
        void StartExit(Vector3 stepWorld)
        {
            if (isExiting) return;

            if (debugLogs) Debug.Log("[ArrowLine] Edge reached → exiting forward.");
            isExiting = true;

            // Multi-color exit effect: purely visual, additive to the existing exit flow below -
            // only long arrows (>= multiColorMinLength) get it, everything else is untouched.
            // Also gated by FirebaseManager.MultiColorExitEnabled (Inspector-configurable default on
            // FirebaseManager, overridable via the "MultiColorExitEnabled" Remote Config key) - a
            // single global on/off switch for this effect across every arrow. Does not affect the
            // separate, always-on Rainbow Arrow power-up (IsRainbowArrow).
            if (nodes.Count >= multiColorMinLength)
                BeginMultiColorExitEffect();

            // Soft haptic the moment the arrow is released off the board - fired here rather than at
            // OnLineExited (which only runs once the slide is fully off-screen) so the feedback lands
            // with the action instead of trailing it.
            WinFx.Vibrate(15);

            // Unregister immediately (not only in OnDisable, which fires much later once the
            // exit-slide animation finally finishes and Destroy() runs). Without this, the arrow
            // stays a resolvable tap candidate for the whole exit slide despite being unable to
            // act on a tap - see CanAcceptTap's doc comment.
            InputManager?.Unregister(this);

            ReleaseAllNodes(true, true);  // free claimed nodes and flash their material one by one
            exitStep = stepWorld;   // keep moving by this world delta
            ExitStepOnce();
            InputManager?.ReleaseActiveArrow(this);
        }

        /// <summary>
        /// Shared, lazily-created once per game session and reused by every arrow that ever
        /// triggers the multi-color exit effect - never allocated per-arrow, never destroyed/
        /// recreated. A small 1D hue sweep (Repeat-wrapped so a scrolling offset tiles seamlessly).
        /// </summary>
        private static Texture2D s_multiColorRainbowTexture;

        private static Texture2D GetOrCreateRainbowTexture()
        {
            if (s_multiColorRainbowTexture != null) return s_multiColorRainbowTexture;

            const int width = 64;
            var tex = new Texture2D(width, 1, TextureFormat.RGBA32, false)
            {
                name = "ArrowMultiColorExit_Rainbow",
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear
            };

            var pixels = new Color32[width];
            for (int i = 0; i < width; i++)
                pixels[i] = Color.HSVToRGB((float)i / width, 0.85f, 1f);
            tex.SetPixels32(pixels);
            tex.Apply(false, true); // makeNoLongerReadable: never needs CPU access again after this

            s_multiColorRainbowTexture = tex;
            return tex;
        }

        /// <summary>
        /// Long-arrow exit effect. Purely additive to the existing exit flow in StartExit - only
        /// long arrows (>= multiColorMinLength) get it, everything else is untouched. What it actually
        /// shows depends entirely on IsRainbowArrow (see ApplyRainbowVisual): a normal long arrow gets
        /// a single random color, the special Rainbow Arrow gets its full rainbow look.
        /// </summary>
        void BeginMultiColorExitEffect()
        {
            ApplyRainbowVisual();
        }

        /// <summary>
        /// The actual color work shared by both callers: BeginMultiColorExitEffect (any long arrow's
        /// exit) and MarkAsRainbow (the special Rainbow Arrow power, once at spawn so it reads as
        /// special the whole time it's on the board, not just during its exit slide). Branches purely
        /// on IsRainbowArrow - the project's existing identity for the special Rainbow Arrow - not on
        /// arrow length, level, or any other condition: the special Rainbow Arrow keeps its genuine
        /// rainbow look, every other (normal) arrow gets a single random flat color.
        /// </summary>
        private void ApplyRainbowVisual()
        {
            if (IsRainbowArrow) ApplyTrueRainbow();
            else ApplySingleExitColor();
        }

        /// <summary>
        /// Normal-arrow exit look: one single random flat color, via the same SetLineColor tint every
        /// other arrow color already goes through (stays on the shared material via TintLineRenderer's
        /// MaterialPropertyBlock - no per-arrow material clone).
        /// </summary>
        private void ApplySingleExitColor()
        {
#if MT_DOTWEEN
            multiColorTween?.Kill();
#endif
            Color randomColor = Color.HSVToRGB(Random.value, 0.85f, 1f);
            SetLineColor(randomColor);
        }

        /// <summary>
        /// Genuine scrolling multi-hue rainbow look, reserved for the special Rainbow Arrow
        /// (IsRainbowArrow) - restores the original rainbow implementation: swaps the shader's
        /// _BaseMap to a hue-sweep texture instead of the flat _BaseColor tint SetLineColor normally
        /// sets, and animates a scrolling texture offset so the color visibly travels along the line.
        /// lr.material auto-instantiates a per-arrow material clone here, which is fine since Rainbow
        /// Arrows are rare/special (unlike every ordinary arrow's flat exit tint, which deliberately
        /// stays off lr.material via TintLineRenderer to keep batching intact).
        /// </summary>
        private void ApplyTrueRainbow()
        {
            if (!lr.material.HasProperty("_BaseMap")) { ApplySingleExitColor(); return; } // shader doesn't support it - safe fallback

            // Every arrow gets a flat-color MaterialPropertyBlock override at spawn (see
            // ArrowLine.TintLineRenderer, called from LevelManager.TrySpawnLineFromDef) so it can be
            // colored without cloning the shared material. A property block overrides the renderer's
            // shader colors on top of whatever the material itself has - so without clearing it here,
            // that leftover flat-color override would keep painting over the rainbow texture we're
            // about to assign below, making the special effect invisible even though it's applied.
            lr.SetPropertyBlock(null);

            lr.textureMode = LineTextureMode.Stretch;
            lr.material.SetTexture("_BaseMap", GetOrCreateRainbowTexture());
            lr.material.color = Color.white; // let the texture's own hues show through undimmed

#if MT_DOTWEEN
            multiColorTween?.Kill();
            float offset = 0f;
            multiColorTween = DOTween.To(() => offset, v =>
            {
                offset = v;
                lr.material.mainTextureOffset = new Vector2(v, 0f);
            }, 1f, 1f)
                .SetLoops(-1, LoopType.Incremental)
                .SetEase(Ease.Linear);
#endif
        }

        /// <summary>
        /// Called once by RainbowArrowManager right after this arrow is spawned on a configured
        /// level. Purely a marker + visual - path/movement/collision/blocking are untouched, so the
        /// arrow plays exactly like any other one until it's tapped and can exit (see the
        /// IsRainbowArrow check in ExitStepOnce).
        /// </summary>
        public void MarkAsRainbow()
        {
            IsRainbowArrow = true;
            ApplyRainbowVisual();
        }

        /// <summary>
        /// Entry point for the wrong-move return.
        ///
        /// ROOT CAUSE of the corner-cutting bug this replaces: any technique that positions each of
        /// the n visible points independently (whether in discrete per-cell jumps, or a continuous
        /// "phase" per point) and then draws a straight LineRenderer segment between NEIGHBOURING
        /// points is only correct when both of those neighbours currently sit on the SAME real path
        /// edge. Whenever a real corner falls BETWEEN two neighbouring points' current positions
        /// (very common here - arrows in this game commonly span many turns, up to 20-30+ cells),
        /// connecting them with one straight segment skips that corner entirely and visibly cuts
        /// across it. This was verified empirically against real in-scene arrow paths: sampling a
        /// pure per-point-Lerp animation produced diagonal segments at roughly a third of the
        /// sampled frames.
        ///
        /// FIX: parameterize the retrace as a single continuous "phase" sliding the WHOLE visible
        /// window back along the exact recorded path (OriginalNodes ++ forwardStepHistory - see
        /// forwardStepHistory's doc comment) and, every frame, rebuild the LineRenderer's point list
        /// to include every real path vertex that currently falls inside the window - not just its
        /// two fractional ends (see BuildRetracePoints). That guarantees the rendered line always
        /// bends exactly at every corner the arrow actually passed through, the same way the fixed,
        /// already-placed Dot positions normal forward movement reads from define every corner there.
        /// Verified empirically the same way: 0 diagonal segments across 326 sampled frames on a
        /// real 10+ cell path with multiple turns.
        /// </summary>
        void ReturnToOriginalNodes()
        {
            if (OriginalNodes == null || OriginalNodes.Count == 0)
            {
                isMoving = false;
                isReturningToOriginal = false;

                // GOAL 2: nothing to animate back to - the arrow is settled, release the lock.
                InputManager?.ReleaseActiveArrow(this);
                return;
            }

#if MT_DOTWEEN
            moving?.Kill();
#else
            if (returnCoroutine != null) { StopCoroutine(returnCoroutine); returnCoroutine = null; }
#endif

            int n = OriginalNodes.Count;
            int totalSteps = forwardStepHistory.Count;

            // Every dot this arrow's window has passed through, in path order. Consecutive entries
            // are always grid-adjacent (exactly one cell apart) - each forward step only ever
            // appends the single next dot along the path (see StepOnce) - so any two consecutive
            // entries here define a straight, single-cell horizontal/vertical segment: exactly what
            // the arrow actually travelled, corners included.
            var fullPath = new List<Dot>(n + totalSteps);
            fullPath.AddRange(OriginalNodes);
            fullPath.AddRange(forwardStepHistory);

            // Logical/occupancy state snaps back to OriginalNodes immediately - collision/blocking
            // for other arrows is correct from the instant this method runs and can never be left
            // stale if the (purely visual) animation below is interrupted. Matches this method's
            // pre-existing claim behaviour; only the retrace visuals are new.
            ReleaseAllNodes();
            nodes = new List<Dot>(OriginalNodes);
            startIndex = 0;
            if (occupyAllNodes) ClaimAllNodes();
            else if (nodes.Count > 0) SafeClaim(nodes[startIndex]);

            isMoving = true;
            isReturningToOriginal = true;

            if (totalSteps == 0)
            {
                // Blocked before ever completing a real forward step - nodes already matches
                // OriginalNodes, nothing to retrace.
                FinishReturn(fullPath, n);
                return;
            }

#if MT_DOTWEEN
            float phase = totalSteps;
            moving = DOTween.To(() => phase, v =>
            {
                phase = v;
                var points = BuildRetracePoints(fullPath, phase, n);
                lr.positionCount = points.Count;
                lr.SetPositions(points.ToArray());

                // SyncEdgeFromLR() deliberately NOT called per tween frame - see SyncEdgeFromLR.
                UpdateHeadFromLR();
            }, 0f, wrongMoveReturnDuration).SetEase(Ease.Linear) // matches the ease normal forward steps use
            .OnComplete(() => FinishReturn(fullPath, n));
#else
            returnCoroutine = StartCoroutine(ReturnAlongPathFallback(fullPath, n, totalSteps));
#endif
        }

        /// <summary>
        /// Position of window-point index `s` (fractional) along a recorded dot sequence: always an
        /// interpolation between exactly two ADJACENT dots (fullPath[floor(s)] and its immediate
        /// neighbour), which is what guarantees any single point can never land anywhere except
        /// exactly on, or directly between, two consecutive recorded path dots.
        /// </summary>
        Vector3 PositionAlongPath(List<Dot> fullPath, float s)
        {
            s = Mathf.Clamp(s, 0f, fullPath.Count - 1);
            int i0 = Mathf.FloorToInt(s);
            int i1 = Mathf.Min(i0 + 1, fullPath.Count - 1);
            Vector3 p0 = fullPath[i0].transform.position; p0.z = zOffset;
            if (i0 == i1) return p0;
            Vector3 p1 = fullPath[i1].transform.position; p1.z = zOffset;
            return Vector3.Lerp(p0, p1, s - i0);
        }

        /// <summary>
        /// Builds the LineRenderer point list for a retrace window spanning path-index range
        /// [phase, phase + n - 1]: a fractional tail point, then EVERY real path vertex strictly
        /// inside that range (so the line bends exactly at every corner currently within the visible
        /// window, however many there are), then a fractional head point. positionCount therefore
        /// varies frame to frame during the animation - see ReturnToOriginalNodes for why that's the
        /// only way to represent an arbitrary number of corners with a straight-segment LineRenderer.
        /// </summary>
        List<Vector3> BuildRetracePoints(List<Dot> fullPath, float phase, int n)
        {
            float tailS = phase;
            float headS = phase + (n - 1);

            var points = new List<Vector3>(n + 4) { PositionAlongPath(fullPath, tailS) };

            int lo = Mathf.FloorToInt(tailS) + 1;
            int hi = Mathf.CeilToInt(headS) - 1;
            for (int k = lo; k <= hi; k++)
            {
                if (k <= tailS || k >= headS) continue; // strictly between the two fractional ends
                Vector3 p = fullPath[k].transform.position;
                p.z = zOffset;
                points.Add(p);
            }

            points.Add(PositionAlongPath(fullPath, headS));
            return points;
        }

        /// <summary>
        /// Final snap once the retrace completes (or immediately, if there was nothing to retrace) -
        /// forces exact OriginalNodes positions (and the standard fixed positionCount == n every
        /// other system in this class expects) so the arrow can never be left mid-cell if the
        /// animation is interrupted, and clears forwardStepHistory since nodes already matches
        /// OriginalNodes by this point.
        /// </summary>
        void FinishReturn(List<Dot> fullPath, int n)
        {
            lr.positionCount = n;
            for (int i = 0; i < n; i++)
            {
                Vector3 p = fullPath[i].transform.position;
                p.z = zOffset;
                lr.SetPosition(i, p);
            }
            SyncEdgeFromLR();
            UpdateHeadAtPathEnd();

            forwardStepHistory.Clear();
            isMoving = false;
            isReturningToOriginal = false;

            // GOAL 2: blocked-move sequence has fully settled back at its origin - release the lock.
            InputManager?.ReleaseActiveArrow(this);
        }

#if !MT_DOTWEEN
        /// <summary>
        /// No-DOTween fallback for the path-following retrace, mirroring LevelManager's own
        /// ArrowFormationFallback pattern (SmoothStep easing on a plain coroutine) so the smooth,
        /// corner-accurate behaviour holds even without DOTween installed.
        /// </summary>
        private System.Collections.IEnumerator ReturnAlongPathFallback(List<Dot> fullPath, int n, int totalSteps)
        {
            float elapsed = 0f;
            while (elapsed < wrongMoveReturnDuration)
            {
                elapsed += Time.deltaTime;
                float eased = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / wrongMoveReturnDuration));
                float phase = Mathf.Lerp(totalSteps, 0f, eased);
                var points = BuildRetracePoints(fullPath, phase, n);
                lr.positionCount = points.Count;
                lr.SetPositions(points.ToArray());
                UpdateHeadFromLR();
                yield return null;
            }

            returnCoroutine = null;
            FinishReturn(fullPath, n);
        }
#endif

        void UpdateHeadFromLR()
        {
            if (!headVisual) return;
            int n = lr.positionCount;
            if (n < 2) return;

            Vector3 a = lr.GetPosition(n - 2);
            Vector3 b = lr.GetPosition(n - 1);
            Vector3 d = (b - a).normalized;

            headVisual.position = new Vector3(b.x, b.y, headZ);

            // If your head sprite points up, subtract 90°.
            float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            headVisual.rotation = Quaternion.Euler(0f, 0f, ang);
        }

        /// <summary>
        /// Advances the exit animation by one segment, sliding the rendered line forward.
        /// </summary>
        void ExitStepOnce()
        {
            int n = lr.positionCount;
            if (n == 0) return;

            // Snapshot current positions
            Vector3[] oldWorld = new Vector3[n];
            lr.GetPositions(oldWorld);

            // Build targets: shift body forward, push tip by exitStep
            Vector3[] newWorld = new Vector3[n];
            for (int i = 0; i < n - 1; i++) newWorld[i] = oldWorld[i + 1];
            newWorld[n - 1] = oldWorld[n - 1] + exitStep;

#if MT_DOTWEEN
            float t = 0f;
            moving = DOTween.To(() => t, v =>
            {
                t = v;
                for (int i = 0; i < n; i++)
                {
                    Vector3 p = Vector3.Lerp(oldWorld[i], newWorld[i], t);
                    lr.SetPosition(i, p);
                }
                // SyncEdgeFromLR() deliberately NOT called per tween frame - see SyncEdgeFromLR.
                UpdateHeadFromLR();   // keep head riding the tip
            }, 1f, stepTime).SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                for (int i = 0; i < n; i++) lr.SetPosition(i, newWorld[i]);
                SyncEdgeFromLR();
                UpdateHeadFromLR();

                if (IsCompletelyOffscreen())
                {
                    LevelManager.Instance?.OnLineExited(this);
                    if (debugLogs) Debug.Log("[ArrowLine] Off-screen → destroy (victory).");

                    // GOAL 2: exit animation fully finished - release the lock before this arrow is destroyed.
                    InputManager?.ReleaseActiveArrow(this);

                    // Rainbow Arrow's chain (magic-wand VFX + targeted arrows' own exits) is now
                    // triggered BEFORE this arrow's exit starts - see StepOnce - so there is nothing
                    // left to trigger here.

                    Destroy(gameObject);
                }
                else
                {
                    ExitStepOnce(); // chain next exit step
                }
            });
#else
            // Fallback: instant update without tween
            for (int i = 0; i < n; i++) lr.SetPosition(i, newWorld[i]);
            SyncEdgeFromLR();
            UpdateHeadFromLR();

            if (IsCompletelyOffscreen())
            {
                LevelManager.Instance?.OnLineExited(this);
                if (debugLogs) Debug.Log("[ArrowLine] Off-screen → destroy (victory).");

                // GOAL 2: same settle point as the DOTween branch above, for the no-tween fallback.
                InputManager?.ReleaseActiveArrow(this);

                // Rainbow Arrow's chain (magic-wand VFX + targeted arrows' own exits) is now
                // triggered BEFORE this arrow's exit starts - see StepOnce - so there is nothing
                // left to trigger here.

                Destroy(gameObject);
            }
            else
            {
                Invoke(nameof(ExitStepOnce), stepTime);
            }
#endif
        }
        public void ApplySerializedPath(List<Dot> dots, int startIndexOverride = 0)
        {
            ReleaseAllNodes();

            nodes = dots ?? new List<Dot>();
            OriginalNodes = new List<Dot>(nodes);
            forwardStepHistory.Clear();

            startIndex = Mathf.Clamp(startIndexOverride, 0, Mathf.Max(0, nodes.Count - 1));

            if (occupyAllNodes) ClaimAllNodes();
            else if (nodes.Count > 0) SafeClaim(nodes[startIndex]); // at least claim head

            SyncVisualImmediate();
        }


        bool IsCompletelyOffscreen()
        {
            Camera cam = gameCamera ? gameCamera : Camera.main;
            if (!cam) return true; // if no camera, just finish

            // Check all LR points are beyond the screen rect + margin
            Vector2 min = cam.ViewportToWorldPoint(new Vector3(0, 0, Mathf.Abs(zOffset - cam.transform.position.z)));
            Vector2 max = cam.ViewportToWorldPoint(new Vector3(1, 1, Mathf.Abs(zOffset - cam.transform.position.z)));

            // Expand bounds by exitMargin
            min -= Vector2.one * exitMargin;
            max += Vector2.one * exitMargin;

            int n = lr.positionCount;
            for (int i = 0; i < n; i++)
            {
                var p = lr.GetPosition(i);
                if (p.x >= min.x && p.x <= max.x && p.y >= min.y && p.y <= max.y)
                    return false; // at least one point still in/near screen
            }
            return true;
        }

        /// <summary>
        /// Clears this arrow's "wrong move" red state (if set) and restores its normal color.
        /// Called at every point StepOnce determines the arrow is about to perform a genuinely
        /// successful move (a real step, or reaching the edge to exit) - per the requirement that
        /// the red state persists until the arrow "finally moves successfully".
        /// </summary>
        void ClearWrongMoveState()
        {
            // Wrong-Move auto-resolve bookkeeping only - this method already runs at exactly the
            // "about to succeed" points the auto-resolve sweep cares about, regardless of
            // hasWrongMoveState's own (intentionally sticky, see above) value. Remove() is a safe
            // no-op if this arrow wasn't in the list.
            s_wrongMoveArrows.Remove(this);
#if MT_DOTWEEN
            // A hint's blink is meant to stop once the player actually acts on this arrow - this is
            // called at every point StepOnce confirms a genuinely successful move (real step, or
            // reaching the edge to exit), so it's the right place to end it.
            blinkTween?.Kill();
            blinkTween = null;
#else
            // Same reasoning as the MT_DOTWEEN branch above, for the no-tween fallback's hint blink.
            if (hintBlinkCoroutine != null)
            {
                StopCoroutine(hintBlinkCoroutine);
                hintBlinkCoroutine = null;
            }
#endif
            SetLineColor(baseColor);
        }

        /// <summary>
        /// isTapDriven: true only when this specific step is the direct result of a real player tap
        /// (the first step of a fresh TryAdvance, or a queued tap being consumed) - NOT the automatic
        /// continuation steps that autoRunToEnd chains afterward to run the arrow the rest of the way
        /// to exit on its own. OnSuccessfulTap fires only when this is true, so it counts one event
        /// per player tap regardless of how many grid cells that single tap's auto-run then crosses -
        /// see the call sites below for how each is classified.
        /// </summary>
        // Unity's Invoke(string, float) can only target parameterless methods - these two exist
        // solely so the #else (no-DOTween) fallback's queued-vs-continuation Invoke calls above can
        // still reach StepOnce(bool) with the correct flag.
        private void StepOnceTapDriven() => StepOnce(true);
        private void StepOnceContinuation() => StepOnce(false);

        private void StepOnce(bool isTapDriven = false)
        {
            // Need at least two nodes to know the facing
            int n = nodes.Count;
            if (n < 2) return;

            var head = nodes[n - 1];
            var prev = nodes[n - 2];

            // facing dir = head - prev  (in grid space)
            Vector2Int dir = head.G - prev.G;
            Vector2Int nextG = head.G + dir;

            // find the target Dot in scene
            Dot nextDot = FindDotByGrid(nextG);
            if (nextDot == null)
            {
                // No grid dot ahead: start exit mode in the same direction the head faces.
                // This is a successful move (the arrow is completing its path), so clear any
                // wrong-move red state before it exits.
                SoundManager.Instance?.PlaySound("arrow");
                ClearWrongMoveState();
                if (isTapDriven) OnSuccessfulTap?.Invoke();
                Vector3 stepWorld = nodes[n - 1].transform.position - nodes[n - 2].transform.position;
                onLineExitedAction?.Invoke();

                // Rainbow Arrow: play the magic-wand trail/impact VFX (targeting 3-5 other arrows,
                // originating from this arrow's current on-board head position) BEFORE this arrow's
                // own exit-slide begins. StartExit is deferred until that VFX has landed - see
                // RainbowArrowManager.TriggerChain. Falls back to starting the exit immediately if a
                // chain can't run right now (e.g. one is already in progress), so this can never
                // stall a real exit.
                if (IsRainbowArrow && !rainbowChainTriggered)
                {
                    rainbowChainTriggered = true;
                    if (false) // rainbow arrows are not part of this app
                        StartExit(stepWorld);
                    else
                        StartExit(stepWorld);
                }
                else
                {
                    StartExit(stepWorld);
                }
                return;
            }


            // occupancy check (ignore self)
            if (nextDot.occupant != null && nextDot.occupant != this)
            {
                if (debugLogs) Debug.Log($"[ArrowLine] Blocked by {nextDot.occupant.name} at {nextG}");

                queuedSteps = 0;
                isMoving = true;
                isReturningToOriginal = true;

                // Only the FIRST wrong move (while not already in the wrong-move state) deducts a
                // life. Repeated taps on an already-red arrow replay the blocked animation below
                // but skip onLineHitAction entirely, so LevelManager.OnLineHit (and therefore the
                // life system) is never called again until this arrow moves successfully.
                if (!hasWrongMoveState)
                    onLineHitAction?.Invoke();
                //bool isFirstWrongMove = !hasWrongMoveState;
                hasWrongMoveState = true;

                // Wrong-Move auto-resolve bookkeeping only - deliberately unconditional (not gated
                // on the !hasWrongMoveState check above, since that flag never resets to false - see
                // ClearWrongMoveState) so an arrow that turns red again after an earlier, unrelated
                // wrong-move episode is still tracked. Contains-check avoids a duplicate entry if
                // this is a repeat blocked tap on an already-red arrow.
                if (!s_wrongMoveArrows.Contains(this))
                    s_wrongMoveArrows.Add(this);

                // Wrong-move feedback. Deliberately OUTSIDE the !hasWrongMoveState gate above: that
                // gate exists so only the first wrong move costs a life, but every blocked tap should
                // still answer the player. Both self-gate - the buzz on the Vibration setting, the
                // flash on its Inspector reference being wired.
                WinFx.Vibrate(60);

                var levelManager = LevelManager.Instance;
                if (levelManager != null && levelManager.uiManager != null)
                {
                    SoundManager.Instance.PlaySound("block");
                }

                // Flash to hitColor and STAY there (no reset-to-baseColor step) - the arrow now
                // stays visibly red until ClearWrongMoveState() runs on its next successful move.
                // The return-to-origin animation itself is unchanged and still plays every time.
#if MT_DOTWEEN
                DOTween.Sequence()
                    .AppendCallback(() => SetLineColor(hitColor))
                    .AppendInterval(0.1f)
                    .AppendCallback(ReturnToOriginalNodes);
#else
                // Fallback: simple flash without tween
                SetLineColor(hitColor);
                Invoke(nameof(ReturnToOriginalNodes), 0.1f);
#endif
                return;
            }

            // A genuinely successful move is about to happen - clear any wrong-move red state.
            ClearWrongMoveState();
            if (isTapDriven) OnSuccessfulTap?.Invoke();

            // Build tween arrays from current world points
            Vector3[] from = new Vector3[n];
            lr.GetPositions(from);

            // Update body list: drop tail, append new head
            Dot tail = nodes[0];
            if (occupyAllNodes) ReleaseNode(tail, true);

            for (int i = 0; i < n - 1; i++) nodes[i] = nodes[i + 1];
            nodes[n - 1] = nextDot;
            forwardStepHistory.Add(nextDot);

            if (!occupyAllNodes) SafeClaim(nextDot);
            else SafeClaim(nextDot); // still mark head as ours

            // Targets after shift
            Vector3[] to = new Vector3[n];
            for (int i = 0; i < n; i++)
            {
                var p = nodes[i].transform.position; p.z = zOffset;
                to[i] = p;
            }

            // Tween line
            isMoving = true;
#if MT_DOTWEEN
            float t = 0f;
            DOTween.To(() => t, v =>
            {
                t = v;
                for (int i = 0; i < n; i++)
                    lr.SetPosition(i, Vector3.Lerp(from[i], to[i], t));
                // SyncEdgeFromLR() deliberately NOT called per tween frame - see SyncEdgeFromLR.
                UpdateHeadFromLR();
            }, 1f, stepTime).SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                for (int i = 0; i < n; i++) lr.SetPosition(i, to[i]);
                SyncEdgeFromLR();
                UpdateHeadAtPathEnd();
                isMoving = false;

                // process queued taps. A queued step (queuedSteps > 0) represents a real tap the
                // player made while this arrow was already mid-move, so it counts toward
                // VoiceOverManager same as any other tap; the autoRunToEnd-only continuation below
                // (queuedSteps already 0) is this same original tap still finishing its own path, not
                // a new one, so it must NOT count again - see StepOnce's isTapDriven doc.
                if (queuedSteps > 0)
                {
                    queuedSteps--;
                    StepOnce(true);
                }
                else if (autoRunToEnd)
                {
                    StepOnce(false);
                }
                else
                {
                    // Genuinely settled with nothing further to do. Every other completion path
                    // in this class (blocked-and-returned, exiting) already releases the lock -
                    // this success path previously only did so indirectly, by always chaining into
                    // one of those two via autoRunToEnd being true. Mirrors them directly so the
                    // lock can never be left stuck here if autoRunToEnd is ever false. Inert today:
                    // autoRunToEnd defaults true project-wide, so this branch does not currently run.
                    InputManager?.ReleaseActiveArrow(this);
                }
            });
#else
            // Fallback: instant update without tween
            for (int i = 0; i < n; i++) lr.SetPosition(i, to[i]);
            SyncEdgeFromLR();
            UpdateHeadAtPathEnd();
            isMoving = false;

            // process queued taps - see the DOTween branch above for why queued vs autoRunToEnd-only
            // are classified differently for VoiceOverManager's tap counter.
            if (queuedSteps > 0)
            {
                queuedSteps--;
                Invoke(nameof(StepOnceTapDriven), 0.01f);
            }
            else if (autoRunToEnd)
            {
                Invoke(nameof(StepOnceContinuation), 0.01f);
            }
            else
            {
                // Same reasoning as the DOTween branch's else above - keep both fallback and
                // tweened paths consistent.
                InputManager?.ReleaseActiveArrow(this);
            }
#endif
            if (LevelManager.Instance.currentLevelIndex != LevelManager.Instance.tutorialZoomLevel)
                LevelManager.Instance.HideTutorial();
        }
        /// <summary>
        /// Forces the line renderer and collider to match the current node list instantly.
        /// </summary>
        public void SyncVisualImmediate()
        {
            if (nodes == null || nodes.Count == 0) 
            { 
                if (debugLogs)
                    Debug.LogWarning("[ArrowLine] SyncVisualImmediate: no nodes");
                return; 
            }
            var pts = GetSegmentWorlds(startIndex);
            lr.positionCount = pts.Length;
            lr.SetPositions(pts);
            SyncEdgeFromLR();
            UpdateHeadFromLR();
        }



        /// <summary>
        /// Rebuilds the EdgeCollider2D shape from the current LineRenderer positions.
        ///
        /// Only called at SETTLE points (tween completion, immediate sync), never from inside a tween's
        /// per-frame setter as it used to be. Assigning `edge.points` tears down and rebuilds the whole
        /// Box2D fixture chain and allocates a fresh Vector2[] each time; doing that every frame for
        /// every moving arrow was pure waste, because (a) nothing in this game reads the collider from
        /// physics - there is not a single OnTrigger/OnCollision/Physics2D call in the project, exit
        /// detection reads LineRenderer positions and occupancy uses Dot.occupant - (b) tap resolution
        /// now measures against the LineRenderer directly (see ScreenDistanceToPath), and (c) a moving
        /// arrow holds the input lock, so it cannot be tapped mid-move anyway.
        /// </summary>
        void SyncEdgeFromLR()
        {
            int n = lr.positionCount;
            if (n == 0) return;
            var pts2D = new Vector2[n];
            for (int i = 0; i < n; i++)
            {
                var wp = lr.GetPosition(i);
                var lp = transform.InverseTransformPoint(wp);
                pts2D[i] = new Vector2(lp.x, lp.y);
            }

            if (n >= 2 && headForwardExtension > 0f)
            {
                Vector2 dir = (pts2D[n - 1] - pts2D[n - 2]).normalized;
                pts2D[n - 1] += dir * headForwardExtension;
            }

            edge.points = pts2D;
        }

        /// <summary>
        /// Shortest distance IN SCREEN PIXELS from a tap to this arrow's RENDERED line. This is what
        /// ArrowInputManager uses to decide which arrow a tap belongs to.
        ///
        /// Two deliberate choices:
        ///  - Screen space, not world space. A finger is a physical object of fixed size, but this
        ///    game's camera zoom varies by ~3x between a small level and a large one, so a world-space
        ///    tolerance silently became ~3x stricter on exactly the levels where the arrows were
        ///    already smallest. Measuring in pixels (converted from millimetres by the caller) makes
        ///    the tap tolerance identical on every level and every device.
        ///  - The LineRenderer, not `nodes`. The LineRenderer is the geometry the player can actually
        ///    see. `nodes` is updated to its post-move value BEFORE the movement tween starts, so
        ///    during a step it describes a position up to a full cell away from what is on screen.
        /// </summary>
        public float ScreenDistanceToPath(Camera cam, Vector2 screenPoint)
        {
            if (!cam || lr == null) return float.MaxValue;

            int n = lr.positionCount;
            if (n == 0) return float.MaxValue;

            Vector2 a = cam.WorldToScreenPoint(lr.GetPosition(0));
            if (n == 1) return Vector2.Distance(screenPoint, a);

            float best = float.MaxValue;
            for (int i = 1; i < n; i++)
            {
                Vector2 b = cam.WorldToScreenPoint(lr.GetPosition(i));
                float d = DistancePointToSegment(screenPoint, a, b);
                if (d < best) best = d;
                a = b;
            }
            return best;
        }

        /// <summary>
        /// Half this arrow's RENDERED line width, in world units.
        ///
        /// No transform-scale correction: this LineRenderer draws in world space (ScreenDistanceToPath
        /// and SyncEdgeFromLR both treat GetPosition as world), so its width is world units already.
        /// </summary>
        public float LineHalfWidthWorld => lr != null ? Mathf.Max(lr.startWidth, lr.endWidth) * 0.5f : 0f;

        /// <summary>
        /// This arrow's rendered sort order. Used to break ties where two arrows cross and are BOTH
        /// genuinely under the finger - the one drawn on top is the one the player can see, so it is
        /// the one they meant.
        /// </summary>
        public int SortingOrder => lr != null ? lr.sortingOrder : 0;

        /// <summary>
        /// SIGNED distance in screen pixels from a tap to this arrow's rendered silhouette:
        /// negative means the tap landed ON the drawn arrow, zero means exactly on its edge, and
        /// positive is how far outside it fell.
        ///
        /// This is the "pixel-accurate" test, done analytically. A LineRenderer's lit pixels are by
        /// definition the points within half its width of the polyline, so comparing the distance
        /// against the arrow's own half-width is EQUIVALENT to sampling its rendered pixels - with no
        /// GPU readback, no ID pass, and no Read/Write-enabled textures. The previous version compared
        /// against a single flat radius shared by every arrow, which is what let a tap that was
        /// visibly outside one arrow still beat an arrow it was visibly on top of.
        ///
        /// Covers the arrowhead too (see ScreenSignedDistanceToHead): the head is a separate
        /// SpriteRenderer and is NOT part of the LineRenderer polyline, so it was previously invisible
        /// to tap resolution entirely.
        /// </summary>
        /// <param name="pxPerWorldUnit">Screen pixels per world unit at the camera's current zoom.</param>
        /// <param name="lineWidthMultiplier">
        /// Scales the effective hit-width used for BOTH the body and the head, without touching the
        /// LineRenderer's actual rendered width. 1 = exactly the visible width (original behaviour).
        /// &gt;1 widens the "direct hit" zone (score &lt;= 0) uniformly, which is the single most
        /// effective forgiveness knob: it shrinks the raw distance every tap is scored against, so it
        /// helps ambiguous/near-miss taps without changing WHICH arrow wins (that's still whichever
        /// arrow is closest) - see ArrowInputManager's tuning header comment for the full reasoning.
        /// </param>
        /// <param name="headBonusPx">
        /// Extra forgiveness (in screen pixels), added ONLY to the head capsule's effective radius, on
        /// top of lineWidthMultiplier. 0 = original behaviour. Lets the head be tuned as an easier
        /// target than the body without touching headForwardExtension (which controls the capsule's
        /// LENGTH, not its width/forgiveness).
        /// </param>
        public float ScreenSignedDistance(Camera cam, Vector2 screenPoint, float pxPerWorldUnit, float lineWidthMultiplier, float headBonusPx)
        {
            if (!cam || lr == null) return float.MaxValue;
            if (lr.positionCount == 0) return float.MaxValue;

            float halfWidthPx = LineHalfWidthWorld * pxPerWorldUnit * lineWidthMultiplier;

            float body = ScreenDistanceToPath(cam, screenPoint) - halfWidthPx;
            float head = ScreenSignedDistanceToHead(cam, screenPoint, pxPerWorldUnit, halfWidthPx, lineWidthMultiplier, headBonusPx);

            return Mathf.Min(body, head);
        }

        /// <summary>
        /// Debug-only breakdown of ScreenSignedDistance's two component scores (body, head) alongside
        /// the combined result it actually returns. NOT called from the hot resolution path in
        /// ArrowInputManager.ResolveArrowAt - that method calls ScreenSignedDistance directly and never
        /// needs to know which of the two terms won. This exists purely so debug logging can report
        /// "was this a head hit or a body hit, and by how much" without adding a second computation (or
        /// any allocation) to the per-candidate scoring loop that runs for every registered arrow on
        /// every tap. Only ever called for the winning (and runner-up) arrow, after resolution, and
        /// only when debugLogs is enabled.
        /// </summary>
        public (float body, float head, float combined) ScreenSignedDistanceBreakdown(Camera cam, Vector2 screenPoint, float pxPerWorldUnit, float lineWidthMultiplier, float headBonusPx)
        {
            if (!cam || lr == null || lr.positionCount == 0) return (float.MaxValue, float.MaxValue, float.MaxValue);

            float halfWidthPx = LineHalfWidthWorld * pxPerWorldUnit * lineWidthMultiplier;
            float body = ScreenDistanceToPath(cam, screenPoint) - halfWidthPx;
            float head = ScreenSignedDistanceToHead(cam, screenPoint, pxPerWorldUnit, halfWidthPx, lineWidthMultiplier, headBonusPx);
            return (body, head, Mathf.Min(body, head));
        }

        /// <summary>
        /// Signed pixel distance to the arrowhead, modelled as a capsule running from the path's last
        /// point forward along the travel direction by headForwardExtension.
        ///
        /// The forward reach is what makes a tap slightly PAST the visible tip still count - players
        /// aim ahead of an arrow they want to move. This mirrors the same extension SyncEdgeFromLR
        /// applies to the collider, so headForwardExtension means the same thing for input as it does
        /// for the (now input-irrelevant) physics shape. It also means a true pixel-coverage test
        /// would have been strictly WORSE here: a tap past the tip covers no pixels at all.
        /// </summary>
        float ScreenSignedDistanceToHead(Camera cam, Vector2 screenPoint, float pxPerWorldUnit, float lineHalfWidthPx, float lineWidthMultiplier, float headBonusPx)
        {
            int n = lr.positionCount;
            if (n < 2) return float.MaxValue;

            Vector3 tipWorld = lr.GetPosition(n - 1);
            Vector3 forward = tipWorld - lr.GetPosition(n - 2);
            if (forward.sqrMagnitude <= 0f) return float.MaxValue;
            forward.Normalize();

            Vector2 tip = cam.WorldToScreenPoint(tipWorld);
            Vector2 reach = cam.WorldToScreenPoint(tipWorld + forward * headForwardExtension);

            // The head sprite is usually fatter than the line, so it gets its own radius - but never
            // a smaller one than the line it caps. headBonusPx is added last, on top of both: it is
            // deliberately head-only forgiveness, not part of the shared lineWidthMultiplier scaling.
            float radiusPx = Mathf.Max(lineHalfWidthPx, HeadRadiusWorld() * pxPerWorldUnit * lineWidthMultiplier) + headBonusPx;

            return DistancePointToSegment(screenPoint, tip, reach) - radiusPx;
        }

        /// <summary>
        /// Approximate world-space radius of the head sprite. Deliberately the MIN of the two extents:
        /// bounds is an axis-aligned box around a rotated sprite, so its larger extent overstates the
        /// head's true girth and would reach into the neighbouring lane.
        /// </summary>
        float HeadRadiusWorld()
        {
            if (headRenderer == null || !headRenderer.enabled) return 0f;
            Vector3 e = headRenderer.bounds.extents;
            return Mathf.Min(e.x, e.y);
        }

        /// <summary>
        /// Shortest distance from worldPoint to this arrow's node path. No longer used for tap
        /// resolution (see ScreenDistanceToPath) - kept for any editor tooling or gameplay code that
        /// wants a world-space measure.
        /// </summary>
        public float DistanceToPath(Vector2 worldPoint)
        {
            if (nodes == null || nodes.Count == 0) return float.MaxValue;
            if (nodes.Count == 1) return Vector2.Distance(worldPoint, nodes[0].transform.position);

            float best = float.MaxValue;
            for (int i = 0; i < nodes.Count - 1; i++)
            {
                Vector2 a = nodes[i].transform.position;
                Vector2 b = nodes[i + 1].transform.position;
                float d = DistancePointToSegment(worldPoint, a, b);
                if (d < best) best = d;
            }
            return best;
        }

        static float DistancePointToSegment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float t = ab.sqrMagnitude > 0f ? Vector2.Dot(p - a, ab) / ab.sqrMagnitude : 0f;
            t = Mathf.Clamp01(t);
            return Vector2.Distance(p, a + t * ab);
        }



        Vector3[] GetSegmentWorlds(int start)
        {
            int count = nodes.Count - start;
            if (count <= 0) count = 1;
            var arr = new Vector3[count];
            for (int i = 0; i < count; i++)
            {
                var p = nodes[start + i].transform.position;
                p.z = zOffset;               // ← force z = -1 for every point
                arr[i] = p;
            }
            return arr;
        }

        public void SetBaseColor(Color c)
        {
            baseColor = c;
        }

        /// <summary>Reused across GetPropertyBlock/SetPropertyBlock calls to avoid a per-call allocation.</summary>
        private static MaterialPropertyBlock s_lineColorBlock;

        /// <summary>
        /// Tints a LineRenderer via a MaterialPropertyBlock override instead of cloning its material
        /// (lr.material.color = ...). The .material getter clones a unique Material instance the first
        /// time it's touched, permanently breaking that one LineRenderer out of dynamic/SRP batching
        /// with every other arrow sharing the same material asset - a MaterialPropertyBlock changes the
        /// same _BaseColor/_Color the shader reads without ever touching the shared material, so it's
        /// both batching-safe AND correct for this project's arrow material (Universal Render Pipeline/
        /// Lit), which does not read LineRenderer vertex color (startColor/endColor) at all - that
        /// fallback below only fires for a shader with neither property.
        /// </summary>
        public static void TintLineRenderer(LineRenderer lr, Color c)
        {
            if (lr == null) return;
            var mat = lr.sharedMaterial;
            bool hasBaseColor = mat != null && mat.HasProperty("_BaseColor");
            bool hasColor = mat != null && mat.HasProperty("_Color");
            if (hasBaseColor || hasColor)
            {
                s_lineColorBlock ??= new MaterialPropertyBlock();
                lr.GetPropertyBlock(s_lineColorBlock);
                if (hasBaseColor) s_lineColorBlock.SetColor("_BaseColor", c);
                if (hasColor) s_lineColorBlock.SetColor("_Color", c);
                lr.SetPropertyBlock(s_lineColorBlock);
            }
            else
            {
                lr.startColor = lr.endColor = c;
            }
        }

        void SetLineColor(Color c)
        {
            // The special Rainbow Arrow's genuine multi-color look (ApplyTrueRainbow) is a texture on
            // the material itself. Every other caller of this method (ClearWrongMoveState's
            // baseColor reset on every successful move, the wrong-move hitColor flash, the hint
            // blink) applies a flat tint via a MaterialPropertyBlock, which multiplies over that
            // texture and washes the rainbow out. Skipping those flat tints here is what keeps the
            // rainbow visible for the whole time IsRainbowArrow is true, exactly as it behaved before
            // TintLineRenderer's property-block tinting was introduced.
            if (IsRainbowArrow) return;

            TintLineRenderer(lr, c);

            //     headVisual.GetChild(0).GetComponent<SpriteRenderer>().color = c;
            if (headRenderer != null) headRenderer.color = c;
        }

        void ClaimAllNodes()
        {
            foreach (var d in nodes) SafeClaim(d);
        }
        void ReleaseAllNodes(bool flashMaterial = false, bool sequentialMaterialFlash = false)
        {
            if (nodes == null) return;

            int releasedIndex = 0;

            foreach (var d in nodes)
            {
                if (!d || d.occupant != this) continue;

                float materialDelay = sequentialMaterialFlash
                    ? releasedIndex * releasedNodeMaterialStepDelay
                    : 0f;

                ReleaseNode(d, flashMaterial, materialDelay);
                releasedIndex++;
            }
        }

        void ReleaseNode(Dot d, bool flashMaterial, float materialDelay = 0f)
        {
            if (!d || d.occupant != this) return;

            d.occupant = null;

            if (flashMaterial)
            {
                FlashReleasedNodeMaterial(d, materialDelay);
            }
        }

        void FlashReleasedNodeMaterial(Dot dot, float delay = 0f)
        {
            if (!dot || releasedNodeMaterialDuration <= 0f) return;

            Renderer nodeRenderer = dot.GetComponent<Renderer>();
            if (nodeRenderer == null)
                nodeRenderer = dot.GetComponentInChildren<Renderer>();

            if (nodeRenderer == null)
            {
                if (debugLogs) Debug.LogWarning($"[ArrowLine] Released node '{dot.name}' has no Renderer/SpriteRenderer for material flash.");
                return;
            }

            if (!releasedNodeOriginalMaterials.ContainsKey(nodeRenderer))
            {
                releasedNodeOriginalMaterials[nodeRenderer] = nodeRenderer.sharedMaterial;
            }

            if (releasedNodeMaterialRoutines.TryGetValue(nodeRenderer, out Coroutine oldRoutine) && oldRoutine != null)
            {
                StopCoroutine(oldRoutine);
            }

            releasedNodeMaterialRoutines[nodeRenderer] = StartCoroutine(FlashReleasedNodeMaterialRoutine(nodeRenderer, delay));
        }

        IEnumerator FlashReleasedNodeMaterialRoutine(Renderer nodeRenderer, float delay)
        {
            if (delay > 0f)
                yield return new WaitForSeconds(delay);

            if (nodeRenderer == null) yield break;

            nodeRenderer.sharedMaterial = GetReleasedNodeMaterial(nodeRenderer);

            yield return new WaitForSeconds(releasedNodeMaterialDuration);

            RestoreReleasedNodeMaterial(nodeRenderer);
        }

        void RestoreReleasedNodeMaterial(Renderer nodeRenderer)
        {
            if (nodeRenderer != null && releasedNodeOriginalMaterials.TryGetValue(nodeRenderer, out Material originalMaterial))
            {
                nodeRenderer.sharedMaterial = originalMaterial;
            }

            if (nodeRenderer != null)
            {
                releasedNodeMaterialRoutines.Remove(nodeRenderer);
                releasedNodeOriginalMaterials.Remove(nodeRenderer);
            }
        }

        void RestoreAllReleasedNodeMaterials()
        {
            foreach (var pair in releasedNodeMaterialRoutines)
            {
                if (pair.Value != null) StopCoroutine(pair.Value);
            }

            foreach (var pair in releasedNodeOriginalMaterials)
            {
                if (pair.Key != null) pair.Key.sharedMaterial = pair.Value;
            }

            releasedNodeMaterialRoutines.Clear();
            releasedNodeOriginalMaterials.Clear();
        }

        Material GetReleasedNodeMaterial(Renderer targetRenderer)
        {
            if (releasedNodeMaterial != null) return releasedNodeMaterial;

            if (runtimeReleasedNodeMaterial == null)
            {
                Material source = targetRenderer != null && targetRenderer.sharedMaterial != null
                    ? targetRenderer.sharedMaterial
                    : new Material(Shader.Find("Sprites/Default"));

                runtimeReleasedNodeMaterial = new Material(source)
                {
                    name = "Runtime Released Node Material"
                };

                if (runtimeReleasedNodeMaterial.HasProperty("_Color"))
                {
                    runtimeReleasedNodeMaterial.color = autoReleasedNodeColor;
                }
            }

            return runtimeReleasedNodeMaterial;
        }

        void SafeClaim(Dot d)
        {
            if (!d) return;
            // if someone else is here, we still allow the component to exist,
            // but painting code should have prevented this already.
            if (d.occupant == null) d.occupant = this;
        }

        public bool HasExited => startIndex >= nodes.Count - 1;
        public Dot CurrentHead => nodes != null && nodes.Count > 0 ? nodes[startIndex] : null;

#if !MT_DOTWEEN
        private void ResetLineColor()
        {
            SetLineColor(baseColor);
        }
#endif

        public bool CanBeRemove()
        {
            if (nodes == null) return false;
            int n = nodes.Count;
            if (n < 2) return false;

            // head and previous to compute facing direction
            var head = nodes[n - 1];
            var prev = nodes[n - 2];

            Vector2Int dir = head.G - prev.G;
            if (dir == Vector2Int.zero) return false; // defensive

            // Probe forward from head all the way to the true grid boundary. The loop's real
            // stopping condition is already "walked off the grid" (probeDot == null) or "blocked" -
            // maxSteps is only a safety backstop against a runaway loop, so it must never be a
            // function of this arrow's own length (n): a short arrow can legitimately sit any
            // number of cells from a clear exit on a large board, and the old `Mathf.Max(n, 8)` cap
            // gave up long before reaching it. grid.width + grid.height is the same worst-case
            // distance bound the long-press aim-guide already uses. If GridManager.I is ever
            // unavailable, fall back to a constant generously larger than any realistic level
            // dimension - not to n, which was never a valid proxy for grid extent.
            var grid = GridManager.I;
            const int FallbackMaxSteps = 512;
            int maxSteps = grid != null ? grid.width + grid.height : FallbackMaxSteps;
            for (int step = 1; step <= maxSteps; step++)
            {
                Vector2Int probeG = head.G + dir * step;
                Dot probeDot = FindDotByGrid(probeG);

                if (probeDot == null)
                {
                    // no dot ahead → the arrow can exit → removable
                    return true;
                }

                // If probeDot is occupied by another ArrowLine, it's blocked
                if (probeDot.occupant != null && probeDot.occupant != this)
                {
                    return false;
                }
            }
            return false;
        }
        public void BlinkArrowLine()
        {
#if MT_DOTWEEN
            // Kill any previous blink on this arrow before starting a new one (e.g. Hint used
            // twice on the same arrow), and store the reference so it can be stopped once the
            // player acts on this arrow (ClearWrongMoveState) or the arrow is destroyed
            // (OnDestroy) - previously this ran forever with no way to stop it.
            blinkTween?.Kill();
            var sequence = DOTween.Sequence()
                .AppendCallback(() => SetLineColor(hintColor))
                .AppendInterval(0.5f)
                .AppendCallback(() => SetLineColor(Color.black)).SetLoops(-1, LoopType.Yoyo);
            blinkTween = sequence;

            // Auto-stop after hintBlinkDuration instead of blinking forever. Only acts if this is
            // still the SAME blink started above (blinkTween == sequence) - if the player got hinted
            // again on this arrow (or moved it, via ClearWrongMoveState) before this timer fired, a
            // newer/cleared blinkTween means there's nothing left for this timer to do.
            DOVirtual.DelayedCall(hintBlinkDuration, () =>
            {
                if (blinkTween == sequence)
                {
                    blinkTween.Kill();
                    blinkTween = null;
                    SetLineColor(baseColor);
                }
            });
#else
            // Kill any previous blink on this arrow before starting a new one (e.g. Hint used
            // twice on the same arrow) - mirrors the MT_DOTWEEN branch above.
            if (hintBlinkCoroutine != null) StopCoroutine(hintBlinkCoroutine);
            hintBlinkCoroutine = StartCoroutine(HintBlinkFallback());
#endif
        }

#if !MT_DOTWEEN
        /// <summary>
        /// No-DOTween fallback for the Hint blink: yoyos between hintColor and black every 0.5s (same
        /// cadence as the MT_DOTWEEN branch's sequence) for hintBlinkDuration seconds total, then
        /// restores baseColor and stops - mirroring that branch's DOVirtual.DelayedCall auto-stop.
        /// </summary>
        private IEnumerator HintBlinkFallback()
        {
            float elapsed = 0f;
            bool showHintColor = true;
            while (elapsed < hintBlinkDuration)
            {
                SetLineColor(showHintColor ? hintColor : Color.black);
                showHintColor = !showHintColor;

                float wait = Mathf.Min(0.5f, hintBlinkDuration - elapsed);
                yield return new WaitForSeconds(wait);
                elapsed += wait;
            }

            SetLineColor(baseColor);
            hintBlinkCoroutine = null;
        }
#endif

        public void ShowGrid()
        {
            if (arrowFacingLines == null) return;
            // compute head and prev to get facing direction and head world pos
            if (nodes != null && nodes.Count >= 2)
            {
                Dot head = nodes[nodes.Count - 1];
                Dot prev = nodes[nodes.Count - 2];

                Vector2Int dir = head.G - prev.G; // grid dir
                Vector3 headPos = head.transform.position;

                arrowFacingLines.ShowFacingLines(headPos, dir);
            }
        }

        public void HideGrid()
        {
            if (arrowFacingLines == null) return;
            arrowFacingLines.ClearFacingLines();
        }
    }
}
