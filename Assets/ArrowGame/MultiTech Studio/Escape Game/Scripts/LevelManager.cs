using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
#if MT_DOTWEEN
using DG.Tweening;
#endif


namespace MultiTechStudio.EscapeGame
{
    public enum LevelState
    {
        NotStarted,
        Playing,
        Completed,
        Failed,
        Paused
    }
    /// <summary>
    /// Coordinates level loading, progression, and arrow line lifecycle management.
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        public UiManager uiManager;
        [SerializeField] private CameraController cameraController;
        [SerializeField] private TutorialManager tutorialManager;
        public FeatureManager featureManager;
        public ThemeShopManager themeShopManager;

        [Header("Scene Refs")]
        public Transform arrowsParent;                // where new arrows are parented
        public Transform dotsParent;                  // optional: where Dot components live (else whole scene)
        public ArrowLine arrowLinePrefab;

        [Header("Theme (Optional)")]
        [Tooltip("If assigned, will use arrow prefab from CurrentTheme at runtime. Leave empty to use arrowLinePrefab directly.")]
        [SerializeField] private CurrentTheme currentThemeAsset;

        [Header("Level Formation Intro")]
        [SerializeField] private float formationPadding = 10f;
        [SerializeField] private float formationDuration = 1f;
#if MT_DOTWEEN
        [SerializeField] private Ease formationEase = Ease.OutQuad;
#endif
        [Tooltip("Delay added between each successive arrow's formation start, for a cascading effect.")]
        [SerializeField] private float arrowFormationStagger = 0.007f;
        private Bounds _cachedLevelBounds;
        private bool _hasCachedLevelBounds;

        [Header("Level Assets")]
        public List<LevelAsset> levels = new List<LevelAsset>();
        public bool autoLoadOnPlay = true;
        public bool autoRunToEnd = true;

        [Header("Events")]
        public UnityEvent onLevelWin;

        public int currentLevelIndex
        {
            get => PlayerPrefs.GetInt("LevelIndex", 0);
            private set => PlayerPrefs.SetInt("LevelIndex", value);
        }
        public int winCoinAmount = 10;
        public int coinsRequiredToRetry = 50;
        public int startLives = 3;
        [SerializeField] private float moveSpeedForStep = 0.1f;
        public int tutorialZoomLevel = 5;
        public LevelState levelState = LevelState.NotStarted;

        // fast lookup: grid G -> Dot
        private Dictionary<Vector2Int, Dot> _dotIndex;

        // at the top of LevelManager, near your other fields
        public /*readonly*/ List<ArrowLine> _spawnedLines = new();  // track spawned lines so ClearAllArrows() can clean them

        public bool eraserActive = false;

        void Awake()
        {
            Instance = this;
            if (!arrowsParent)
            {
                var t = transform.Find("_Arrows");
                arrowsParent = t ? t : new GameObject("_Arrows").transform;
                arrowsParent.SetParent(transform, false);
            }
        }

        void Start()
        {
            if (GameMode.I && GameMode.IsPlay)
                levelState = LevelState.Playing;

            // Apply theme arrow prefab if CurrentTheme is assigned
            ApplyThemeArrowPrefab();

            if (autoLoadOnPlay && levels != null && levels.Count > 0)
            {
                LoadLevel(currentLevelIndex);
            }
            if (uiManager != null)
                onLevelWin.AddListener(uiManager.LevelComplete);
        }

        /// <summary>
        /// Applies the arrow prefab from CurrentTheme if assigned. This allows runtime theme switching.
        /// </summary>
        private void ApplyThemeArrowPrefab()
        {
            if (currentThemeAsset != null && currentThemeAsset.ActiveTheme != null)
            {
                if (currentThemeAsset.ActiveTheme.arrowPrefab != null)
                {
                    ArrowLine themeArrowLine = currentThemeAsset.ActiveTheme.arrowPrefab.GetComponent<ArrowLine>();
                    if (themeArrowLine != null)
                    {
                        arrowLinePrefab = themeArrowLine;
                    }
                }
            }
        }

        public void LoadLevel(int index)
        {
            ClearAllArrows();
            if (levels == null || levels.Count == 0)
            {
                Debug.LogWarning("[LevelManager] No LevelAsset assigned.");
                return;
            }
            // The level number keeps rising past the last board; a saved random board is shown for it
            index = Mathf.Max(index, 0);
            currentLevelIndex = index;
            var level = levels[ResolveAssetIndex(index)];
            if (!level) { Debug.Log("[LevelManager] LevelAsset is null."); return; }

            if (!GridManager.I)
            {
                Debug.Log("[LevelManager] GridManager.I is null — place a GridManager in the scene.");
                return;
            }
            GridManager.I.ApplyFromAsset(level);
            if (cameraController != null)
                cameraController.SetForNewLevel(level.camSize);
            BuildDotIndex();

            // Unlock boosters for this level before its tutorial is chosen
            FTUEManager.Instance?.CheckLevelUnlocks(currentLevelIndex);
            featureManager?.RefreshLockUI();
            if (featureManager != null) featureManager.GetComponent<MagicWandBooster>()?.RefreshLockUI();

            if (tutorialManager != null)
                tutorialManager.ShowTutorial(currentLevelIndex);

            if (level.arrows != null)
                foreach (var def in level.arrows) TrySpawnLineFromDef(def);
            winCoinAmount = level.coinsEarned;
            Invoke(nameof(ClearGrid), 0.5f);
        }

        private int ResolveAssetIndex(int levelIndex)
        {
            if (levelIndex < levels.Count) return levelIndex;

            if (PlayerPrefs.GetInt("RandomLevelFor", -1) == levelIndex)
            {
                int saved = PlayerPrefs.GetInt("RandomLevelAsset", -1);
                if (saved >= 0 && saved < levels.Count) return saved;
            }

            int picked = Random.Range(levels.Count > 15 ? 15 : 0, levels.Count);
            PlayerPrefs.SetInt("RandomLevelFor", levelIndex);
            PlayerPrefs.SetInt("RandomLevelAsset", picked);
            return picked;
        }

        private void ClearGrid()
        {
            GridManager.I.DeleteNotUsedDots();
        }
        /// <summary>
        /// Purely presentational polish, run once after the level above has already been generated
        /// exactly as before: computes the spawned arrows' bounding box, animates the camera to
        /// fit+center on it, and materializes each already-spawned ArrowLine into place. Nothing is
        /// respawned or rebuilt - this only reads the existing _spawnedLines/ArrowLine.nodes data
        /// and animates color/head-scale, never the ArrowLine's own transform (see
        /// AnimateArrowFormation for why). Input is suspended for the duration via
        /// ArrowInputManager's existing authoritative gate, so ArrowLine's tap/movement code needs
        /// no changes at all.
        /// </summary>
        public void PlayLevelFormationIntro()
        {
            if (_spawnedLines.Count == 0) return;

            Vector3? firstPoint = null;
            foreach (var line in _spawnedLines)
            {
                if (!line || line.nodes == null) continue;
                foreach (var dot in line.nodes)
                {
                    if (!dot) continue;
                    firstPoint = dot.transform.position;
                    break;
                }
                if (firstPoint != null) break;
            }
            if (firstPoint == null) return; // nothing with valid nodes to fit/animate

            var levelBounds = new Bounds(firstPoint.Value, Vector3.zero);
            foreach (var line in _spawnedLines)
            {
                if (!line || line.nodes == null) continue;
                foreach (var dot in line.nodes)
                    if (dot) levelBounds.Encapsulate(dot.transform.position);
            }

            _cachedLevelBounds = levelBounds;
            _hasCachedLevelBounds = true;

            if (ArrowInputManager.Instance != null)
                ArrowInputManager.Instance.InputSuspended = true;

            int piecesRemaining = _spawnedLines.Count + 1; // +1 for the camera tween itself
            void OnPieceComplete()
            {
                piecesRemaining--;
                if (piecesRemaining <= 0 && ArrowInputManager.Instance != null)
                    ArrowInputManager.Instance.InputSuspended = false;
            }

            if (cameraController != null)
                cameraController.PlayFormationIntro(levelBounds, formationPadding, formationDuration, OnPieceComplete);
            else
                OnPieceComplete();

            float delay = 0f;
            foreach (var line in _spawnedLines)
            {
                if (!line) { OnPieceComplete(); continue; }
                AnimateArrowFormation(line, delay, OnPieceComplete);
                delay += arrowFormationStagger;
            }
        }

        /// <summary>
        /// Draws an already-spawned ArrowLine's path progressively from tail (nodes[0]) to head
        /// (nodes[^1]) - the exact same ordering/positions StepOnce and SyncVisualImmediate already
        /// use, read directly off line.nodes rather than any newly-computed path. Reuses the same
        /// dynamic-vertex-insertion technique proven for the wrong-move return retrace (see
        /// ArrowLine.BuildRetracePoints): the LineRenderer's positionCount grows every frame to
        /// include every real corner the reveal has passed, so the line can never cut across a turn
        /// or skip a cell - it only ever gets a straight segment longer, one grid hop at a time.
        ///
        /// Deliberately does NOT touch the ArrowLine's own transform (position/scale) - see
        /// SnapHeadToPathEnd's doc comment on ArrowLine for why. The head visual stays hidden for the
        /// whole reveal and is placed via ArrowLine's own existing head-orientation logic
        /// (SnapHeadToPathEnd) only once the path has fully formed, so it can never end up
        /// mismatched/rotated wrong relative to the line's actual final segment.
        /// </summary>
        private void AnimateArrowFormation(ArrowLine line, float delay, System.Action onComplete)
        {
            var lr = line.RenderedLine;
            var path = line.nodes;
            if (lr == null || path == null || path.Count == 0) { onComplete?.Invoke(); return; }

            int n = path.Count;
            lr.positionCount = 1;
            Vector3 tailPos = path[0].transform.position; tailPos.z = line.zOffset;
            lr.SetPosition(0, tailPos);
            if (line.headVisual != null) line.headVisual.gameObject.SetActive(false);

            void Reveal(float t)
            {
                if (!lr) return; // line was destroyed mid-animation (e.g. level reloaded early) - nothing to draw into
                float lenS = Mathf.Lerp(0f, n - 1, Mathf.Clamp01(t));
                var points = BuildFormationRevealPoints(path, lenS, line.zOffset);
                lr.positionCount = points.Count;
                lr.SetPositions(points.ToArray());
            }

            void Finish()
            {
                if (!lr) { onComplete?.Invoke(); return; } // same as above - still resolve the piece so the intro doesn't hang waiting on it
                lr.positionCount = n;
                for (int i = 0; i < n; i++)
                {
                    Vector3 p = path[i].transform.position; p.z = line.zOffset;
                    lr.SetPosition(i, p);
                }
                if (line.headVisual != null)
                {
                    line.headVisual.gameObject.SetActive(true);
                    line.SnapHeadToPathEnd();
                }
                onComplete?.Invoke();
            }

#if MT_DOTWEEN
            float t = 0f;
            DOTween.To(() => t, v => { t = v; Reveal(t); }, 1f, formationDuration)
                .SetDelay(delay)
                .SetEase(formationEase)
                .OnComplete(Finish);
#else
            StartCoroutine(ArrowFormationFallback(delay, Reveal, Finish));
#endif
        }

        /// <summary>
        /// Tail-to-head reveal points for a formation-in-progress line: every real path node from
        /// the tail up through however far the reveal has reached (guaranteeing every corner passed
        /// is an actual vertex, never cut across - the same principle BuildRetracePoints on ArrowLine
        /// uses for the wrong-move return), plus one fractional point sliding toward the next node.
        /// lenS is the reveal length in node-index units (0 = just the tail, path.Count-1 = fully
        /// formed).
        /// </summary>
        private static List<Vector3> BuildFormationRevealPoints(List<Dot> path, float lenS, float zOffset)
        {
            lenS = Mathf.Clamp(lenS, 0f, path.Count - 1);
            int fullIndex = Mathf.FloorToInt(lenS);

            var points = new List<Vector3>(fullIndex + 2);
            for (int i = 0; i <= fullIndex; i++)
            {
                Vector3 p = path[i].transform.position; p.z = zOffset;
                points.Add(p);
            }

            float frac = lenS - fullIndex;
            if (frac > 0.0001f && fullIndex + 1 < path.Count)
            {
                Vector3 p0 = path[fullIndex].transform.position; p0.z = zOffset;
                Vector3 p1 = path[fullIndex + 1].transform.position; p1.z = zOffset;
                points.Add(Vector3.Lerp(p0, p1, frac));
            }

            return points;
        }

#if !MT_DOTWEEN
        private System.Collections.IEnumerator ArrowFormationFallback(float delay, System.Action<float> reveal, System.Action finish)
        {
            if (delay > 0f) yield return new WaitForSecondsRealtime(delay);
            float elapsed = 0f;
            while (elapsed < formationDuration)
            {
                elapsed += Time.deltaTime;
                float p = Mathf.Clamp01(elapsed / Mathf.Max(0.0001f, formationDuration));
                reveal(Mathf.SmoothStep(0f, 1f, p));
                yield return null;
            }
            finish();
        }
#endif

        private ArrowLine TrySpawnLineFromDef(ArrowLineDef def)
        {
            if (def == null) return null;
            if (!arrowLinePrefab)
            {
                Debug.LogError("[LevelManager] ArrowLine prefab not assigned.");
                return null;
            }
            if (!GridManager.I)
            {
                Debug.LogError("[LevelManager] GridManager.I is null.");
                return null;
            }

            var nodeDots = new List<Dot>(def.path?.Count ?? 0);
            if (def.path == null || def.path.Count < 2)
            {
                Debug.LogWarning("[LevelManager] ArrowLineDef has <2 points; skipped.");
                return null;
            }
            foreach (var g in def.path)
            {
                var d = GridManager.I.GetDot(g);
                if (!d)
                {
                    Debug.LogWarning($"[LevelManager] Missing Dot at {g}; skipping this ArrowLine.");
                    return null;
                }
                nodeDots.Add(d);
            }

            var firstPos = nodeDots[0].transform.position;
            var go = Instantiate(arrowLinePrefab, firstPos, Quaternion.identity, arrowsParent);
            var line = go.GetComponent<ArrowLine>();
            if (!line) { Debug.LogError("[LevelManager] Spawned prefab has no ArrowLine."); Destroy(go); return null; }

            // line.stepTime = def.stepTime;
            line.stepTime = moveSpeedForStep;
            line.zOffset = def.zOffset;
            line.occupyAllNodes = def.occupyAllNodes;
            line.headZ = def.headZ;
            line.hitColor = def.hitColor;
            line.autoRunToEnd = autoRunToEnd;
            var lr = line.RenderedLine;
            if (lr) ArrowLine.TintLineRenderer(lr, def.lineColor);

            line.nodes = nodeDots;

            var fi = typeof(ArrowLine).GetField("startIndex",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (fi != null) fi.SetValue(line, Mathf.Clamp(def.startIndex, 0, nodeDots.Count - 1));

            line.SyncVisualImmediate();

            _spawnedLines.Add(line);
            return line;
        }

        public bool FindLineCanBeRemove()
        {
            if (_spawnedLines.Count == 0)
            {
                Debug.Log("[LevelManager] FindLineCanBeRemove: no spawned lines.");
                return false;
            }

            var validLines = new List<ArrowLine>(_spawnedLines.Count);
            int totalChecked = 0;

            foreach (ArrowLine line in _spawnedLines)
            {
                totalChecked++;
                if (!line)
                {
                    Debug.Log($"[LevelManager] FindLineCanBeRemove: skipped null line at index {totalChecked - 1}.");
                    continue;
                }

                if (line.CanBeRemove())
                {
                    validLines.Add(line);
                }
                else
                {
                    Debug.Log($"[LevelManager] FindLineCanBeRemove: '{line.name}' rejected by CanBeRemove().");
                }
            }

            Debug.Log($"[LevelManager] FindLineCanBeRemove: checked {totalChecked} lines, {validLines.Count} valid.");
            if (validLines.Count == 0)
                return false;

            int selectedIndex = Random.Range(0, validLines.Count);
            ArrowLine selectedLine = validLines[selectedIndex];
            Debug.Log($"[LevelManager] FindLineCanBeRemove: selected '{selectedLine.name}' at valid index {selectedIndex}.");
            selectedLine.BlinkArrowLine();
            var drawn = selectedLine.RenderedLine;
            if (cameraController != null && drawn != null && drawn.positionCount > 0)
                cameraController.PlayHintZoom(drawn.GetPosition(drawn.positionCount - 1));
            return true;
        }
        public void ShowGrid()
        {
            foreach (ArrowLine line in _spawnedLines)
                if (line) line.ShowGrid();
        }

        // Magic Wand: a random arrow that can leave right now
        public ArrowLine FindNextRemovableLine(HashSet<ArrowLine> exclude = null)
        {
            var valid = new List<ArrowLine>();
            foreach (ArrowLine line in _spawnedLines)
            {
                if (!line || (exclude != null && exclude.Contains(line))) continue;
                if (line.CanAcceptTap && line.CanBeRemove()) valid.Add(line);
            }
            return valid.Count == 0 ? null : valid[Random.Range(0, valid.Count)];
        }

        public void NotifyBoosterUsed() { }


        public void ReloadLevel()
        {
            GridManager.I.ClearGridOccupant();
            if (currentLevelIndex >= 0) LoadLevel(currentLevelIndex);
        }

        public void IncreaseLevelNumber()
        {
            if (levels == null || levels.Count == 0) return;
            currentLevelIndex = currentLevelIndex + 1;
        }
        public void LoadNextLevel()
        {
            LoadLevel(currentLevelIndex);
        }

        public void AdvanceEraserTutorialStep()
        {
            if (tutorialManager != null) tutorialManager.AdvanceEraserTutorialStep();
        }

        public void HideTutorial()
        {
            if (tutorialManager != null)
                tutorialManager.HideTutorial();
        }
        public void ShowTutorial()
        {
            if (tutorialManager != null)
                tutorialManager.ShowTutorial(currentLevelIndex);
        }
        // ---------- Dot Index ----------
        private void BuildDotIndex()
        {
            _dotIndex = new Dictionary<Vector2Int, Dot>(256);
            Dot[] dots;
            if (dotsParent)
                dots = dotsParent.GetComponentsInChildren<Dot>(true);
            else
                dots = FindObjectsByType<Dot>(FindObjectsInactive.Include, FindObjectsSortMode.None); // whole scene fallback

            foreach (var d in dots)
            {
                // last one wins if duplicates exist
                _dotIndex[d.G] = d;
            }
        }


        public void ClearAllArrows()
        {
            for (int i = _spawnedLines.Count - 1; i >= 0; i--)
            {
                var l = _spawnedLines[i];
                if (!l) continue;
#if UNITY_EDITOR
                if (!Application.isPlaying) DestroyImmediate(l.gameObject);
                else Destroy(l.gameObject);
#else
                Destroy(l.gameObject);
#endif
            }
            _spawnedLines.Clear();
        }


        // Optional: call this from ArrowLine when it destroys itself on exit
        public void OnLineExited(ArrowLine line)
        {
            if (_spawnedLines.Contains(line))
            {
                _spawnedLines.Remove(line);
                if (_spawnedLines.Count == 0)
                {
                    PlayCompletionFitThenCelebrate();
                }

            }
        }

        // If the player zoomed or panned, ease back to the level fit before celebrating
        private void PlayCompletionFitThenCelebrate()
        {
            void StartCelebration()
            {
                // Grid dots ripple and confetti first, then the win panel
                GridManager.I?.AnimateDotsOnLevelComplete();
                uiManager.PlayConfity();
                Invoke(nameof(CallComplete), 1.2f);
            }

            if (cameraController == null || !_hasCachedLevelBounds || !cameraController.HasUserModifiedView)
            {
                StartCelebration();
                return;
            }

            if (ArrowInputManager.Instance != null)
                ArrowInputManager.Instance.InputSuspended = true;

            cameraController.PlayFormationIntro(_cachedLevelBounds, formationPadding, formationDuration, () =>
            {
                if (ArrowInputManager.Instance != null)
                    ArrowInputManager.Instance.InputSuspended = false;
                StartCelebration();
            });
        }

        void CallComplete()
        {
            onLevelWin?.Invoke();
        }

        // ---------- Utils ----------
        public void OnLineHit()
        {
            if (uiManager != null)
                uiManager.RemoveLife();
        }
    }
}
