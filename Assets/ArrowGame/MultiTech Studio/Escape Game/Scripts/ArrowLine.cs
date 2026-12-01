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
    /// </summary>
    [RequireComponent(typeof(LineRenderer), typeof(EdgeCollider2D))]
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

        [Header("Rules")]
        public bool occupyAllNodes = true;   // keep true to forbid overlap with other arrows
        public float zOffset = -1f;          // render at z = -1

        private LineRenderer lr;
        private EdgeCollider2D edge;
#if MT_DOTWEEN
        private Tween moving;
#endif
        private int startIndex = 0; // head index in nodes

        [Header("Head Visual (optional)")]
        public Transform headVisual;          // assign the child "Head"
        public SpriteRenderer headRenderer;
        public float headZ = -1f;
        [Header("Input (fallback)")]
        public bool manualClick = true;
        public Camera gameCamera; // assign if Camera.main is null

        [Header("Touch Gesture Settings")]
        [Tooltip("Distance in screen pixels beyond which a single touch becomes a drag.")]
        public float touchDragThreshold = 18f;

        [Tooltip("Optional camera controller for pinch zoom and pan. If empty, existing CameraController on the camera will be used.")]
        public CameraController cameraController;

        Color baseColor;
        private bool gestureValidTap;
        private bool gestureIsDragging;
        private bool gestureTouchingArrow;
        private bool gestureInPinch;
        private int gestureFingerId = -1;
        private Vector2 gestureStartPosition;

        public bool debugLogs = true;

        private bool isMoving;
        private bool isReturningToOriginal = false;
        private int queuedSteps = 0;
        public bool autoRunToEnd = true;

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
            lr = GetComponent<LineRenderer>();
            edge = GetComponent<EdgeCollider2D>();
        }

        void Start()
        {
            if (nodes == null || nodes.Count == 0) return;

            OriginalNodes = new List<Dot>(nodes);

            baseColor = lr.material.HasProperty("_Color") ? lr.material.color : Color.white;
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

        void Update()
        {
            if (!manualClick) return;
            if (GameMode.I != null && !GameMode.IsPlay) return;
            var levelManager = LevelManager.Instance;
            if (levelManager != null && levelManager.levelState != LevelState.Playing) return;

            var camUse = gameCamera != null ? gameCamera : Camera.main;
            if (!camUse) { if (debugLogs) Debug.LogWarning("[ArrowLine] No camera"); return; }

            // Ensure we can route pinch/drag state to any optional CameraController.
            if (cameraController == null)
                cameraController = camUse.GetComponent<CameraController>();

            HandleInputGestures(camUse);
        }

        void HandleInputGestures(Camera cam)
        {
            if (Input.touchCount == 2)
            {
                // Two-finger input disables arrow taps and enables pinch/zoom in the camera controller.
                gestureInPinch = true;
                gestureValidTap = false;
                gestureIsDragging = false;
                gestureTouchingArrow = false;
                gestureFingerId = -1;
                return;
            }

            if (Input.touchCount == 1)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Began)
                {
                    gestureInPinch = false;
                    gestureValidTap = true;
                    gestureIsDragging = false;
                    gestureFingerId = touch.fingerId;
                    gestureStartPosition = touch.position;
                    gestureTouchingArrow = IsTouchOnArrow(cam, touch.position);
                }
                else if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
                {
                    if (gestureValidTap && gestureFingerId == touch.fingerId && Vector2.Distance(touch.position, gestureStartPosition) > touchDragThreshold)
                    {
                        gestureValidTap = false;
                        gestureIsDragging = true;
                    }
                }
                else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    if (gestureValidTap && !gestureIsDragging && !gestureInPinch && gestureTouchingArrow && gestureFingerId == touch.fingerId)
                        ExecuteArrowTap();

                    ResetGestureState();
                }
                return;
            }

            // Mouse fallback keeps desktop click behavior but still respects drag threshold.
            if (Input.GetMouseButtonDown(0))
            {
                Debug.Log("Clicked");
                gestureInPinch = false;
                gestureValidTap = true;
                gestureIsDragging = false;
                gestureFingerId = -1;
                gestureStartPosition = Input.mousePosition;
                gestureTouchingArrow = IsTouchOnArrow(cam, Input.mousePosition);
            }
            else if (Input.GetMouseButton(0) && gestureValidTap)
            {
                if (Vector2.Distance((Vector2)Input.mousePosition, gestureStartPosition) > touchDragThreshold)
                {
                    gestureValidTap = false;
                    gestureIsDragging = true;
                }
            }
            else if (Input.GetMouseButtonUp(0))
            {
                if (gestureValidTap && !gestureIsDragging && !gestureInPinch && gestureTouchingArrow)
                    ExecuteArrowTap();

                ResetGestureState();
            }
        }

        bool IsTouchOnArrow(Camera cam, Vector2 screenPosition)
        {
            Vector3 worldPoint = cam.ScreenToWorldPoint(screenPosition);
            Vector2 p2 = new Vector2(worldPoint.x, worldPoint.y);

            float r = 0.5f;
            if (lr) r = Mathf.Max(lr.startWidth, lr.endWidth) * 0.6f;

            var hits = Physics2D.OverlapCircleAll(p2, r);
            if (debugLogs)
            {
                if (hits.Length == 0) Debug.Log($"[ArrowLine] OverlapCircle({p2}, r={r:F2}) — no hit");
                else foreach (var h in hits)
                        Debug.Log($"[ArrowLine] OverlapCircle hit {h.transform.name} (layer={LayerMask.LayerToName(h.gameObject.layer)})");
            }

            foreach (var h in hits)
            {
                if (h.transform == transform)
                    return true;
            }
            return false;
        }

        void ExecuteArrowTap()
        {
            if (AdsAdapter._self.enableLogs)
                Debug.Log("[ArrowLine] Valid tap detected → TryAdvance()");
            SoundManager.Instance?.PlaySound("arrow");
            if (LevelManager.Instance.eraserActive)       // Erase Arrow if seleted Eraser
            {
                LevelManager.Instance.eraserActive = false;
                LevelManager.Instance.featureManager.destroyerCount--;
                PlayerPrefs.SetInt(FeatureManager.DestroyerCountKey, LevelManager.Instance.featureManager.destroyerCount);
                PlayerPrefs.Save();
                LevelManager.Instance.featureManager.UpdateDestroyerCountText();
                LevelManager.Instance.featureManager.destroyerMessage.SetActive(false);
                // Release all claimed dots BEFORE destroying so other arrows aren't blocked
                ReleaseAllNodes(false);
                LevelManager.Instance.OnLineExited(this);   // handles remove + win check
                //LevelManager.Instance._spawnedLines.Remove(this);
                Destroy(gameObject);

                return;
            }
            TryAdvance();
        }

        void ResetGestureState()
        {
            gestureValidTap = false;
            gestureIsDragging = false;
            gestureTouchingArrow = false;
            gestureInPinch = false;
            gestureFingerId = -1;
            gestureStartPosition = Vector2.zero;
        }



        void OnDestroy()
        {
#if MT_DOTWEEN
            transform.DOKill();
#endif
            RestoreAllReleasedNodeMaterials();

            // release any nodes we held (important if object is destroyed mid-play)
            ReleaseAllNodes(false);
        }

        void UpdateHeadAtPathEnd()
        {
            if (!headVisual || nodes == null || nodes.Count < 2) return;

            // use grid coords for a clean cardinal direction
            var aG = nodes[^2].G;
            var bG = nodes[^1].G;
            var dir = DeltaToDir(bG - aG);
            float zRot = DirToZ(dir);

            // place & orient
            var p = nodes[^1].transform.position;
            p.z = headZ;
            headVisual.position = p;
            headVisual.rotation = Quaternion.Euler(0f, 0f, zRot);
            Vector3 _rot = headVisual.rotation.eulerAngles;
            _rot.z += 90f;
            headVisual.rotation = Quaternion.Euler(_rot);
        }

        /// <summary>
        /// Attempts to move the arrow forward, queueing additional steps if already tweening.
        /// </summary>
        public void TryAdvance()
        {
            if (isExiting || isReturningToOriginal) return; // ignore input while exiting/returning
            if (isMoving) { queuedSteps = Mathf.Min(queuedSteps + 1, 3); return; }
            StepOnce();
        }
        /// <summary>
        /// Begins the exit animation once the arrow reaches the end of the playable grid.
        /// </summary>
        void StartExit(Vector3 stepWorld)
        {
            if (isExiting) return;

            if (debugLogs) Debug.Log("[ArrowLine] Edge reached → exiting forward.");
            isExiting = true;
            ReleaseAllNodes(true, true);  // free claimed nodes and flash their material one by one
            exitStep = stepWorld;   // keep moving by this world delta
            ExitStepOnce();
        }


        void ReturnToOriginalNodes()
        {
            if (OriginalNodes == null || OriginalNodes.Count == 0)
            {
                isMoving = false;
                isReturningToOriginal = false;
                return;
            }

#if MT_DOTWEEN
            moving?.Kill();
#endif

            int count = OriginalNodes.Count;
            Vector3[] from = new Vector3[count];

            if (lr.positionCount > 0)
            {
                Vector3[] currentPositions = new Vector3[lr.positionCount];
                lr.GetPositions(currentPositions);

                for (int i = 0; i < count; i++)
                {
                    from[i] = i < currentPositions.Length
                        ? currentPositions[i]
                        : currentPositions[currentPositions.Length - 1];
                }
            }
            else
            {
                for (int i = 0; i < count; i++)
                {
                    Vector3 p = OriginalNodes[i].transform.position;
                    p.z = zOffset;
                    from[i] = p;
                }
            }

            Vector3[] to = new Vector3[count];
            for (int i = 0; i < count; i++)
            {
                Vector3 p = OriginalNodes[i].transform.position;
                p.z = zOffset;
                to[i] = p;
            }

            ReleaseAllNodes();
            nodes = new List<Dot>(OriginalNodes);
            startIndex = 0;

            if (occupyAllNodes) ClaimAllNodes();
            else if (nodes.Count > 0) SafeClaim(nodes[startIndex]);

            lr.positionCount = count;
            isMoving = true;
            isReturningToOriginal = true;

#if MT_DOTWEEN
            float t = 0f;
            moving = DOTween.To(() => t, v =>
            {
                t = v;
                for (int i = 0; i < count; i++)
                {
                    lr.SetPosition(i, Vector3.Lerp(from[i], to[i], t));
                }

                SyncEdgeFromLR();
                UpdateHeadFromLR();
            }, 1f, stepTime).SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                for (int i = 0; i < count; i++) lr.SetPosition(i, to[i]);
                SyncEdgeFromLR();
                UpdateHeadAtPathEnd();

                isMoving = false;
                isReturningToOriginal = false;
            });
#else
            for (int i = 0; i < count; i++) lr.SetPosition(i, to[i]);
            SyncEdgeFromLR();
            UpdateHeadAtPathEnd();

            isMoving = false;
            isReturningToOriginal = false;
#endif
        }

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
                SyncEdgeFromLR();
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


        private void StepOnce()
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
                Vector3 stepWorld = nodes[n - 1].transform.position - nodes[n - 2].transform.position;
                onLineExitedAction?.Invoke();
                StartExit(stepWorld);
                return;
            }


            // occupancy check (ignore self)
            if (nextDot.occupant != null && nextDot.occupant != this)
            {
                if (debugLogs) Debug.Log($"[ArrowLine] Blocked by {nextDot.occupant.name} at {nextG}");

                queuedSteps = 0;
                isMoving = true;
                isReturningToOriginal = true;

                // small flash, then return to original nodes after 0.1 seconds
                onLineHitAction?.Invoke();
#if MT_DOTWEEN
                DOTween.Sequence()
                    .AppendCallback(() => SetLineColor(hitColor))
                    .AppendInterval(0.08f)
                    .AppendCallback(() => SetLineColor(baseColor))
                    .AppendInterval(0.02f)
                    .AppendCallback(ReturnToOriginalNodes);
#else
                // Fallback: simple flash without tween
                SetLineColor(hitColor);
                Invoke(nameof(ResetLineColor), 0.08f);
                Invoke(nameof(ReturnToOriginalNodes), 0.1f);
#endif
                return;
            }

            // Build tween arrays from current world points
            Vector3[] from = new Vector3[n];
            lr.GetPositions(from);

            // Update body list: drop tail, append new head
            Dot tail = nodes[0];
            if (occupyAllNodes) ReleaseNode(tail, true);

            for (int i = 0; i < n - 1; i++) nodes[i] = nodes[i + 1];
            nodes[n - 1] = nextDot;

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
                SyncEdgeFromLR();
                UpdateHeadFromLR();
            }, 1f, stepTime).SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                for (int i = 0; i < n; i++) lr.SetPosition(i, to[i]);
                SyncEdgeFromLR();
                UpdateHeadAtPathEnd();
                isMoving = false;

                // process queued taps
                if (queuedSteps > 0 || autoRunToEnd)
                {
                    queuedSteps--;
                    StepOnce();
                }
            });
#else
            // Fallback: instant update without tween
            for (int i = 0; i < n; i++) lr.SetPosition(i, to[i]);
            SyncEdgeFromLR();
            UpdateHeadAtPathEnd();
            isMoving = false;

            // process queued taps
            if (queuedSteps > 0 || autoRunToEnd)
            {
                queuedSteps--;
                Invoke(nameof(StepOnce), 0.01f);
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
            if (nodes == null || nodes.Count == 0) { if (debugLogs) Debug.LogWarning("[ArrowLine] SyncVisualImmediate: no nodes"); return; }
            var pts = GetSegmentWorlds(startIndex);
            lr.positionCount = pts.Length;
            lr.SetPositions(pts);
            SyncEdgeFromLR();
            UpdateHeadFromLR();
            if (debugLogs) Debug.Log($"[ArrowLine] SyncVisualImmediate set {pts.Length} positions");
        }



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
            edge.points = pts2D;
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

        void SetLineColor(Color c)
        {
            if (lr.material.HasProperty("_Color")) lr.material.color = c;
            else lr.startColor = lr.endColor = c;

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

        static float DirToZ(Dir d) => d switch
        {
            Dir.Up => 0f,
            Dir.Right => -90f,
            Dir.Down => 180f,
            Dir.Left => 90f,
            _ => 0f
        };

        static Dir DeltaToDir(Vector2Int d)
        {
            if (Mathf.Abs(d.x) > Mathf.Abs(d.y))
                return d.x > 0 ? Dir.Right : Dir.Left;
            else
                return d.y > 0 ? Dir.Up : Dir.Down;
        }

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

            // Probe forward from head: head.G + dir * step (step = 1..maxSteps)
            int maxSteps = Mathf.Max(n, 8); // check at least 'n' steps, or a small safety cap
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
            DOTween.Sequence()
                .AppendCallback(() => SetLineColor(hintColor))
                .AppendInterval(0.5f)
                .AppendCallback(() => SetLineColor(Color.black)).SetLoops(-1, LoopType.Yoyo);
#else
            //SetLineColor(Color.white);
            SetLineColor(hintColor);
#endif
        }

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
    }
}
