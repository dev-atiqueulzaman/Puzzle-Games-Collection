using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MultiTechStudio.EscapeGame
{
    /// <summary>
    /// Centralized input arbiter for all ArrowLine instances - and the SOLE reader of raw
    /// touch/mouse Input for gesture classification project-wide.
    ///
    /// Responsibilities:
    ///  - Owns the single Update() loop that polls touch/mouse input (arrows no longer poll individually).
    ///  - Resolves which single ArrowLine (if any) a tap belongs to, in SCREEN SPACE, by picking the
    ///    arrow whose rendered line passes closest to the release point (see ResolveArrowAt).
    ///  - Enforces a single authoritative "ActiveArrow" lock: while an arrow is active, ALL taps
    ///    (including Eraser/Destroyer taps) are ignored.
    ///  - Enforces an "InputSuspended" override for non-interactive sequences (level-formation intro).
    ///  - Ignores any gesture that begins over uGUI, so HUD buttons don't also punch through to the
    ///    arrows underneath them.
    ///  - Classifies the current gesture (CurrentGestureState) and pushes it to CameraController, so
    ///    panning and tap resolution can never disagree about what the finger is doing.
    ///
    /// ArrowLine instances register/unregister themselves (OnEnable/OnDisable) and notify this manager
    /// when they finish moving via ReleaseActiveArrow(). No FindObjectsOfType, no per-frame GC allocations.
    /// </summary>
    /// <remarks>
    /// [DefaultExecutionOrder(-100)]: CameraController is driven directly from this class's Update()
    /// (see ProcessGesture) rather than polling shared state from its own Update(), because two
    /// independent Update() methods reading/writing the same state have no guaranteed relative order
    /// in Unity and that produced one-frame-stale reads (visible as jerky panning). Running first also
    /// keeps this ahead of anything else that might want to react to the gesture in the same frame.
    /// </remarks>
    [DefaultExecutionOrder(-100)]
    public class ArrowInputManager : MonoBehaviour
    {
        public static ArrowInputManager Instance { get; private set; }

        /// <summary>
        /// Classification of the current single-finger/mouse gesture, for CameraController (or any
        /// other consumer) to react to without independently re-reading raw Input.
        /// </summary>
        public enum GestureState
        {
            None,         // no active single-finger/mouse gesture being tracked right now
            TapCandidate, // a press is active and has not yet moved past the drag threshold
            Panning,      // the same press has moved past the drag threshold - camera may pan
            MultiTouch    // 2+ touches active - any single-finger gesture is cancelled
        }

        /// <summary>Current gesture classification - see GestureState. Updated once per frame here.</summary>
        public GestureState CurrentGestureState { get; private set; } = GestureState.None;

        /// <summary>
        /// The active single-finger/mouse pointer's current screen position. Only meaningful while
        /// CurrentGestureState is TapCandidate or Panning; refreshed every frame the gesture is live.
        /// </summary>
        public Vector2 CurrentPointerScreenPosition { get; private set; }

        // Registry of all live arrows. A List is fine here - counts are small (a handful per level)
        // and we only iterate it during an actual tap resolution, never every frame.
        private readonly List<ArrowLine> _registered = new List<ArrowLine>(16);

        // Scratch for ResolveArrowAt: cleared and refilled per tap. Pre-sized to the same capacity as
        // the registry so a normal level never grows them, keeping tap resolution allocation-free.
        private readonly List<ArrowLine> _candidates = new List<ArrowLine>(16);
        private readonly List<float> _candidateScores = new List<float>(16);

        /// <summary>
        /// The arrow currently "owning" input, or null if input is free.
        /// This is the single source of truth for whether ANY tap (advance or eraser) should be accepted.
        /// </summary>
        public ArrowLine ActiveArrow { get; private set; }

        /// <summary>
        /// When true, every tap is ignored regardless of ActiveArrow - used to disable input for
        /// the duration of the level-formation intro animation.
        /// </summary>
        public bool InputSuspended = false;

        // ---- Gesture state ----
        private bool _validTap;
        private bool _isDragging;
        private bool _inPinch;
        private bool _startedOverUI;
        private int _fingerId = -1;
        private Vector2 _startPosition;

        // ---- Long-press aim-guide state (visual only - see UpdateLongPress) ----
        private float _pressStartTime;
        private bool _longPressTriggered;   // this gesture has already been evaluated for long-press (hit or miss) - never re-check twice
        private bool _longPressActive;      // a guide is CURRENTLY shown because of the current gesture
        private ArrowLine _longPressArrow;
        private LineRenderer _longPressHighlightLine; // single pooled instance, repositioned per activation, never recreated

        [Header("Debug")]
        [SerializeField] private bool debugLogs = false;

        [Header("UI Blocking")]
        [Tooltip("Ignore any gesture that begins over a uGUI element, so HUD buttons don't also punch through to the arrow underneath. " +
                 "Uses the same GraphicRaycaster path that already delivers your button clicks, so anything that blocks a tap here was " +
                 "already blocking that button. If a full-screen Image with 'Raycast Target' left on ever ends up active over the board, " +
                 "this would swallow gameplay taps - untick this to confirm that's the cause, then fix the real culprit by clearing " +
                 "'Raycast Target' on the offending non-interactive graphic.")]
        [SerializeField] private bool blockTapsOverUI = true;

        // ====================================================================================
        // ARROW INPUT TUNING
        //
        // Every value below shapes ONLY how forgiving/precise tap resolution is - none of them
        // change the shape of the resolution algorithm itself (still: width-aware signed distance,
        // head capsule, forward extension, direct-hit tier, best-candidate selection, no ambiguity
        // rejection).
        //
        // The short version of how the pieces fit together: ResolveTouchRadiusPx/ResolveDragThresholdPx
        // compute a CUTOFF (how far a tap can be from an arrow and still count at all - this is what
        // governs dead taps). Inside that cutoff, ArrowLine.ScreenSignedDistance computes a SCORE per
        // candidate (this is what governs WHICH arrow wins when more than one is in range - i.e. wrong-
        // arrow risk). Widening the cutoff mostly reduces dead taps without much wrong-arrow risk,
        // because the winner is still whichever arrow scores best, not just whichever is in range.
        // Widening the SCORE terms (lineWidthMultiplier, headBonusPx) trades a little more wrong-arrow
        // risk for a lot more forgiveness, because it changes the ranking itself. Keep that distinction
        // in mind when tuning: reach for the cutoff knobs first, the score knobs only if that's not
        // enough.
        //
        // ResolveTouchRadiusPx deliberately does NOT reproduce the old hardcoded/pre-tuning behaviour
        // at its defaults, unlike the fields further below: its predecessor (a flat mm value capped to
        // a fraction of the grid cell) was found to actively work against forgiveness on large/dense
        // levels, where the cell-fraction cap ended up tighter than the physical mm radius, causing
        // exactly the dead-tap/missed-detection reports this phase fixes. See the "Touch Gathering"
        // header comment below for the replacement design.
        // ====================================================================================

        // ------------------------------------------------------------------------------------
        // TOUCH GATHERING (candidate collection stage - runs BEFORE scoring, never decides
        // WHICH arrow wins). Think of the touch point as having a physical influence radius,
        // like a fingertip, rather than being a mathematical point: every registered arrow whose
        // signed distance to the tap falls within this radius becomes a candidate; the existing
        // scoring system (unchanged - see the Scoring Bias header below) then ranks the
        // candidates and the best one always wins. The ONLY way a tap resolves to nothing is
        // that literally no arrow fell inside the radius - two arrows being close together is
        // never, by itself, a reason to reject a tap; that is what the scoring stage is for.
        //
        // The radius is intentionally NOT a fixed value. It starts from a constant physical
        // size (baseTouchRadiusMm - a finger's contact patch does not change size when the
        // camera zooms out) and then GROWS on levels where arrows render small/densely packed,
        // via the three influence terms below. This replaces the previous design, which instead
        // shrank the radius to a fraction of the grid cell - that made large/dense levels
        // *stricter* than small ones, which is the opposite of what a forgiving system needs and
        // was the direct cause of the dead-tap/missed-detection reports on large levels.
        // DPI Influence is not a separate field here - it is the existing dpiScaleStrength field
        // in the DPI header below, shared with every other mm-to-pixel conversion in this class.
        // ------------------------------------------------------------------------------------

        [Header("Arrow Input Tuning — Touch Gathering (adaptive candidate radius)")]
        [Tooltip("The finger's base physical influence radius, in millimetres of physical screen, BEFORE the adaptive influence terms below " +
                 "are added. Screen/physical-space on purpose: a finger is a physical object of fixed size regardless of what's rendered on " +
                 "screen. This alone (with all influences at 0) reproduces a constant on-screen pixel radius on every level and device - the " +
                 "influence terms below are what let the radius grow further specifically on large/dense levels.\n\n" +
                 "INCREASE to make every level more forgiving by a flat amount. DECREASE to make the game stricter everywhere.\n" +
                 "Side effects: this is a gathering cutoff, not a score change, so raising it mainly reduces dead taps rather than increasing " +
                 "wrong-arrow picks - the winner among gathered candidates is still whichever scores best. Recommended range 3-5mm (~standard " +
                 "touch slop); default 4mm.")]
        [Min(0.1f)][SerializeField] private float baseTouchRadiusMm = 4f;

        [Tooltip("Absolute floor on the final touch radius in screen pixels, applied after every term below is summed. Guarantees a minimum " +
                 "forgiving radius even in a pathological combination (very low DPI, every influence at 0, etc).\n\n" +
                 "INCREASE to raise the guaranteed minimum forgiveness on every level. DECREASE (rarely needed) to allow a stricter effective " +
                 "radius through.\nRecommended range 4-10px; default 6px.")]
        [Min(1f)][SerializeField] private float minTouchRadiusPx = 6f;

        [Tooltip("Absolute ceiling on the final touch radius in screen pixels, applied after every term below is summed. This is the sanity " +
                 "bound that keeps the adaptive growth on very large/dense levels from becoming unbounded - the gathering stage is deliberately " +
                 "generous (see the header comment above), so this ceiling, not the individual influence terms, is what ultimately limits how " +
                 "far a tap can reach on the very largest boards.\n\n" +
                 "INCREASE if the very largest/densest levels still show dead taps at their computed radius (check the debug log's 'tolerance' " +
                 "value against this ceiling). DECREASE to cap forgiveness more tightly regardless of level size.\n" +
                 "Side effects: raising this only ever helps dead-tap rate, never wrong-arrow rate, because the scoring stage still always picks " +
                 "the nearest-scoring candidate among whatever was gathered. Recommended range 80-200px; default 150px.")]
        [Min(1f)][SerializeField] private float maxTouchRadiusPx = 150f;

        [Tooltip("Multiplies the level's average rendered arrow half-width (in current on-screen pixels) and adds it to the touch radius - the " +
                 "'Arrow rendered width' factor. Averaged across every currently registered arrow (themes can render at different widths), and " +
                 "recomputed automatically whenever an arrow registers/unregisters (level load, exit, eraser), never per-frame.\n\n" +
                 "INCREASE to scale the radius up specifically in proportion to how fat the arrows currently look - a level with visually thick " +
                 "lines gets a bigger bonus than one with thin lines, independent of grid density. DECREASE toward 0 to make the radius depend " +
                 "only on the base mm value and the grid/camera terms below.\n" +
                 "Side effects: safe to raise - it only affects the gathering cutoff, not which candidate wins. Recommended range 0.5-2; " +
                 "default 1.25.")]
        [Range(0f, 3f)][SerializeField] private float arrowWidthInfluence = 1.25f;

        [Tooltip("How strongly the touch radius grows as the current on-screen grid-cell size shrinks BELOW referenceCellPx - the primary " +
                 "'large/dense level' signal, since PlayFormationIntro zooms out further to fit a bigger board, shrinking every cell on screen. " +
                 "Adds gridSizeInfluence * (referenceCellPx - currentCellPx) pixels; never SUBTRACTS from the radius on levels whose cells are " +
                 "already bigger than the reference (the term is clamped at 0 there), so small/medium levels are unaffected by this term.\n\n" +
                 "INCREASE to make large/dense levels dramatically more forgiving relative to small ones - the main knob for fixing 'dead taps " +
                 "on large levels'. DECREASE toward 0 to keep the radius flat regardless of level size.\n" +
                 "Side effects: safe in the same sense as arrowWidthInfluence - gathering more candidates on a dense level does not change the " +
                 "winner, only whether a near-miss tap resolves to *something* instead of nothing. Watch the debug log's AMBIGUOUS flag on your " +
                 "densest levels if you push this very high, purely as a signal for further scoring-side tuning. Recommended range 0.5-1.5; " +
                 "default 1.")]
        [Range(0f, 2f)][SerializeField] private float gridSizeInfluence = 1f;

        [Tooltip("The on-screen grid-cell size (pixels) considered 'normal' - roughly what an Easy/Medium level looks like. Levels whose " +
                 "current cell size is smaller than this get the gridSizeInfluence bonus above; levels at or above it get none. Derived from " +
                 "this project's own level data (Easy/Medium levels render cells around 45-65px at ~400dpi); adjust if your level set's typical " +
                 "size differs.\n\n" +
                 "INCREASE to widen the range of level sizes that receive a grid-size bonus. DECREASE to reserve the bonus for only the very " +
                 "largest/densest levels.\nRecommended range 40-80px; default 64px.")]
        [Min(10f)][SerializeField] private float referenceCellPx = 64f;

        [Tooltip("How strongly the touch radius grows as the camera's overall zoom (pixels per world unit) drops BELOW " +
                 "referencePxPerWorldUnit - the 'camera scale' signal, independent of grid spacing. Distinct from gridSizeInfluence: that term " +
                 "reacts to the grid's cell size specifically, this one reacts to raw zoom, so it also helps if the player manually pinch-zooms " +
                 "out on an otherwise small level. In this project grid spacing is constant across all levels, so the two terms usually move " +
                 "together - both are exposed because that need not stay true forever (a future level with different spacing, or the Overview " +
                 "toggle) and each is cheap to compute.\n\n" +
                 "INCREASE for extra forgiveness whenever the player is more zoomed out than the reference, on top of the grid-size term. " +
                 "DECREASE toward 0 to rely on gridSizeInfluence alone.\nRecommended range 0.25-1; default 0.5.")]
        [Range(0f, 2f)][SerializeField] private float cameraScaleInfluence = 0.5f;

        [Tooltip("Reference camera scale (screen pixels per world unit) that cameraScaleInfluence measures against. Roughly this project's " +
                 "typical Easy/Medium zoom level (referenceCellPx / grid spacing).\n\n" +
                 "INCREASE to extend the camera-scale bonus to less-zoomed-out cameras too. DECREASE to reserve it for only the most zoomed-out " +
                 "views.\nRecommended range 30-60; default 45.")]
        [Min(5f)][SerializeField] private float referencePxPerWorldUnit = 45f;

        [Header("Arrow Input Tuning — Scoring Bias (affects WHICH arrow wins)")]
        [Tooltip("Multiplies the effective hit-width used for both the line body and the head, without touching the LineRenderer's actual " +
                 "rendered width - visuals are unaffected. 1 = exactly the visible width (original behaviour). This is the single most " +
                 "effective 'make everything feel more forgiving' knob, because it directly shrinks the raw distance every candidate is " +
                 "scored against, which both widens the direct-hit tier (score <= 0) and pulls every score closer to 0.\n\n" +
                 "INCREASE to make every arrow's effective tap footprint fatter than what's drawn - more taps land as direct hits, fewer as " +
                 "near-misses. DECREASE (below 1) to require a tap closer to the pixel-exact line than what's rendered.\n" +
                 "Side effects: unlike the radius/cutoff knobs above, this changes the SCORE, so it can shift which of two adjacent, both-in-" +
                 "range arrows wins - raising it narrows the score gap between a tap's true target and a nearby neighbour. Start with the " +
                 "radius knobs above before reaching for this one; only increase this if levels still feel too strict with a generous radius.")]
        [Range(0.5f, 3f)][SerializeField] private float lineWidthMultiplier = 1f;

        [Tooltip("Extra forgiveness, in screen pixels, added ONLY to the arrowhead's effective radius, on top of lineWidthMultiplier above. " +
                 "0 = original behaviour (head is exactly as forgiving as its own sprite size and the line width, whichever is larger). " +
                 "Distinct from headForwardExtension on ArrowLine (which controls how far ahead of the visible tip a tap still counts at all, " +
                 "i.e. the capsule's LENGTH) - this controls the capsule's effective WIDTH/radius, i.e. how far off to the side of that reach " +
                 "a tap still counts.\n\n" +
                 "INCREASE if players tend to aim at (and slightly miss) arrowheads specifically - a common real-device pattern, since the head " +
                 "is the most visually prominent target. DECREASE (rarely needed) to make the head no more forgiving than the body.\n" +
                 "Side effects: only affects taps near a head, so it's a comparatively safe knob to raise on its own - it can still tip a tap " +
                 "near a head-to-head crossing toward the wrong arrow if pushed very high.")]
        [Min(0f)][SerializeField] private float headBonusPx = 0f;

        [Tooltip("Shifts the threshold for what counts as a 'direct hit' (the tier where arrows merely NEAR the tap stop competing with one " +
                 "genuinely under it - see the direct-hit tier in ResolveArrowAt). 0 = original behaviour (direct hit means score <= 0, i.e. " +
                 "literally on the rendered pixels). A positive value lets a tap that landed just OUTSIDE an arrow still count as a 'direct " +
                 "hit' for tier purposes, so it isn't out-competed by a different arrow that's merely nearby but technically closer in raw " +
                 "distance.\n\n" +
                 "INCREASE if logs show a tap that visually landed on one arrow's line losing to a different, merely-nearby arrow because the " +
                 "nearby one's raw score happened to be a fraction of a pixel better. DECREASE (back toward 0) to require an exact on-pixel " +
                 "hit before the direct-hit tier applies.\n" +
                 "Side effects: a small value (1-3px) is very safe - it only resolves genuine near-ties in favour of 'was this basically on the " +
                 "line'. Large values start to blur the direct-hit tier into the general proximity tier, weakening its whole purpose.")]
        [Min(0f)][SerializeField] private float directHitBiasPx = 0f;

        [Header("Arrow Input Tuning — Free-First Picking (affects WHICH arrow wins)")]
        [Tooltip("When ON, a tap that has at least one FREE arrow (ArrowLine.CanBeRemove - its path ahead is clear) in range resolves " +
                 "to the best-ranked FREE arrow, even if a BLOCKED arrow is nearer or directly under the finger. Blocked arrows only win " +
                 "when no free arrow is in range, so a near-miss next to a free arrow can never cost a life. The usual ranking (direct-hit " +
                 "tier, draw order, proximity) is unchanged and simply runs among the free candidates. Ignored while the Eraser is active, " +
                 "because the Eraser can remove any arrow. The long-press aim guide also ignores it and shows the arrow actually pressed.\n\n" +
                 "OFF (default) = original behaviour: nearest/direct-hit arrow wins whether or not it is free.\n" +
                 "Side effects: makes the game easier - a blocked arrow can no longer be tapped on purpose to test it while a free arrow is " +
                 "within the touch radius.")]
        [SerializeField] private bool preferFreeArrows = false;

        // Parallel to _candidates: whether each candidate is a free arrow. Only filled while preferFreeArrows is on.
        private readonly List<bool> _candidateFree = new List<bool>(16);

        /// <summary>Runtime access to the free-first switch (e.g. for Remote Config or a debug menu).</summary>
        public bool PreferFreeArrows
        {
            get => preferFreeArrows;
            set => preferFreeArrows = value;
        }

        [Header("Arrow Input Tuning — Ambiguity (diagnostic only, never rejects a tap)")]
        [Tooltip("DIAGNOSTIC ONLY - this never rejects a tap. When the two best-matching arrows score within this many millimetres of each " +
                 "other, the resolve log flags the pick as AMBIGUOUS (it was effectively a coin flip) while still dispatching to the winner. " +
                 "By design: a deterministic nearest-arrow pick is a better experience here than a tap that does nothing, so the only tap ever " +
                 "thrown away is one where NO arrow was within tolerance. Use the flagged logs to tune the values above and to tell a genuine " +
                 "mis-score apart from an unavoidable tie. Set to 0 to stop flagging entirely.")]
        [Min(0f)][SerializeField] private float ambiguityMarginMm = 1f;

        [Header("Arrow Input Tuning — Drag/Pan Threshold (cutoff)")]
        [Tooltip("Distance in screen pixels, AT referenceDpi below, beyond which a single touch/click becomes a drag instead of a tap. " +
                 "Scaled to a physical distance using the device's real DPI at runtime so the same real-world finger movement behaves " +
                 "consistently across devices.\n\n" +
                 "INCREASE to make the game more tolerant of a finger drifting slightly during what's meant to be a tap (fewer taps " +
                 "accidentally read as drags). DECREASE to make panning start more readily from a smaller movement.\n" +
                 "Side effects: too high delays real pans from starting and can make a deliberate short drag feel unresponsive; too low makes " +
                 "an ordinary thumb-roll during a tap cancel it into a drag, which is the original problem this value exists to avoid.")]
        [Min(1f)][SerializeField] private float touchDragThreshold = 18f;

        [Tooltip("Absolute floor on the drag threshold in screen pixels, applied the same way as minTapRadiusPx. Was previously a hardcoded 6px.")]
        [Min(1f)][SerializeField] private float minDragThresholdPx = 6f;

        [Tooltip("Absolute ceiling on the drag threshold in screen pixels, applied the same way as maxTapRadiusPx.")]
        [Min(1f)][SerializeField] private float maxDragThresholdPx = 100f;

        [Tooltip("Hard cap on the drag threshold as a fraction of one grid cell on screen. A flat 18px is ~0.28 of a cell on a small level but " +
                 "~0.68 of a cell on a large one, which let a finger slide visibly onto a different arrow while still counting as a tap.")]
        [Range(0.2f, 1f)][SerializeField] private float maxDragThresholdInCells = 0.5f;

        [Header("Arrow Input Tuning — DPI")]
        [Tooltip("The DPI touchDragThreshold/tapRadiusMm above are defined against (this project's levels were originally tuned against a " +
                 "~1080x2400 @ ~400ppi profile).")]
        [Min(1f)][SerializeField] private float referenceDpi = 400f;

        [Tooltip("Used only when the device's real DPI can't be determined - Screen.dpi is documented as unreliable (frequently reports 0) on a " +
                 "meaningful fraction of Android devices, and this is the last-resort value after a native lookup also fails.")]
        [Min(1f)][SerializeField] private float fallbackDpi = 400f;

        [Tooltip("How strongly the device's actual DPI influences pixel tolerances, from 0 (ignore it entirely - every device gets exactly the " +
                 "same pixel tolerance, computed from referenceDpi) to 1 (original behaviour - fully scale by the device's real DPI, so every " +
                 "device gets the same PHYSICAL tolerance). 1 is correct in principle (a finger is a physical object of roughly constant size), " +
                 "but tablets typically report much lower DPI than phones for a very different viewing distance/interaction style, so a purely " +
                 "physical mm target may not be the right feel on both form factors from one setting.\n\n" +
                 "INCREASE toward 1 to prioritise consistent PHYSICAL finger-target sizing across every device. DECREASE toward 0 to prioritise " +
                 "consistent ON-SCREEN pixel sizing instead (closer to how the original, pre-DPI-aware version of this system behaved).\n" +
                 "Side effects: none on any single device once set - this only changes how tolerances compare ACROSS devices with different " +
                 "DPI, so it's best tuned by testing on both your smallest-DPI and largest-DPI target devices.")]
        [Range(0f, 1f)][SerializeField] private float dpiScaleStrength = 1f;

        [Header("Arrow Input Tuning — Long-Press Aim Guide (visual only, never moves an arrow)")]
        [Tooltip("How long, in seconds, a stationary press must be held before the aim-guide line activates. Purely visual - never triggers movement, " +
                 "never deducts a life, never changes what a normal tap does. Recommended range 0.3-0.5s; default 0.4s.")]
        [Min(0.05f)][SerializeField] private float longPressDurationSeconds = 0.4f;

        [Tooltip("Guide line width as a multiple of the target arrow's own rendered line width - forms a visible trajectory line without " +
                 "hiding the arrow underneath. Recommended range 1.5-2.5; default 1.8.")]
        [Min(1f)][SerializeField] private float longPressHighlightWidthMultiplier = 1.8f;

        [Tooltip("Guide line color, alpha included - drawn on a separate pooled LineRenderer, never touching the arrow's own material/color, so it " +
                 "can never fight with the wrong-move flash, hint blink, or base color.")]
        [SerializeField] private Color longPressHighlightColor = new Color(1f, 0.92f, 0.3f, 0.55f);

        [Tooltip("Optional camera controller for pinch zoom/pan. Auto-resolved from the game camera if left empty.")]
        [SerializeField] private CameraController cameraController;

        private float _cachedDpi = -1f;

        /// <summary>
        /// Device DPI, resolved once and cached (device DPI never changes mid-session).
        ///
        /// In the Editor this deliberately returns referenceDpi rather than Screen.dpi: the Game view
        /// reports the development monitor's DPI, which has nothing to do with any target device, so
        /// scaling against it would make Editor testing behave nothing like a real build.
        /// </summary>
        private float DeviceDpi
        {
            get
            {
                if (_cachedDpi <= 0f) _cachedDpi = ResolveDeviceDpi();
                return _cachedDpi;
            }
        }

        /// <summary>
        /// The DPI value actually used to convert mm/reference-px tuning values into screen pixels,
        /// blended between referenceDpi (dpiScaleStrength = 0) and the real DeviceDpi
        /// (dpiScaleStrength = 1) by dpiScaleStrength. At dpiScaleStrength = 1 - the default, and the
        /// value this project shipped with before dpiScaleStrength existed - this returns exactly
        /// DeviceDpi, so every formula below reproduces its original numeric result unless
        /// dpiScaleStrength is deliberately tuned away from 1.
        /// </summary>
        private float EffectiveScalingDpi()
        {
            float refDpi = Mathf.Max(1f, referenceDpi);
            float devDpi = Mathf.Max(1f, DeviceDpi);
            return Mathf.Lerp(refDpi, devDpi, Mathf.Clamp01(dpiScaleStrength));
        }

        private float ResolveDeviceDpi()
        {
#if UNITY_EDITOR
            return Mathf.Max(1f, referenceDpi);
#else
            float dpi = Screen.dpi;
            if (dpi > 0f)
            {
                Debug.Log($"[ArrowInputManager] DPI resolved via Screen.dpi: {dpi}");
                return dpi;
            }

#if UNITY_ANDROID
            dpi = TryGetAndroidDpi();
            if (dpi > 0f)
            {
                Debug.Log($"[ArrowInputManager] DPI resolved via native Android DisplayMetrics: {dpi}");
                return dpi;
            }
#endif

            Debug.Log($"[ArrowInputManager] DPI unavailable from Screen.dpi or native lookup - using documented fallback: {fallbackDpi}");
            return Mathf.Max(1f, fallbackDpi);
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        /// <summary>
        /// Reads DisplayMetrics.xdpi/ydpi directly from the current Android Activity's WindowManager.
        /// Wrapped entirely in a try/catch: any failure here just falls through to the documented
        /// fallback DPI rather than ever throwing out of this input-critical path.
        /// </summary>
        private float TryGetAndroidDpi()
        {
            try
            {
                using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var windowManager = activity.Call<AndroidJavaObject>("getWindowManager"))
                using (var display = windowManager.Call<AndroidJavaObject>("getDefaultDisplay"))
                using (var metrics = new AndroidJavaObject("android.util.DisplayMetrics"))
                {
                    display.Call("getMetrics", metrics);
                    float xdpi = metrics.Get<float>("xdpi");
                    float ydpi = metrics.Get<float>("ydpi");
                    if (xdpi > 0f && ydpi > 0f) return (xdpi + ydpi) * 0.5f;
                }
            }
            catch (System.Exception e)
            {
                if (debugLogs) Debug.LogWarning($"[ArrowInputManager] Native Android DPI lookup failed, will use documented fallback: {e.Message}");
            }
            return 0f;
        }
#endif

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void OnDestroy()
        {
            // Must be cleared: callers guard with Unity's overloaded null check, which only reports
            // "null" for a destroyed object if the reference itself is still this destroyed instance.
            // Leaving a stale Instance here let arrows register into a dead manager's registry on a
            // scene reload and then never receive a tap for their whole lifetime.
            if (Instance == this) Instance = null;
        }

        // ---------- Registration (called from ArrowLine.OnEnable/OnDisable) ----------
        public void Register(ArrowLine arrow)
        {
            if (arrow != null && !_registered.Contains(arrow))
            {
                _registered.Add(arrow);
                _avgArrowHalfWidthDirty = true; // level's arrow roster changed - see AverageArrowHalfWidthWorld
            }
        }

        public void Unregister(ArrowLine arrow)
        {
            if (_registered.Remove(arrow))
                _avgArrowHalfWidthDirty = true;

            // Safety net if the active arrow is destroyed/unregistered unexpectedly (e.g. StartExit
            // unregisters an exiting arrow before its own ReleaseActiveArrow call runs). Routed
            // through ReleaseActiveArrow itself - not a direct "ActiveArrow = null" - so
            // OnActiveArrowReleased still fires here too; otherwise that later ReleaseActiveArrow
            // call becomes a same-arrow no-op (ActiveArrow is already null) and the event that other
            // waiting logic (e.g. ArrowLine's Wrong-Move auto-resolve sweep) depends on to get a
            // second chance once the lock frees is silently swallowed.
            if (ActiveArrow == arrow)
                ReleaseActiveArrow(arrow);
        }

        // Cache for AverageArrowHalfWidthWorld - see that method. Invalidated (not recomputed) on every
        // Register/Unregister, so a burst of arrows registering at level load costs one O(n) pass total,
        // not one per arrow, and a tap between level loads costs zero passes (cache already valid).
        private float _cachedAvgArrowHalfWidthWorld = 0f;
        private bool _avgArrowHalfWidthDirty = true;

        /// <summary>
        /// Average rendered line half-width (world units) across every currently registered arrow -
        /// the "Arrow rendered width" signal feeding arrowWidthInfluence below. Averaged rather than
        /// sampled from one arrow because different arrow themes can serialize different LineRenderer
        /// widths (see ArrowLine.LineHalfWidthWorld), and this value is deliberately a single scalar
        /// shared by the whole gathering-radius formula, not a per-candidate term - it describes "how
        /// big do THIS LEVEL's arrows generally look", not any one arrow's exact width.
        /// </summary>
        private float AverageArrowHalfWidthWorld()
        {
            if (_avgArrowHalfWidthDirty)
            {
                float sum = 0f;
                int count = 0;
                for (int i = 0; i < _registered.Count; i++)
                {
                    var a = _registered[i];
                    if (a == null) continue;
                    sum += a.LineHalfWidthWorld;
                    count++;
                }
                _cachedAvgArrowHalfWidthWorld = count > 0 ? sum / count : 0f;
                _avgArrowHalfWidthDirty = false;
            }
            return _cachedAvgArrowHalfWidthWorld;
        }

        /// <summary>
        /// Fired whenever ReleaseActiveArrow actually clears the lock (input becomes free again).
        /// Static/centralized so a subscriber never has to worry about which ArrowInputManager
        /// instance is currently alive (see ArrowLine's static InputManager property for why that
        /// matters across scene reloads). Only current subscriber: ArrowLine's Wrong-Move
        /// auto-resolve sweep - a red arrow's path can become clear (see Dot.OnAnyOccupancyChanged)
        /// WHILE the lock is still held by whatever arrow is mid-exit-animation, so that arrow needs
        /// a second chance to check once the lock actually frees, not only when occupancy changes.
        /// Does not change anything about how/when the lock itself is acquired or released - purely
        /// an additional notification on top of the existing, unchanged mechanism.
        /// </summary>
        public static event System.Action OnActiveArrowReleased;

        /// <summary>
        /// Called by an ArrowLine once its movement/animation is fully settled -
        /// successful exit, blocked-and-returned-to-origin, or eraser-destroyed.
        /// This is the only way the lock is released; nothing times out or auto-clears.
        /// </summary>
        public void ReleaseActiveArrow(ArrowLine arrow)
        {
            if (ActiveArrow == arrow)
            {
                if (debugLogs) Debug.Log($"[ArrowInputManager] '{arrow.name}' released input lock.");
                ActiveArrow = null;
                OnActiveArrowReleased?.Invoke();
            }
        }

        /// <summary>
        /// Auto-advance entry point for the Wrong-Move auto-resolve feature (see ArrowLine's static
        /// sweep) - mirrors Dispatch's lock-acquire/exception-safety pattern exactly, but is a
        /// distinct method so the actual tap-resolution/gesture system (HandleGestures,
        /// ResolveArrowAt, Dispatch itself) stays completely untouched. Calls TryAdvance() directly
        /// rather than ReceiveTap(), since ReceiveTap's Eraser branch is a player-initiated action
        /// with no meaning for an automatic trigger - only the movement/exit logic applies here.
        ///
        /// Returns false (does nothing) if the lock is busy, input is suspended, or the arrow can't
        /// currently accept a tap - the caller should simply do nothing further; the next occupancy-
        /// change or lock-release event will retry.
        /// </summary>
        public bool TryAutoAdvance(ArrowLine arrow)
        {
            if (arrow == null || InputSuspended || ActiveArrow != null || !arrow.CanAcceptTap)
                return false;

            ActiveArrow = arrow;
            if (debugLogs) Debug.Log($"[ArrowInputManager] '{arrow.name}' auto-acquired input lock (Wrong-Move path cleared).");
            try
            {
                // false: this is the system auto-advancing an arrow whose path just cleared, not a
                // real player tap - must not count toward VoiceOverManager's successful-tap total.
                arrow.TryAdvance(false);
            }
            catch
            {
                if (ActiveArrow == arrow) ActiveArrow = null;
                throw;
            }
            return true;
        }

        private void Update()
        {
            bool hasInput = Input.touchCount > 0
                         || Input.GetMouseButton(0)
                         || Input.GetMouseButtonDown(0)
                         || Input.GetMouseButtonUp(0);

            // Fast path: nothing happening and nothing to clean up.
            if (!hasInput && CurrentGestureState == GestureState.None) return;

            var cam = Camera.main;

            bool gatesOpen = cam != null
                          && (GameMode.I == null || GameMode.IsPlay)
                          && (LevelManager.Instance == null || LevelManager.Instance.levelState == LevelState.Playing);

            // Previously these gates did a bare `return`, which FROZE the gesture mid-flight instead
            // of ending it: if levelState changed while a finger was down (a popup opening, the level
            // completing, lives hitting zero), _validTap/_startPosition survived, and a release that
            // arrived after the state flipped back to Playing dispatched a tap the player began in a
            // completely different game state. Cancelling the gesture makes that impossible.
            if (!gatesOpen || !hasInput)
            {
                if (CurrentGestureState != GestureState.None)
                {
                    ResetGesture();
                    ResolveCameraController(cam)?.ProcessGesture(GestureState.None, CurrentPointerScreenPosition);
                }
                return;
            }

            HandleGestures(cam);
            UpdateLongPress(cam);

            // Pushed synchronously, in this same call, rather than left for CameraController's own
            // Update() to poll - two independent Update() methods sharing state have no guaranteed
            // relative order in Unity, and that race showed up as jerky panning.
            ResolveCameraController(cam)?.ProcessGesture(CurrentGestureState, CurrentPointerScreenPosition);
        }

        private CameraController ResolveCameraController(Camera cam)
        {
            if (cameraController == null && cam != null)
                cameraController = cam.GetComponent<CameraController>();
            // Normalized through Unity's operator== so the `?.` at the call sites can't sail past a
            // destroyed controller during a scene teardown.
            return cameraController ? cameraController : null;
        }

        private void HandleGestures(Camera cam)
        {
            // 2+ touches (a real pinch, OR an incidental resting palm/extra finger alongside a real
            // tap, OR 3+ touches) all cancel single-finger gesture tracking the same way.
            if (Input.touchCount >= 2)
            {
                _inPinch = true;
                _validTap = false;
                _isDragging = false;
                _startedOverUI = false;
                _fingerId = -1;
                CurrentGestureState = GestureState.MultiTouch;
                CancelLongPress();
                return;
            }

            if (Input.touchCount == 1)
            {
                Touch touch = Input.GetTouch(0);

                switch (touch.phase)
                {
                    case TouchPhase.Began:
                        BeginGesture(touch.position, touch.fingerId);
                        break;

                    case TouchPhase.Moved:
                    case TouchPhase.Stationary:
                        if (_inPinch && _fingerId == -1)
                        {
                            // Dropping from a pinch back to one finger used to leave the survivor
                            // completely dead (its fingerId never matched the cleared _fingerId), so
                            // neither tapping nor panning worked until the player lifted and re-placed
                            // it. Re-adopt it as a pan-only gesture instead - never as a tap, since
                            // the player didn't intend one.
                            _inPinch = false;
                            _fingerId = touch.fingerId;
                            _startPosition = touch.position;
                            _validTap = false;
                            _isDragging = true;
                            _startedOverUI = IsPointerOverUI(touch.fingerId);
                            CurrentGestureState = _startedOverUI ? GestureState.None : GestureState.Panning;
                        }
                        UpdateDragState(cam, touch.position, touch.fingerId);
                        break;

                    case TouchPhase.Ended:
                        // !_longPressActive: a gesture the long-press highlight already consumed
                        // (arrow was shown highlighted) must not ALSO dispatch a normal tap on
                        // release - it's a visual guide, not a movement trigger. A gesture that
                        // never crossed the long-press threshold is completely unaffected.
                        if (_validTap && !_isDragging && !_inPinch && !_startedOverUI && !_longPressActive && touch.fingerId == _fingerId)
                            TryDispatchAt(cam, touch.position);
                        ResetGesture();
                        break;

                    case TouchPhase.Canceled:
                        // A cancelled touch is the OS taking the gesture away (system gesture, incoming
                        // call, notification shade). It used to fall into the same branch as Ended and
                        // fire a tap the player never completed.
                        ResetGesture();
                        break;
                }
                return;
            }

            // Mouse fallback keeps editor/desktop testing working the same way it does on device.
            if (Input.GetMouseButtonDown(0))
            {
                BeginGesture(Input.mousePosition, -1);
            }
            else if (Input.GetMouseButton(0))
            {
                UpdateDragState(cam, Input.mousePosition, -1);
            }
            else if (Input.GetMouseButtonUp(0))
            {
                if (_validTap && !_isDragging && !_inPinch && !_startedOverUI && !_longPressActive)
                    TryDispatchAt(cam, Input.mousePosition);

                ResetGesture();
            }
        }

        private void BeginGesture(Vector2 screenPos, int fingerId)
        {
            _inPinch = false;
            _isDragging = false;
            _fingerId = fingerId;
            _startPosition = screenPos;
            CurrentPointerScreenPosition = screenPos;
            _pressStartTime = Time.unscaledTime;
            _longPressTriggered = false;

            // A gesture that starts on uGUI belongs to uGUI. Without this, every HUD press (Hint,
            // Grid, Destroyer, Settings, even a decorative image with Raycast Target left on) also
            // punched through to whichever arrow happened to sit underneath the button - and because
            // this class runs at execution order -100, the arrow moved BEFORE the button's onClick
            // even fired. Captured once here rather than re-tested per frame: a finger that slides
            // off a button mid-press still belongs to that button's gesture.
            _startedOverUI = IsPointerOverUI(fingerId);
            if (_startedOverUI)
            {
                _validTap = false;
                CurrentGestureState = GestureState.None;
                return;
            }

            _validTap = true;
            CurrentGestureState = GestureState.TapCandidate;

            // NOTE: the candidate arrow is deliberately NOT resolved here. It is resolved at release
            // (TryDispatchAt). Touch-down is the noisiest sample a touchscreen produces - the reported
            // centroid migrates by several pixels as the contact patch grows - and with the drag
            // threshold reaching ~0.68 of a grid cell on the larger levels, a finger could land on one
            // arrow, slide visibly onto another, release, and still move the first one. Resolving at
            // release always agrees with where the player can actually see their finger.
        }

        private bool IsPointerOverUI(int fingerId)
        {
            if (!blockTapsOverUI) return false;

            var es = EventSystem.current;
            if (es == null) return false;
            return fingerId >= 0 ? es.IsPointerOverGameObject(fingerId) : es.IsPointerOverGameObject();
        }

        private void UpdateDragState(Camera cam, Vector2 screenPos, int fingerId)
        {
            if (fingerId != _fingerId) return;

            CurrentPointerScreenPosition = screenPos;

            if (_validTap && Vector2.Distance(screenPos, _startPosition) > ResolveDragThresholdPx(cam))
            {
                _validTap = false;
                _isDragging = true;
                CurrentGestureState = GestureState.Panning;
                // Finger moved past the drag threshold - no longer a stationary hold, so any
                // highlight already showing (or about to) must go away; normal drag/pan is
                // completely unaffected by any of this.
                CancelLongPress();
            }
        }

        private void ResetGesture()
        {
            _validTap = false;
            _isDragging = false;
            _inPinch = false;
            _startedOverUI = false;
            _fingerId = -1;
            _startPosition = Vector2.zero;
            CurrentGestureState = GestureState.None;
            _longPressTriggered = false;
            CancelLongPress();
        }

        /// <summary>
        /// Long-press-to-highlight-path: purely a duration check layered onto the SAME per-frame
        /// gesture state this class already tracks (TapCandidate = a stationary, not-yet-resolved
        /// press) - no new polling loop, no change to tap/drag/pinch classification. Resolves the
        /// target arrow with the same ResolveArrowAt a real tap uses, except free-first picking
        /// (preferFreeArrows) is bypassed so the guide shows the arrow under the finger - but this method only
        /// ever reads state and draws a line; it never calls TryAdvance/ReceiveTap/Dispatch, so it
        /// cannot move an arrow or affect life/wrong-move/eraser logic. Called once per frame from
        /// Update(), only while a gesture is actually in flight (Update's own early-return already
        /// skips this when nothing is happening).
        /// </summary>
        private void UpdateLongPress(Camera cam)
        {
            if (_longPressActive)
            {
                // Cancel automatically if the highlighted arrow stops being highlightable for any
                // reason (e.g. it starts moving via the Wrong-Move auto-resolve feature while the
                // player is still holding) - the highlight assumes a static arrow and must never
                // show a stale/wrong path.
                if (_longPressArrow == null || !_longPressArrow.CanAcceptTap)
                    CancelLongPress();
                return; // already showing (or already decided not to) - nothing else to do until the gesture ends
            }

            if (_longPressTriggered || CurrentGestureState != GestureState.TapCandidate) return;
            if (Time.unscaledTime - _pressStartTime < longPressDurationSeconds) return;

            _longPressTriggered = true; // only ever attempt resolution once per gesture, hit or miss

            // Free-first is skipped here: the guide must show the arrow actually under the finger, even a blocked one.
            var arrow = ResolveArrowAt(cam, CurrentPointerScreenPosition, allowFreeFirst: false);
            if (arrow == null) return; // held over empty space / nothing eligible - no highlight, release still behaves as a normal tap

            ShowLongPressHighlight(arrow);
        }

        /// <summary>
        /// Activates the pooled guide line as a straight, grid-aligned ray from `arrow`'s head to
        /// the grid boundary in its current facing direction - an aiming/trajectory line, not a
        /// copy of the arrow's own path. Direction and head cell come from TryGetHeadAndFacing
        /// (the exact same facing computation StepOnce/CanBeRemove use internally); the boundary is
        /// found by walking GridManager.GetDotByGrid cell-by-cell until a cell has no Dot - the
        /// same rule ArrowLine.FindDotByGrid itself uses, so this respects the grid's real runtime
        /// shape (cells can be pruned via DeleteNotUsedDots) rather than assuming a plain rectangle.
        /// Reuses one LineRenderer for the whole session - see EnsureLongPressHighlightLine.
        /// </summary>
        private void ShowLongPressHighlight(ArrowLine arrow)
        {
            if (!arrow.TryGetHeadAndFacing(out Vector2Int headGrid, out Vector2Int dir)) return;

            var grid = GridManager.I;
            if (grid == null) return;

            Vector2Int lastValid = headGrid;
            int maxSteps = grid.width + grid.height; // always sufficient to cross the whole board
            for (int step = 1; step <= maxSteps; step++)
            {
                Vector2Int probe = headGrid + dir * step;
                if (grid.GetDotByGrid(probe) == null) break;
                lastValid = probe;
            }

            if (lastValid == headGrid) return; // head is already at the boundary - nothing to draw

            var headDot = grid.GetDotByGrid(headGrid);
            var endDot = grid.GetDotByGrid(lastValid);
            if (headDot == null || endDot == null) return; // defensive - shouldn't happen given the walk above

            var sourceLine = arrow.RenderedLine;
            float z = sourceLine != null && sourceLine.positionCount > 0
                ? sourceLine.GetPosition(sourceLine.positionCount - 1).z
                : headDot.transform.position.z; // matches the arrow's own render depth so the guide never z-fights with it

            Vector3 headWorld = headDot.transform.position; headWorld.z = z;
            Vector3 endWorld = endDot.transform.position; endWorld.z = z;

            EnsureLongPressHighlightLine();

            _longPressHighlightLine.positionCount = 2;
            _longPressHighlightLine.SetPosition(0, headWorld);
            _longPressHighlightLine.SetPosition(1, endWorld);
            _longPressHighlightLine.startWidth = _longPressHighlightLine.endWidth =
                arrow.LineHalfWidthWorld * 2f * longPressHighlightWidthMultiplier;

            // Match the target's own sorting layer and draw one step behind it, per-activation
            // (not just at creation) so this works correctly regardless of which theme/sorting
            // layer the currently-held arrow happens to use.
            if (sourceLine != null)
            {
                _longPressHighlightLine.sortingLayerID = sourceLine.sortingLayerID;
                _longPressHighlightLine.sortingOrder = sourceLine.sortingOrder - 1;
            }

            _longPressHighlightLine.enabled = true;
            _longPressActive = true;
            _longPressArrow = arrow;
        }

        /// <summary>
        /// Hides the guide (if showing) and clears long-press tracking for the current gesture.
        /// Safe to call unconditionally - a no-op when nothing is active.
        /// </summary>
        private void CancelLongPress()
        {
            if (_longPressHighlightLine != null) _longPressHighlightLine.enabled = false;
            _longPressActive = false;
            _longPressArrow = null;
        }

        /// <summary>
        /// Lazily creates the single pooled guide LineRenderer on first use for the whole session -
        /// never per-arrow, never per-long-press, so long-pressing repeatedly allocates nothing
        /// beyond the one-time GameObject/Material/LineRenderer here.
        /// </summary>
        private void EnsureLongPressHighlightLine()
        {
            if (_longPressHighlightLine != null) return;

            var go = new GameObject("LongPressAimGuide");
            go.transform.SetParent(transform, false);
            _longPressHighlightLine = go.AddComponent<LineRenderer>();
            _longPressHighlightLine.useWorldSpace = true;
            _longPressHighlightLine.textureMode = LineTextureMode.Stretch;
            _longPressHighlightLine.numCapVertices = 4;
            _longPressHighlightLine.numCornerVertices = 4;
            _longPressHighlightLine.material = new Material(Shader.Find("Sprites/Default"));
            _longPressHighlightLine.startColor = _longPressHighlightLine.endColor = longPressHighlightColor;
            _longPressHighlightLine.enabled = false;
        }

        /// <summary>
        /// Screen pixels per world unit at the camera's current zoom, or 0 if it can't be determined
        /// (no camera, or a perspective camera, where a single scalar cannot describe the mapping).
        /// Callers must treat 0 as "unavailable" and fall back to an unscaled measure.
        /// </summary>
        private float PxPerWorldUnit(Camera cam)
        {
            if (cam == null || !cam.orthographic || cam.orthographicSize <= 0f) return 0f;
            return Screen.height / (2f * cam.orthographicSize);
        }

        /// <summary>
        /// One grid cell's size in screen pixels at the camera's current zoom, or 0 if it can't be
        /// determined. Used to keep the screen-space tolerances below scaled to the board the player
        /// is actually looking at, not just to the physical screen.
        /// </summary>
        private float GridCellPx(Camera cam)
        {
            var grid = GridManager.I;
            if (grid == null) return 0f;

            float pxPerWorldUnit = PxPerWorldUnit(cam);
            return pxPerWorldUnit > 0f ? grid.spacing * pxPerWorldUnit : 0f;
        }

        private float ResolveDragThresholdPx(Camera cam)
        {
            float px = touchDragThreshold * (EffectiveScalingDpi() / Mathf.Max(1f, referenceDpi));

            float cellPx = GridCellPx(cam);
            if (cellPx > 0f) px = Mathf.Min(px, cellPx * maxDragThresholdInCells);

            // Order matches ResolveTapRadiusPx below - see its comment for why the absolute floor is
            // applied LAST (able to override the grid-cell cap on very dense levels), preserving the
            // exact behaviour of the original hardcoded 6px floor.
            return Mathf.Clamp(px, minDragThresholdPx, maxDragThresholdPx);
        }

        /// <summary>
        /// The adaptive TOUCH GATHERING radius, in screen pixels - see the "Touch Gathering" header
        /// comment above the tunables for the full reasoning. Every registered arrow whose signed
        /// distance to the tap point falls within this radius becomes a candidate for scoring; this
        /// method controls ONLY that gathering cutoff, never which candidate wins.
        ///
        /// Built from a constant physical base (baseTouchRadiusMm) plus three influence terms that
        /// each add MORE radius specifically when the current level/zoom makes arrows render smaller
        /// than a reference level - so small/medium levels stay close to the physical base, and only
        /// large/dense levels (where arrows are visually tiny) receive the extra forgiveness they
        /// need. None of the terms can ever shrink the radius below the base; the final min/max clamp
        /// is the only hard bound.
        /// </summary>
        private float ResolveTouchRadiusPx(Camera cam, float pxPerWorldUnit)
        {
            float radius = baseTouchRadiusMm * (EffectiveScalingDpi() / 25.4f);

            if (pxPerWorldUnit > 0f)
                radius += arrowWidthInfluence * AverageArrowHalfWidthWorld() * pxPerWorldUnit;

            float cellPx = GridCellPx(cam);
            if (cellPx > 0f && cellPx < referenceCellPx)
                radius += gridSizeInfluence * (referenceCellPx - cellPx);

            if (pxPerWorldUnit > 0f && pxPerWorldUnit < referencePxPerWorldUnit)
                radius += cameraScaleInfluence * (referencePxPerWorldUnit - pxPerWorldUnit);

            return Mathf.Clamp(radius, minTouchRadiusPx, maxTouchRadiusPx);
        }

        /// <summary>
        /// Finds which registered arrow (if any) the player meant to tap, entirely in SCREEN SPACE:
        /// the arrow whose rendered line passes closest to the tap point wins, provided it is within
        /// the tolerance from ResolveTapRadiusPx.
        ///
        /// This replaces the previous approach (collect every arrow whose padded EdgeCollider2D
        /// overlapped the point, then tie-break on world-space distance to its node path), which had
        /// three separate ways to pick the wrong arrow:
        ///  - the candidate FILTER used the collider - inflated by edgeRadius AND a forward head
        ///    extension - while the TIE-BREAK used the node path, which knows about neither. Near a
        ///    head the two disagreed, so an arrow could win the filter and lose the tie-break to one
        ///    the finger was never near.
        ///  - `dist < bestDist` is strict, so a tap equidistant between two arrows always went to
        ///    whichever registered FIRST, i.e. arbitrary level-asset order - repeatable, which is why
        ///    certain spots felt reliably wrong.
        ///  - the tolerance was world-space (tapPadding), so it was ~3x more forgiving on a small
        ///    level than on a large one.
        /// Measuring against the LineRenderer - the exact geometry the player can see - removes all
        /// three at once, and means the EdgeCollider2D is no longer consulted for input at all.
        ///
        /// Scoring is now SIGNED and width-aware (ArrowLine.ScreenSignedDistance): a negative score
        /// means the finger is literally on the drawn arrow. That is a pixel-accurate test computed
        /// analytically - a line's lit pixels ARE the points within half its width of the polyline -
        /// so it needs no GPU readback. On top of that signed score sit three rules:
        ///
        ///  1. DIRECT-HIT TIER. If any arrow is under the finger, arrows merely NEAR the finger stop
        ///     competing altogether. This is what stops a long arrow whose body happens to pass close
        ///     by from stealing a tap that landed squarely on a short one.
        ///  2. DRAW-ORDER TIEBREAK. Where two arrows cross and both are genuinely under the finger,
        ///     the one rendered on top wins - it is the only one the player can see there. Previously
        ///     this resolved to arbitrary registration order.
        ///  3. AMBIGUITY IS DIAGNOSTIC ONLY. When the top two candidates are close enough that the
        ///     pick is effectively a coin flip, that fact is LOGGED but never acts as a veto. A tap
        ///     that lands within tolerance always resolves to the best-ranked arrow. This is a
        ///     deliberate product decision: for this game a deterministic nearest-arrow pick is a
        ///     better experience than a tap that silently does nothing, even though the pick is
        ///     occasionally not the arrow the player meant.
        ///
        /// The ONLY reason a tap resolves to nothing is that no arrow fell within tolerance at all.
        ///
        /// Runs once per tap, not per frame, and reuses its scratch lists so it stays allocation-free.
        /// </summary>
        private ArrowLine ResolveArrowAt(Camera cam, Vector2 screenPos, bool allowFreeFirst = true)
        {
            float pxPerWorldUnit = PxPerWorldUnit(cam);
            float touchRadiusPx = ResolveTouchRadiusPx(cam, pxPerWorldUnit); // adaptive gathering cutoff - nothing beyond this can win

            _candidates.Clear();
            _candidateScores.Clear();
            _candidateFree.Clear();
            bool anyDirectHit = false;

            // Free-first picking (see preferFreeArrows). Off while the Eraser is armed: it removes any arrow, free or not.
            bool freeFirst = preferFreeArrows && allowFreeFirst
                          && !(LevelManager.Instance != null && LevelManager.Instance.eraserActive);

            for (int i = 0; i < _registered.Count; i++)
            {
                var arrow = _registered[i];
                if (arrow == null) continue;

                // Excluded up front rather than picked and then rejected: an exiting/returning arrow
                // must never shadow a perfectly tappable arrow lying behind it.
                if (!arrow.CanAcceptTap) continue;

                // Falls back to the old unsigned measure only under a perspective camera, where a
                // single px-per-world-unit scalar cannot describe the projection. lineWidthMultiplier/
                // headBonusPx are pure tuning biases on top of the same signed-distance formula - see
                // the tuning header comment above these fields.
                float score = pxPerWorldUnit > 0f
                    ? arrow.ScreenSignedDistance(cam, screenPos, pxPerWorldUnit, lineWidthMultiplier, headBonusPx)
                    : arrow.ScreenDistanceToPath(cam, screenPos);

                if (score > touchRadiusPx) continue;

                if (score <= directHitBiasPx) anyDirectHit = true;
                _candidates.Add(arrow);
                _candidateScores.Add(score);
                if (freeFirst) _candidateFree.Add(arrow.CanBeRemove());
            }

            // Free-first: if any gathered candidate is free, only free candidates compete from here on - and the direct-hit
            // tier is re-evaluated among them, so a blocked arrow under the finger cannot suppress a free arrow merely near it.
            bool restrictToFree = false;
            if (freeFirst)
            {
                for (int i = 0; i < _candidateFree.Count; i++)
                {
                    if (_candidateFree[i]) { restrictToFree = true; break; }
                }

                if (restrictToFree)
                {
                    anyDirectHit = false;
                    for (int i = 0; i < _candidates.Count; i++)
                    {
                        if (_candidateFree[i] && _candidateScores[i] <= directHitBiasPx) { anyDirectHit = true; break; }
                    }
                }
            }

            ArrowLine best = null, runnerUp = null;
            float bestScore = float.MaxValue, runnerUpScore = float.MaxValue;

            for (int i = 0; i < _candidates.Count; i++)
            {
                float score = _candidateScores[i];

                // Free-first: blocked arrows sit out while at least one free arrow is in range.
                if (restrictToFree && !_candidateFree[i]) continue;

                // Rule 1: an arrow that is only NEAR the tap cannot compete with one under it.
                if (anyDirectHit && score > directHitBiasPx) continue;

                var arrow = _candidates[i];

                if (best == null || IsBetterCandidate(arrow, score, best, bestScore, anyDirectHit))
                {
                    runnerUp = best;
                    runnerUpScore = bestScore;
                    best = arrow;
                    bestScore = score;
                }
                else if (runnerUp == null || IsBetterCandidate(arrow, score, runnerUp, runnerUpScore, anyDirectHit))
                {
                    runnerUp = arrow;
                    runnerUpScore = score;
                }
            }

            // The one and only rejection: nothing was within tolerance. A tap that DID land on or
            // near an arrow is never thrown away, however close the runner-up was.
            if (best == null) return null;

            if (debugLogs)
            {
                // Rule 3: reported, never enforced. A close margin here means the pick was effectively
                // a coin flip - useful when tuning tapRadiusMm or diagnosing a "wrong arrow moved"
                // report, since it distinguishes a genuine mis-score from an unavoidable tie.
                float margin = ResolveAmbiguityMarginPx();
                bool ambiguous = runnerUp != null && margin > 0f && runnerUpScore - bestScore < margin;

                // Breakdown is computed HERE, not in the scoring loop above - it duplicates a small
                // amount of ArrowLine's distance math, but only for the winner (never for every
                // candidate, and never when debugLogs is off), so the per-candidate hot loop this
                // method runs for every registered arrow on every tap stays exactly as cheap as it
                // was before this logging existed.
                var winBreak = best.ScreenSignedDistanceBreakdown(cam, screenPos, pxPerWorldUnit, lineWidthMultiplier, headBonusPx);
                string runnerUpInfo = runnerUp != null ? $"'{runnerUp.name}' @ {runnerUpScore:F1}px" : "none";
                string diffInfo = runnerUp != null ? $"{(runnerUpScore - bestScore):F1}px" : "-";

                Debug.Log($"[ArrowInputManager] TAP → '{best.name}' | " +
                          $"signedDistance(body={winBreak.body:F1}px head={winBreak.head:F1}px) headBonus={headBonusPx:F1}px " +
                          $"finalScore={bestScore:F1}px | runnerUp={runnerUpInfo} diff={diffInfo} | " +
                          $"touchRadius={touchRadiusPx:F1}px ({(anyDirectHit ? "direct hit" : "gathered")}) | candidates={_candidates.Count}" +
                          (freeFirst ? $" | freeFirst={(restrictToFree ? "free only" : "no free in range")}" : "") +
                          (ambiguous
                              ? $" | AMBIGUOUS (margin {margin:F1}px)."
                              : "."));
            }

            return best;
        }

        /// <summary>
        /// True if (a, scoreA) should beat (b, scoreB).
        ///
        /// Inside the direct-hit tier both arrows are genuinely beneath the finger, so DRAW ORDER
        /// decides rather than a sub-pixel distance difference the player cannot perceive: only the
        /// topmost arrow is visible at that point, so it is the one they aimed at. This is the single
        /// thing a GPU pixel-picking pass would have got right for free, and here it costs one integer
        /// comparison. Outside that tier nothing is under the finger and nothing occludes anything,
        /// so plain proximity is the only meaningful signal.
        /// </summary>
        private static bool IsBetterCandidate(ArrowLine a, float scoreA, ArrowLine b, float scoreB, bool directTier)
        {
            if (directTier && a.SortingOrder != b.SortingOrder)
                return a.SortingOrder > b.SortingOrder;

            return scoreA < scoreB;
        }

        /// <summary>
        /// The ambiguity-reporting threshold in screen pixels, converted from millimetres the same way
        /// the tap radius is. Feeds logging only - it can never cause a tap to be rejected. Returns 0
        /// when flagging is switched off.
        /// </summary>
        private float ResolveAmbiguityMarginPx()
        {
            if (ambiguityMarginMm <= 0f) return 0f;
            return ambiguityMarginMm * (EffectiveScalingDpi() / 25.4f);
        }

        private void TryDispatchAt(Camera cam, Vector2 screenPos)
        {
            var arrow = ResolveArrowAt(cam, screenPos);
            if (arrow != null) Dispatch(arrow);
        }

        /// <summary>
        /// The single dispatch gate. This is the ONLY path by which a tap reaches an ArrowLine,
        /// and it hard-gates on InputSuspended, ActiveArrow == null, and CanAcceptTap. Because
        /// Eraser handling lives inside the same ArrowLine.ReceiveTap() call, Eraser taps are
        /// automatically subject to all three of these same gates.
        /// </summary>
        private void Dispatch(ArrowLine arrow)
        {
            if (arrow == null) return;

            if (InputSuspended)
            {
                if (debugLogs) Debug.Log($"[ArrowInputManager] Tap on '{arrow.name}' ignored - input is currently suspended.");
                return;
            }

            if (ActiveArrow != null)
            {
                if (debugLogs) Debug.Log($"[ArrowInputManager] Tap on '{arrow.name}' ignored - '{ActiveArrow.name}' is currently active.");
                return;
            }

            if (!arrow.CanAcceptTap)
            {
                if (debugLogs) Debug.Log($"[ArrowInputManager] Tap on '{arrow.name}' ignored - arrow cannot currently accept a tap.");
                return;
            }

            ActiveArrow = arrow;
            if (debugLogs) Debug.Log($"[ArrowInputManager] '{arrow.name}' acquired input lock.");
            try
            {
                arrow.ReceiveTap();
            }
            catch
            {
                // Never leave the whole level's input permanently frozen because of an exception
                // somewhere downstream of this call. Release the lock if this arrow still holds it,
                // then let the original exception propagate exactly as before.
                if (ActiveArrow == arrow) ActiveArrow = null;
                throw;
            }
        }
    }
}
