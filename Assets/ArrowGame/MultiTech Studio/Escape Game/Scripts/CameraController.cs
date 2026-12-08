using UnityEngine;
#if MT_DOTWEEN
using DG.Tweening;
#endif

namespace MultiTechStudio.EscapeGame
{
    /// <summary>
    /// Provides pinch-and-pan controls for the orthographic gameplay camera.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private GameObject background;
        [Header("Zoom Settings")]
        [SerializeField] private float minZoom = 3f;
        public float maxZoom = 12f;
        [SerializeField] private float zoomSpeed = 0.5f;
        [SerializeField] private float scrollWheelSensitivity = 2f;

        [Header("Zoom Limits (% of the level's own base/fit zoom)")]
        [Tooltip("100 = the level's base zoom (the formation intro's fit-to-level size, or LevelAsset.camSize before that runs). " +
                 "minZoom/maxZoom above are re-derived from this level's base zoom and these two percentages every time a level's zoom " +
                 "baseline is set (SetZoom), so they apply identically to every level regardless of its size. " +
                 "Orthographic size and visual zoom are INVERSE: a lower percentage (more zoomed out) maps to a LARGER orthographic size, " +
                 "and a higher percentage (more zoomed in) maps to a SMALLER orthographic size - handled by ApplyZoomPercentageLimits(), do " +
                 "not multiply orthographic size directly by a percentage anywhere else.")]
        [SerializeField] private float minZoomPercentage = 100f;
        [Tooltip("See minZoomPercentage above. Must be >= minZoomPercentage (auto-corrected otherwise).")]
        [SerializeField] private float maxZoomPercentage = 180f;

        [Header("Pan Settings")]
        [SerializeField] private bool enablePanLimits = true;
        [SerializeField] private Vector2 panLimitMin = new Vector2(-10f, -10f);
        [SerializeField] private Vector2 panLimitMax = new Vector2(10f, 10f);

        [Tooltip("OFF (default): pan is a plain fixed box - panLimitMin/panLimitMax above are used directly, giving real drag range in all " +
                 "four directions on every level, exactly as before the level-bounds-derived clamp existed. ON: pan limits are instead " +
                 "recomputed from the level's own bounds at the current zoom, which correctly reaches the far corners of large levels but " +
                 "collapses an axis to little/no range whenever that axis's full extent already fits on screen at the current zoom (common " +
                 "with this project's portrait aspect, where the formation intro's fit is almost always width-dominated).")]
        [SerializeField] private bool useLevelBoundsForPanLimits = false;

        [Tooltip("Only used when useLevelBoundsForPanLimits is ON. When the level's bounds at the current zoom would otherwise collapse the " +
                 "pan range on an axis to a single point, guarantee at least this much half-range of travel instead. World units, centred on " +
                 "the level's own centre for that axis.")]
        [Min(0f)][SerializeField] private float minPanRangeHalfExtent = 2f;

        [Header("Per-Side Drag Extra Range")]
        [Tooltip("Only used when useLevelBoundsForPanLimits is ON. World units ADDED to that side's auto zoom-scaled drag reach (the amount " +
                 "already needed for the level's edge to reach the opposite screen edge). 0 = current behavior. Positive lets that side drag " +
                 "further past the screen edge; negative pulls the limit in on that side. Recalculated every frame alongside the zoom-scaled " +
                 "term, so it stays correct at any zoom level.")]
        [SerializeField] private float extraDragTop = 0f;
        [SerializeField] private float extraDragBottom = 0f;
        [SerializeField] private float extraDragLeft = 0f;
        [SerializeField] private float extraDragRight = 0f;

        [Header("Level Formation Intro")]
        [Tooltip("Camera starts this fraction of the way toward its final fit-to-level size (lower = starts more zoomed in).")]
        [SerializeField, Range(0.3f, 0.95f)] private float introStartZoomFactor = 0.72f;

        [Header("Hint Zoom")]
        [Tooltip("Fixed relative zoom-in applied when a Hint highlights an arrow (see PlayHintZoom) - multiplies the camera's CURRENT " +
                 "orthographic size by this factor (smaller = more zoomed in, since orthographic size and visual zoom are inverse). " +
                 "Independent of minZoomPercentage/maxZoomPercentage's baseZoom-relative bounds; still clamped into [minZoom, maxZoom] so a " +
                 "hint can never push zoom past the level's normal limits.")]
        [SerializeField, Range(0.3f, 0.95f)] private float hintZoomInFactor = 0.75f;

        [Tooltip("How fast the camera pans/zooms toward the hinted arrow - higher is snappier. Matches the pace of the existing smooth-zoom lerp in ApplySmoothZoom.")]
        [SerializeField, Min(0.1f)] private float hintZoomLerpSpeed = 6f;

        private Camera cam;
        private float targetZoom;
        /// <summary>The current level's 100% reference orthographic size, set by SetZoom - see minZoomPercentage above.</summary>
        private float baseZoom;
        private Vector2 lastTouchScreenPosition;
        private bool isDragging = false;
        /// <summary>Set by PlayHintZoom, consumed/smoothed by ApplyHintPan - see both.</summary>
        private Vector3? hintPanTarget;
        private float initialOrthographicSize;
        private Vector3 initialBackgroundScale;
        private Vector3 initialPosition;

        /// <summary>True while the level-formation intro tween owns the camera; existing pinch/pan/scroll input is suspended so it doesn't fight the tween.</summary>
        private bool introPlaying = false;

        /// <summary>
        /// True once the player has actually panned or zoomed away from wherever PlayFormationIntro
        /// last left the camera. Reset to false at the start of every PlayFormationIntro call (level
        /// start or level-complete re-fit alike), set true the moment a real pinch/scroll/drag input
        /// is applied - lets callers (see LevelManager's completion flow) skip an unnecessary re-fit
        /// tween when the camera is already exactly where the fit would put it.
        /// </summary>
        public bool HasUserModifiedView { get; private set; }

        private Bounds _levelBounds;
        private bool _hasLevelBounds;

        void Awake()
        {
            cam = GetComponent<Camera>();
            if (!cam)
            {
                Debug.LogError("CameraController requires a Camera component!");
                enabled = false;
                return;
            }

            initialOrthographicSize = cam.orthographicSize;
            initialPosition = transform.position;

            // Store initial background scale if background is assigned
            if (background != null)
            {
                initialBackgroundScale = background.transform.localScale;
            }
        }

        // Editor-only, zero runtime cost: keeps the two percentage fields sane the moment they're
        // typed into the Inspector, without needing a per-frame validation check anywhere.
        void OnValidate()
        {
            if (minZoomPercentage <= 0f) minZoomPercentage = 1f;
            if (maxZoomPercentage < minZoomPercentage) maxZoomPercentage = minZoomPercentage;
        }

        void Update()
        {
            if (introPlaying) return;
            //if (LevelManager.Instance.currentLevelIndex < 4) return;
            if (LevelManager.Instance.levelState == LevelState.Playing)
            {
                HandlePinchZoom();
                HandleMouseScrollZoom();
                ApplySmoothZoom();
                ApplyHintPan();
            }
        }

        void HandlePinchZoom()
        {
            // Gated on the shared arbiter's classification (single source of truth for "is this
            // currently multi-touch") rather than independently re-reading Input.touchCount here -
            // still reads the raw per-touch data below for the actual zoom math, which the arbiter
            // has no need to track itself.
            var arbiter = ArrowInputManager.Instance;
            if (arbiter != null && arbiter.CurrentGestureState == ArrowInputManager.GestureState.MultiTouch && Input.touchCount >= 2)
            {
                isDragging = false; // Disable panning during pinch
                HasUserModifiedView = true;

                Touch touch0 = Input.GetTouch(0);
                Touch touch1 = Input.GetTouch(1);

                // Get previous touch positions
                Vector2 touch0PrevPos = touch0.position - touch0.deltaPosition;
                Vector2 touch1PrevPos = touch1.position - touch1.deltaPosition;

                // Calculate distances
                float prevTouchDeltaMag = (touch0PrevPos - touch1PrevPos).magnitude;
                float touchDeltaMag = (touch0.position - touch1.position).magnitude;

                // Calculate zoom delta
                float deltaMagnitudeDiff = prevTouchDeltaMag - touchDeltaMag;

                // Apply zoom
                targetZoom += deltaMagnitudeDiff * zoomSpeed * Time.deltaTime;
                targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);

                if (LevelManager.Instance.currentLevelIndex == LevelManager.Instance.tutorialZoomLevel)
                    LevelManager.Instance.HideTutorial();
            }
        }

        void HandleMouseScrollZoom()
        {
            // Mouse scroll wheel for desktop testing
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll != 0f)
            {
                HasUserModifiedView = true;
                targetZoom -= scroll * scrollWheelSensitivity;
                targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
                if (LevelManager.Instance.currentLevelIndex == LevelManager.Instance.tutorialZoomLevel)
                    LevelManager.Instance.HideTutorial();
            }
        }

        /// <summary>
        /// Pans off of ArrowInputManager's shared gesture classification instead of independently
        /// re-reading Input.touchCount/GetTouch/GetMouseButton* here. Previously this method decided
        /// "is this a drag" on its own (isDragging=true on any TouchPhase.Began, then a separate
        /// 10px-per-frame check to actually start moving), while ArrowInputManager decided the exact
        /// same thing for tap resolution using a different threshold (18px cumulative from the press
        /// position). The two could disagree - the camera could pan while a tap gesture was still
        /// being tracked, or vice versa. Now there is exactly one decision (ArrowInputManager's), and
        /// this method only reacts to it.
        ///
        /// Called directly by ArrowInputManager.Update() in the same call stack, right after it
        /// finishes classifying the gesture for this frame - not read independently from this
        /// class's own Update(). Two separate Update() methods polling shared state have no
        /// guaranteed relative execution order in Unity, which was producing a one-frame-stale
        /// read on some frames (visible as continuous jerking while dragging); calling this directly
        /// makes that ordering question moot instead of trying to win it.
        /// </summary>
        public void ProcessGesture(ArrowInputManager.GestureState state, Vector2 pointerScreenPosition)
        {
            if (introPlaying) return;
            if (LevelManager.Instance == null || LevelManager.Instance.levelState != LevelState.Playing) return;

            if (state != ArrowInputManager.GestureState.Panning)
            {
                isDragging = false;
                return;
            }

            if (!isDragging)
            {
                // First frame this gesture is classified as Panning (it may already have moved
                // touchDragThreshold pixels from the original press to get here). Snap the
                // reference point to right now instead of wherever the press started, so panning
                // begins smoothly from the current position rather than jumping by however far the
                // finger already travelled while this was still just a tap candidate.
                isDragging = true;
                lastTouchScreenPosition = pointerScreenPosition;
                return;
            }

            // Both points are converted through the camera's CURRENT transform, in this same call.
            // Deliberately not caching last frame's *world* point: ScreenToWorldPoint's result for a
            // given screen pixel depends on the camera's position, which this method itself just
            // changed. When the input source repeats the same screen coordinate across two frames
            // (routine with touch input - e.g. Unity Remote's touch stream updates slower than
            // Update() is called, so consecutive frames often see an unchanged touch.position). Re-
            // deriving "last frame's point" here, against today's camera position, means an unchanged
            // screen position always yields exactly zero delta - previously, caching the stale world
            // point caused every repeated-position frame to undo the prior frame's pan almost exactly
            // (since the camera had moved since that world point was computed), which is what made
            // dragging look jerky: it was ping-ponging by design, not merely a rendering artifact.
            Vector3 currentPosition = GetWorldPosition(pointerScreenPosition);
            Vector3 previousPosition = GetWorldPosition(lastTouchScreenPosition);
            Vector3 delta = previousPosition - currentPosition;

            HasUserModifiedView = true;
            transform.position = ClampToPanLimits(transform.position + delta);
            lastTouchScreenPosition = pointerScreenPosition;
        }

        void ApplySmoothZoom()
        {
            // Smoothly interpolate to target zoom
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetZoom, Time.deltaTime * 10f);

            // Scale background to maintain same visual size regardless of zoom
            if (background != null && initialOrthographicSize > 0)
            {
                float scaleFactor = cam.orthographicSize / initialOrthographicSize;
                background.transform.localScale = initialBackgroundScale * scaleFactor;
            }

            // Zoom changes the visible extent and therefore the valid pan range, so re-clamp here as
            // well as on pan - otherwise zooming out after panning to a corner leaves the camera
            // parked outside the board.
            transform.position = ClampToPanLimits(transform.position);
        }

        /// <summary>
        /// Smoothly lerps transform.position toward hintPanTarget (set by PlayHintZoom) at the same
        /// kind of pace ApplySmoothZoom already lerps orthographic size, clamped through the existing
        /// ClampToPanLimits so it can never leave the level's normal pan range. Cancelled the instant
        /// the player starts a real drag (isDragging) so a hint pan never fights manual panning -
        /// pinch-zoom and scroll-zoom are left free to keep adjusting targetZoom on top of this,
        /// exactly as they already do outside of a hint.
        /// </summary>
        void ApplyHintPan()
        {
            if (!hintPanTarget.HasValue) return;
            if (isDragging) { hintPanTarget = null; return; }

            Vector3 pos = Vector3.Lerp(transform.position, hintPanTarget.Value, Time.deltaTime * hintZoomLerpSpeed);
            transform.position = ClampToPanLimits(pos);

            if ((transform.position - hintPanTarget.Value).sqrMagnitude < 0.0001f)
                hintPanTarget = null;
        }

        /// <summary>
        /// Called by LevelManager.FindLineCanBeRemove() (the Hint entry point) right after it
        /// highlights an arrow, to smoothly pan+zoom the camera toward that arrow's on-board
        /// position. Deliberately NOT a bounds-fit like PlayFormationIntro - just nudges the existing
        /// pan/zoom smoothing (the same targetZoom Update() already lerps cam.orthographicSize
        /// toward, and the parallel position lerp in ApplyHintPan) toward the arrow by a fixed
        /// relative zoom-in amount, so normal pinch/pan/scroll input keeps working throughout exactly
        /// as it does the rest of the time - the player can freely interrupt or override it. Stays
        /// zoomed in afterward; there is no automatic zoom-back.
        /// </summary>
        public void PlayHintZoom(Vector3 worldPos)
        {
            if (!cam) return;

            targetZoom = Mathf.Clamp(cam.orthographicSize * hintZoomInFactor, minZoom, maxZoom);
            hintPanTarget = new Vector3(worldPos.x, worldPos.y, transform.position.z);
        }

        Vector3 GetWorldPosition(Vector3 screenPosition)
        {
            Vector3 worldPos = cam.ScreenToWorldPoint(screenPosition);
            worldPos.z = transform.position.z; // Keep the camera's Z position
            return worldPos;
        }

        [Header("UI framing")]
        [SerializeField] private RectTransform topUI;
        [SerializeField] private RectTransform bottomUI;

        /// <summary>
        /// Centres the board in the space between the lives bar and the booster bar. The zoom stays
        /// as set by the level, and only backs off when a tall board would not fit in that space.
        /// </summary>
        public void FrameBoard(Bounds board)
        {
            if (!cam || !topUI || !bottomUI) return;

            Canvas.ForceUpdateCanvases();
            float top = ScreenY(topUI, 0);     // bottom edge of the lives bar
            float bottom = ScreenY(bottomUI, 1); // top edge of the booster bar
            float free = Mathf.Max(1f, top - bottom);

            float needed = (board.size.y + 1f) * Screen.height / (2f * free);
            if (needed > targetZoom) targetZoom = maxZoom = needed;
            cam.orthographicSize = targetZoom;

            float offset = ((top + bottom) * 0.5f - Screen.height * 0.5f) * 2f * targetZoom / Screen.height;
            SetLevelBounds(board, 0f);
            hintPanTarget = null;
            transform.position = ClampToPanLimits(new Vector3(board.center.x, board.center.y - offset, transform.position.z));
        }

        private static float ScreenY(RectTransform rect, int corner)
        {
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners); // 0 = bottom left, 1 = top left
            var canvas = rect.GetComponentInParent<Canvas>().rootCanvas;
            var uiCam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            return RectTransformUtility.WorldToScreenPoint(uiCam, corners[corner]).y;
        }

        public void SetForNewLevel(float zoom)
        {
            transform.position = initialPosition;
            SetZoom(zoom);
        }

        // Public methods to adjust zoom programmatically
        /// <summary>
        /// Sets the camera's resting/base zoom (100%, see minZoomPercentage) and re-derives minZoom/
        /// maxZoom from it via ApplyZoomPercentageLimits(), then clamps the resting zoom into that
        /// range - so an out-of-[min%,max%] base (e.g. minZoomPercentage authored above 100) starts
        /// at whichever percentage bound is nearest instead of exactly at 100%, while the ordinary
        /// case (100% within [min%,max%], true for any sane config) starts at exactly the fit, same
        /// as before this became percentage-based.
        ///
        /// This used to special-case Medium/Hard/VeryHard with `maxZoom = zoom - 10`, which then fed
        /// `Mathf.Clamp(zoom, minZoom, maxZoom)` and came back out as `zoom - 10`. Since
        /// PlayFormationIntro calls this with the size it just computed to FIT the level, the effect
        /// was that the moment the intro finished, ApplySmoothZoom lerped the camera 10 units further
        /// in than the fit and clipped the edges of the board off-screen - on 45 of the 102 levels.
        /// Players then tapped where they believed an arrow was, which is a large part of why taps
        /// appeared to hit the wrong arrow. The fitted size is authoritative now; if a level should
        /// start closer in, author that through its LevelAsset camSize.
        /// </summary>
        public void SetZoom(float zoom)
        {
            zoom = Mathf.Max(0.01f, zoom);
            baseZoom = zoom;
            ApplyZoomPercentageLimits();
            targetZoom = Mathf.Clamp(zoom, minZoom, maxZoom);
        }

        /// <summary>
        /// Re-derives minZoom/maxZoom (the orthographic-size bounds pinch/scroll/lerp already clamp
        /// against, unchanged) from the current level's baseZoom (100%) and the two inspector
        /// percentages. Orthographic size and visual zoom are inversely related - a SMALLER
        /// orthographic size is a MORE zoomed-in view - so the lowest allowed percentage
        /// (furthest zoomed out) maps to the LARGEST orthographic size (maxZoom), and the highest
        /// allowed percentage (furthest zoomed in) maps to the SMALLEST orthographic size (minZoom).
        /// Deliberately dividing by the percentage, not multiplying, for exactly that reason.
        /// </summary>
        private void ApplyZoomPercentageLimits()
        {
            float minPct = minZoomPercentage;
            float maxPct = maxZoomPercentage;

            if (minPct <= 0f)
            {
                Debug.LogWarning($"[CameraController] minZoomPercentage ({minPct}) <= 0 - using 1 instead.");
                minPct = 1f;
            }
            if (maxPct < minPct)
            {
                Debug.LogWarning($"[CameraController] maxZoomPercentage ({maxPct}) < minZoomPercentage ({minPct}) - clamping to match.");
                maxPct = minPct;
            }

            maxZoom = baseZoom / (minPct / 100f); // furthest zoom-OUT allowed (lowest %) -> largest orthographic size
            minZoom = baseZoom / (maxPct / 100f); // furthest zoom-IN allowed (highest %) -> smallest orthographic size
        }

        /// <summary>
        /// Records the level's world bounds so pan limits can be derived from the board itself rather
        /// than the hardcoded (+/-10) / (25,30) values that used to be used - the latter were only
        /// ever assigned on Medium+ levels and were never reset, so they leaked into every subsequent
        /// Easy level for the rest of the session.
        /// </summary>
        public void SetLevelBounds(Bounds worldBounds, float padding)
        {
            worldBounds.Expand(padding * 2f);
            _levelBounds = worldBounds;
            _hasLevelBounds = true;
        }

        /// <summary>
        /// Keeps the camera over the board. Recomputed per call rather than cached because pinch-zoom
        /// changes the visible extent continuously: at the fitted zoom the whole level is on screen and
        /// there is nothing to pan to (both bounds collapse to the level centre), but as the player
        /// zooms in, panning progressively opens up - and can never park the camera off the board.
        ///
        /// Only reached when useLevelBoundsForPanLimits is ON; otherwise this whole method just clamps
        /// to the fixed panLimitMin/panLimitMax box below, unconditionally, on every axis - the exact
        /// "before the level-bounds-derived system existed" behaviour.
        /// </summary>
        private Vector3 ClampToPanLimits(Vector3 pos)
        {
            if (!enablePanLimits) return pos;

            Vector2 min = panLimitMin;
            Vector2 max = panLimitMax;

            // The scene toggle OR the platform profile's UI Layout > Aspect Aware Pan Limits (off by default on both).
            if (useLevelBoundsForPanLimits && _hasLevelBounds && cam)
            {
                float halfH = cam.orthographicSize;
                float halfW = halfH * Mathf.Max(0.01f, cam.aspect);

                // Extends outward from the level's own edges by one half-viewport (instead of inward),
                // so the camera can travel until the level's FAR edge reaches the OPPOSITE screen edge
                // (e.g. drag until the level's top edge lines up with the screen's bottom edge), rather
                // than only ever keeping the level fully covering the screen. Since halfW/halfH are
                // re-derived from the camera's current orthographicSize/aspect on every call, this stays
                // correct at any zoom level without caching stale bounds. The extraDrag* fields add a
                // per-side, author-tunable amount on top of that (0 = exactly the behavior above).
                min.x = _levelBounds.min.x - halfW - extraDragLeft;
                max.x = _levelBounds.max.x + halfW + extraDragRight;
                // A small epsilon, not an exact >= : a level whose width/height happens to land
                // almost exactly at the viewport's extent produces a min/max that are not bit-exactly
                // equal (float error from the halfW/halfH subtraction), so an exact equality check
                // still missed this case in practice and left a sub-0.01-unit "range" that's really a
                // collapse. Anything narrower than this is just as much a zero-range collapse as
                // min > max and needs the same minimum-range guarantee. Also the fallback for a large
                // negative extraDragLeft/Right pulling the limits past each other.
                if (max.x - min.x < 0.01f)
                {
                    float cx = _levelBounds.center.x;
                    min.x = cx - minPanRangeHalfExtent;
                    max.x = cx + minPanRangeHalfExtent;
                }

                min.y = _levelBounds.min.y - halfH - extraDragBottom;
                max.y = _levelBounds.max.y + halfH + extraDragTop;
                if (max.y - min.y < 0.01f)
                {
                    float cy = _levelBounds.center.y;
                    min.y = cy - minPanRangeHalfExtent;
                    max.y = cy + minPanRangeHalfExtent;
                }
            }

            pos.x = Mathf.Clamp(pos.x, min.x, max.x);
            pos.y = Mathf.Clamp(pos.y, min.y, max.y);
            return pos;
        }

        /// <summary>
        /// Purely presentational: smoothly pans+zooms the camera from wherever it currently is to
        /// a position/size that fits `worldBounds` on screen with `padding` world units of margin
        /// on every side, for `duration` seconds with an ease-out curve. Doesn't touch gameplay,
        /// GridManager, or ArrowLine - only this camera's own transform/orthographicSize. Calls the
        /// existing SetZoom() at the end so pinch/scroll zoom picks up correctly from the new
        /// baseline once the intro finishes.
        /// </summary>
        public void PlayFormationIntro(Bounds worldBounds, float padding, float duration, System.Action onComplete)
        {
            if (!cam) { onComplete?.Invoke(); return; }

            // Pan limits come from the level itself, at whatever zoom the player is currently at.
            SetLevelBounds(worldBounds, padding);

            float aspect = cam.aspect;
            float halfHeightNeeded = worldBounds.extents.y + padding;
            float halfWidthNeeded = worldBounds.extents.x + padding;
            float finalSize = Mathf.Max(halfHeightNeeded, halfWidthNeeded / Mathf.Max(0.01f, aspect));
            finalSize = Mathf.Max(finalSize, 0.01f);

            Vector3 finalPos = new Vector3(worldBounds.center.x, worldBounds.center.y, transform.position.z);
            Vector3 startPos = transform.position;
            float startSize = Mathf.Max(0.01f, finalSize * introStartZoomFactor);

            introPlaying = true;
            HasUserModifiedView = false;
            cam.orthographicSize = startSize;
            transform.position = startPos;

            void Finish()
            {
                cam.orthographicSize = finalSize;
                transform.position = finalPos;
                introPlaying = false;
                SetZoom(finalSize); // keeps existing pinch/scroll zoom baseline consistent afterward
                onComplete?.Invoke();
            }

#if MT_DOTWEEN
            transform.DOMove(finalPos, duration).SetEase(Ease.OutCubic);
            DOTween.To(() => cam.orthographicSize, v => cam.orthographicSize = v, finalSize, duration)
                .SetEase(Ease.OutCubic)
                .OnComplete(Finish);
#else
            StartCoroutine(FormationIntroFallback(startPos, finalPos, startSize, finalSize, duration, Finish));
#endif
        }

#if !MT_DOTWEEN
        private System.Collections.IEnumerator FormationIntroFallback(Vector3 startPos, Vector3 finalPos, float startSize, float finalSize, float duration, System.Action onDone)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float p = Mathf.Clamp01(elapsed / Mathf.Max(0.0001f, duration));
                float eased = 1f - Mathf.Pow(1f - p, 3f); // ease-out cubic, matches Ease.OutCubic above
                transform.position = Vector3.LerpUnclamped(startPos, finalPos, eased);
                cam.orthographicSize = Mathf.LerpUnclamped(startSize, finalSize, eased);
                yield return null;
            }
            onDone?.Invoke();
        }
#endif
    }
}
