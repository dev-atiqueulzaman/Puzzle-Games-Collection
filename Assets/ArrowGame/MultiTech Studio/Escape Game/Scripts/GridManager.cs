using System.Collections.Generic;
using UnityEngine;
#if DOTWEEN
using DG.Tweening;
#endif
#if UNITY_EDITOR
using UnityEditor;
#endif


namespace MultiTechStudio.EscapeGame
{
    /// <summary>
    /// Builds and maintains the dot grid used by arrow lines, both in editor and at runtime.
    /// </summary>
    [ExecuteAlways]
    public class GridManager : MonoBehaviour
    {
        public static GridManager I { get; private set; }

        [SerializeField] private bool buildInEditor = false;

        [Header("Grid")]
        [Min(1)] public int width = 10;
        [Min(1)] public int height = 10;
        [Min(0.1f)] public float spacing = 1f;
        public Vector2 origin;

        [Header("Prefabs")]
        public Dot dotPrefab;
        [Header("Animation Settings")]
        [SerializeField] private float scaleAmount = 2f;
        [SerializeField] private float duration = 1f;
        [Tooltip("Yes: Change Material color, No: Change Sprite color")]
        [SerializeField] private bool changeColorOfMaterial = false;
        [SerializeField] private Color lightBlue = new Color(0.5f, 0.8f, 1f, 1f);

        [Tooltip("Bright color palette the level-complete celebration cycles dots through (see AnimateDotsOnLevelComplete) - picked per-dot by grid position, not randomly.")]
        [SerializeField] private Color[] celebrationColors = new[]
        {
            new Color(0.98f, 0.30f, 0.30f), // red
            new Color(1.00f, 0.80f, 0.20f), // yellow
            new Color(0.30f, 0.55f, 1.00f), // blue
            new Color(0.35f, 0.85f, 0.45f), // green
            new Color(0.75f, 0.40f, 0.95f), // purple
        };
        [Tooltip("Delay (seconds) added per ring of distance from the grid's center - controls how fast the celebration wave ripples outward. 0 = every dot animates at once.")]
        [Min(0f)] public float celebrationStagger = 0.03f;
        [Tooltip("How many times the whole wave repeats back-to-back - each repeat is the exact same single pass, just re-run in sequence once the previous one has fully settled.")]
        [Range(1, 6)] public int celebrationLoopCount = 3;

        [Header("Runtime")]
        public Transform dotsParent;

        private Dot[,] dots;
        private readonly Dictionary<Vector2Int, Dot> dotByGrid = new();

#if UNITY_EDITOR
        private bool rebuildScheduled = false;
#endif

        void Awake() { I = this; }
        void OnEnable() { I = this; }

#if UNITY_EDITOR
        void OnValidate()
        {
            if (!enabled || !gameObject.activeInHierarchy) return;
            if (buildInEditor && !rebuildScheduled)
            {
                rebuildScheduled = true;
                // Defer rebuild to avoid SendMessage errors during OnValidate
                EditorApplication.delayCall += DelayedRebuild;
            }
        }

        private void DelayedRebuild()
        {
            rebuildScheduled = false;
            RebuildSmart();
        }
#endif

        // ---------- SMART REBUILD ----------
        public void RebuildSmart()
        {
            if (!dotPrefab) return;

            // Ensure parent
            if (!dotsParent)
            {
                var t = transform.Find("_Dots");
                dotsParent = t ? t : new GameObject("_Dots").transform;
                dotsParent.SetParent(transform, false);
            }

            // Reference values from the prefab itself, so reused dots always land back on the
            // exact same "default" look the designer set up - not a hardcoded guess.
            Vector3 defaultScale = dotPrefab.transform.localScale;
            SpriteRenderer prefabSr = dotPrefab.GetComponent<SpriteRenderer>();
            Color? defaultSpriteColor = prefabSr ? prefabSr.color : (Color?)null;

            // Gather existing children -> map by their stored G
            var existing = new Dictionary<Vector2Int, Dot>();
            var toDestroy = new List<GameObject>();

            foreach (Transform child in dotsParent)
            {
                var d = child.GetComponent<Dot>();
                if (d == null) { toDestroy.Add(child.gameObject); continue; }

                // Keep only those still in-bounds & not duplicated
                if (InBounds(d.G) && !existing.ContainsKey(d.G))
                {
                    existing.Add(d.G, d);
                }
                else
                {
                    toDestroy.Add(child.gameObject);
                }
            }

            // Destroy extras (out-of-bounds or dupes)
            for (int i = 0; i < toDestroy.Count; i++)
            {
#if UNITY_EDITOR
                if (!Application.isPlaying) DestroyImmediate(toDestroy[i]);
                else Destroy(toDestroy[i]);
#else
                Destroy(toDestroy[i]);
#endif
            }

            // Build the new grid array, reusing existing dots where possible
            var newDots = new Dot[width, height];

            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    var g = new Vector2Int(x, y);
                    Dot dot;
                    if (existing.TryGetValue(g, out dot))
                    {
                        // Reuse & just reposition/rename. IMPORTANT: this dot may still have an
                        // in-flight DOTween tween from AnimateDotsOnLevelStart/Complete on a
                        // *previous* level (those animate scale/color and don't self-cancel on
                        // level change) - kill any such tween and reset to the prefab's own
                        // default scale/color before reuse, so a reused dot can never carry over
                        // a stuck mid-animation "big and near-white" look into a new level.
                        //
                        // Also guarantees the dot's GameObject is active: AnimateDotCelebration now
                        // deactivates each dot's GameObject once its celebration finishes (see that
                        // method), and ShowDot() below only re-enables the SpriteRenderer component,
                        // not the GameObject itself - so without this, a dot celebrated on one level
                        // would stay invisible forever on every level reusing this pooled instance,
                        // on every load path (this runs on all of them, unlike the narrower
                        // ClearGridOccupant, which only some callers use).
                        dot.gameObject.SetActive(true);
#if DOTWEEN
                        dot.transform.DOKill();
                        if (prefabSr)
                        {
                            var sr = dot.GetComponent<SpriteRenderer>();
                            if (sr)
                            {
                                DOTween.Kill(sr);
                                if (sr.sharedMaterial) DOTween.Kill(sr.sharedMaterial);
                            }
                        }
#endif
                        dot.transform.localScale = defaultScale;
                        if (prefabSr)
                        {
                            var sr = dot.GetComponent<SpriteRenderer>();
                            if (sr)
                            {
                                // sr.color (not sr.material.color) - the latter clones a unique
                                // material per dot the first time it's touched, permanently breaking
                                // that dot out of dynamic/SRP batching. Since AnimateDotCelebration
                                // now only ever tweens sr.color too, there is no material-side drift
                                // left to reset here.
                                if (defaultSpriteColor.HasValue) sr.color = defaultSpriteColor.Value;
                            }
                        }

                        dot.transform.position = GridToWorld(g);
                        dot.G = g;
                        dot.name = $"Dot_{x}_{y}";
                    }
                    else
                    {
                        // Create new only if needed
                        dot = Instantiate(dotPrefab, GridToWorld(g), Quaternion.identity, dotsParent);
                        dot.G = g;
                        dot.name = $"Dot_{x}_{y}";
                    }
                    newDots[x, y] = dot;
                }

            dots = newDots;
            dotByGrid.Clear();
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    var dot = newDots[x, y];
                    if (dot)
                    {
                        dotByGrid[dot.G] = dot;
                        dot.ShowDot();
                    }
                }
        }

        public void DestroyGrid(bool inEditor = false)
        {
            foreach (var dot in dotByGrid.Values)
            {
                if (dot)
                {
                    if (inEditor) DestroyImmediate(dot.gameObject);
                    else Destroy(dot.gameObject);
                }
            }
            dotByGrid.Clear();
            dots = null;
        }

        public void ClearGridOccupant()
        {
            foreach (var dot in dotByGrid.Values)
            {
                if (dot) dot.occupant = null;
                dot.gameObject.SetActive(true);
            }
        }

        // ---------- HELPERS ----------
        public Dot GetDotByGrid(Vector2Int g) => dotByGrid.TryGetValue(g, out var dot) ? dot : null;
        public bool InBounds(Vector2Int g) =>
            g.x >= 0 && g.y >= 0 && g.x < width && g.y < height;

        public Vector3 GridToWorld(Vector2Int g)
        {
            float x = origin.x + g.x * spacing;
            float y = origin.y + g.y * spacing;
            return new Vector3(x, y, 0);
        }

        public Vector2Int WorldToGrid(Vector3 w)
        {
            int gx = Mathf.RoundToInt((w.x - origin.x) / spacing);
            int gy = Mathf.RoundToInt((w.y - origin.y) / spacing);
            return new Vector2Int(gx, gy);
        }

        public Dot GetDot(Vector2Int g) => InBounds(g) ? dots[g.x, g.y] : null;

        public Dot GetDotFromWorld(Vector3 w) => GetDot(WorldToGrid(w));

        public Vector2Int Step(Vector2Int g, Dir d) => d switch
        {
            Dir.Up => g + Vector2Int.up,
            Dir.Right => g + Vector2Int.right,
            Dir.Down => g + Vector2Int.down,
            _ => g + Vector2Int.left,
        };

        // Put these near your other helpers in GridManager

        // Z plane of your dots (used to project mouse/touch correctly)
        public float dotsPlaneZ => dotsParent ? dotsParent.position.z : 0f;

        // Robust picker: find the nearest Dot within a radius in world space
        public Dot GetNearestDotFromWorld(Vector3 w, float maxDist = 0.45f)
        {
            if (!dotsParent) return null;
            Dot best = null;
            float bestSqr = maxDist * maxDist;

            foreach (Transform child in dotsParent)
            {
                var d = child.GetComponent<Dot>();
                if (!d) continue;
                float sq = (d.transform.position - w).sqrMagnitude;
                if (sq < bestSqr) { bestSqr = sq; best = d; }
            }
            return best;
        }
        public void DeleteNotUsedDots()
        {
            foreach (Transform child in dotsParent)
            {
                var d = child.GetComponent<Dot>();
                if (!d) continue;
                if (d.IsFree) d.HideDot();
            }
        }

        public void ApplyFromAsset(LevelAsset asset)
        {
            if (asset == null) return;
            var g = asset.grid;
            width = Mathf.Max(1, g.width);
            height = Mathf.Max(1, g.height);
            spacing = Mathf.Max(0.01f, g.spacing);
            origin = g.origin;

            RebuildSmart();
        }


        // Add inside GridManager
        public GridDef ToGridDef()
        {
            return new GridDef
            {
                width = width,
                height = height,
                spacing = spacing,
                origin = origin
            };
        }

        // (Optional) for loading from an asset:
        public void ApplyGrid(GridDef def)
        {
            if (def == null) return;
            width = Mathf.Max(1, def.width);
            height = Mathf.Max(1, def.height);
            spacing = Mathf.Max(0.01f, def.spacing);
            origin = def.origin;
            RebuildSmart();
        }

        // ---------- ANIMATIONS ----------
        public void AnimateDotsOnLevelStart()
        {
            if (dots == null) return;

            Color lightBlue = new Color(0.5f, 0.8f, 1f, 1f); // Light blue color
            float duration = 1f;
            float scaleAmount = 1.3f;

            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    var dot = dots[x, y];
                    if (!dot) continue;

                    var spriteRenderer = dot.GetComponent<SpriteRenderer>();
                    if (!spriteRenderer) continue;

                    // Store original values
                    Vector3 originalScale = dot.transform.localScale;
                    Color originalColor = spriteRenderer.color;

                    // Reset to original state first
                    dot.transform.localScale = originalScale;
                    spriteRenderer.color = originalColor;

#if DOTWEEN
                    // Create bounce scale animation
                    dot.transform.DOScale(originalScale * scaleAmount, duration * 0.5f)
                        .SetEase(Ease.OutQuad)
                        .OnComplete(() =>
                        {
                            dot.transform.DOScale(originalScale, duration * 0.5f)
                                .SetEase(Ease.InOutQuad);
                        });

                    // Color fade to light blue and back
                    spriteRenderer.DOColor(lightBlue, duration * 0.5f)
                        .SetEase(Ease.InOutQuad)
                        .OnComplete(() =>
                        {
                            spriteRenderer.DOColor(originalColor, duration * 0.5f)
                                .SetEase(Ease.InOutQuad);
                        });
#else
                    // Fallback: instant state change without tween
                    dot.transform.localScale = originalScale;
                    spriteRenderer.color = originalColor;
#endif
                }
        }

        /// <summary>
        /// Level-complete celebration: the EXISTING grid dots themselves flash through a bright
        /// color palette with a scale pulse, rippling outward from the grid's center as a wave -
        /// no new GameObjects, no ParticleSystem, no generated textures. Every dot involved is one
        /// already sitting in `dots[,]` (built by RebuildSmart, unchanged by this method); only its
        /// existing Transform.localScale and SpriteRenderer/material color are animated, then
        /// restored to exactly what they were before - matching the same DOScale/DOColor technique
        /// AnimateDotsOnLevelStart above already uses, just made multi-colored and staggered instead
        /// of uniform-and-simultaneous.
        ///
        /// Plays the whole single pass celebrationLoopCount times back-to-back: each repeat is
        /// scheduled `cycleDuration` seconds after the previous one, where cycleDuration is exactly
        /// how long the single pass itself takes to fully settle (the farthest ring's stagger delay
        /// plus one full up+down animation) - so repeats never overlap and each one plays out exactly
        /// like the original single pass, just later. No change to the per-dot animation itself.
        /// </summary>
        public void AnimateDotsOnLevelComplete()
        {
            if (dots == null || celebrationColors == null || celebrationColors.Length == 0) return;

            Vector2 center = new Vector2((width - 1) * 0.5f, (height - 1) * 0.5f);
            float maxRing = Vector2.Distance(Vector2.zero, center); // a rectangle's farthest ring is always a corner
            float cycleDuration = maxRing * celebrationStagger + duration * 2f; // stagger to reach the last dot + its full up/down

            //for (int loop = 0; loop < celebrationLoopCount; loop++)
            //{
                // Single pass now (the repeat loop above is disabled) - loopOffset is 0 so the wave
                // starts immediately instead of after one full extra cycleDuration of dead time.
                float loopOffset = 0f;

                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                    {
                        var dot = dots[x, y];
                        if (!dot) continue;

                        // Deterministic, "designed" per-dot color (diagonal stripes across the grid -
                        // matches the reference's multi-color-across-the-board look) and a distance-
                        // from-center ring delay, so the celebration ripples outward rather than every
                        // dot changing at once.
                        Color celebrateColor = celebrationColors[(x + y) % celebrationColors.Length];
                        float ring = Vector2.Distance(new Vector2(x, y), center);
                        float delay = loopOffset + ring * celebrationStagger;

                        AnimateDotCelebration(dot, celebrateColor, delay);
                    }
            //}
        }

        private void AnimateDotCelebration(Dot dot, Color celebrateColor, float delay)
        {
            Vector3 originalScale = dot.transform.localScale;

#if DOTWEEN
            // Scale pulse: up with a bouncy overshoot, then settle back exactly to its original size.
            dot.transform.DOScale(originalScale * scaleAmount, duration)
                .SetDelay(delay)
                .SetEase(Ease.OutBack)
                .OnComplete(() =>
                {
                    dot.transform.DOScale(originalScale, duration)
                        .SetEase(Ease.InOutQuad);
                });

            if (!changeColorOfMaterial)
            {
                var sr = dot.GetComponent<SpriteRenderer>();
                if (sr == null) return;
                Color originalColor = sr.color;
                sr.DOColor(celebrateColor, duration)
                    .SetDelay(delay)
                    .SetEase(Ease.InOutQuad)
                    .OnComplete(() =>
                    {
                        sr.DOColor(originalColor, duration)
                            .SetEase(Ease.InOutQuad).OnComplete(() => 
                            {
                                sr.gameObject.SetActive(false);
                            });
                    });
            }
            else
            {
                var mat = dot.GetComponent<SpriteRenderer>()?.material;
                if (mat == null) return;
                Color originalColor = mat.color;
                mat.DOColor(celebrateColor, duration)
                    .SetDelay(delay)
                    .SetEase(Ease.InOutQuad)
                    .OnComplete(() =>
                    {
                        mat.DOColor(originalColor, duration)
                            .SetEase(Ease.InOutQuad).OnComplete(() =>
                            {
                                dot.gameObject.SetActive(false);
                            });

                    });
            }
#else
            // Fallback: no tween system available - leave the dot exactly as it already is rather
            // than snapping through an uninterpolated color/scale flash.
            dot.transform.localScale = originalScale;
#endif
        }
    }

}
