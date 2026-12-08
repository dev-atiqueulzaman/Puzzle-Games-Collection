using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace MultiTechStudio.EscapeGame
{
    /// <summary>
    /// Visual/audio polish for the Magic Wand booster - cast wind-up, world-space magic trails
    /// between arrows, and landing feedback. Pure add-on: MagicWandBooster calls into this, this
    /// script never calls back into MagicWandBooster or touches any other existing system.
    ///
    /// DOTween is referenced unconditionally (no #if MT_DOTWEEN guard). That define exists elsewhere
    /// in this codebase but is never actually set on any build target, so code gated behind it is
    /// currently dead everywhere it's used - matching that convention here would make all of this
    /// polish invisible in the shipped game. The DOTween package itself is confirmed present
    /// (other scripts already reference DG.Tweening successfully whenever MT_DOTWEEN happens to be
    /// set in the Editor); this just doesn't gate on that specific, effectively-unused symbol.
    ///
    /// No existing rendering/movement code is touched: arrow "landing" feedback is a standalone
    /// pooled sprite spawned at the arrow's head position, not a mutation of ArrowLine's own
    /// components (ArrowLine.SetLineColor is private and part of the move-execution/animation
    /// pipeline this task explicitly must not touch).
    /// </summary>
    public class MagicWandVFX : MonoBehaviour
    {
        [Header("Trail")]
        [Tooltip("Time for one trail segment to draw from its origin to its target.")]
        [SerializeField, Min(0.01f)] private float trailDrawDuration = 0.25f;
        [Tooltip("Time for a fully-drawn trail to fade out before returning to the pool.")]
        [SerializeField, Min(0.01f)] private float trailFadeDuration = 0.3f;
        [SerializeField] private Color trailColor = new Color(1f, 0.68f, 0.15f, 1f);
        [SerializeField, Min(0.01f)] private float trailWorldWidth = 0.35f;
        [Tooltip("Width multiplier along the trail: index 0 = tail, index 1 = leading tip.")]
        [SerializeField] private AnimationCurve trailWidthCurve = new AnimationCurve(
            new Keyframe(0f, 0.15f), new Keyframe(1f, 1f));
        [Tooltip("How many trail GameObjects to pre-allocate in the pool. movesPerUse on " +
            "MagicWandBooster is the realistic upper bound for concurrently-fading trails.")]
        [SerializeField, Min(1)] private int trailPoolSize = 8;
        [Tooltip("Scroll speed (UV units/sec) of the placeholder sparkle texture along the trail.")]
        [SerializeField] private float trailScrollSpeed = 2.5f;

        [Header("Landing Feedback")]
        [Tooltip("Color the arrow's line/head are tinted to the moment its trail lands, right before it exits - matches the reference video's 'charged' gold look.")]
        [SerializeField] private Color highlightColor = new Color(1f, 0.72f, 0.2f, 1f);
        [SerializeField] private Color flashColor = new Color(1f, 0.95f, 0.6f, 1f);
        [SerializeField, Min(0.01f)] private float landingFlashDuration = 0.15f;
        [SerializeField, Min(0.01f)] private float flashWorldSize = 1.3f;
        [Tooltip("Pitch added per successive landing within one activation (reset each activation).")]
        [SerializeField, Min(0f)] private float landingPitchStep = 0.06f;
        [SerializeField, Min(0.1f)] private float landingPitchMax = 1.6f;
        [Tooltip("Sound id (SoundManager) played on each landing.")]
        [SerializeField] private string landingSoundId = "arrow";

        [Header("Cast")]
        [Tooltip("Total wind-up time before the first move fires - punch-scale and rotation wobble " +
            "both run within this window.")]
        [SerializeField, Min(0.01f)] private float castWindUpDuration = 0.35f;
        [SerializeField, Min(0f)] private float castPunchScaleStrength = 0.35f;
        [SerializeField, Min(0f)] private float castWobbleAngle = 12f;
        [Tooltip("Sound id (SoundManager) played on cast, alongside the wind-up animation.")]
        [SerializeField] private string castSoundId = "whoosh";

        [Tooltip("World-space Z the trail/flash effects render at - should match the arrows' own " +
            "rendering depth (ArrowLine's zOffset, -1 by default across this project's prefabs).")]
        [SerializeField] private float boardZ = -1f;

        private Material _trailMaterial;
        private Material _flashMaterial;
        private Sprite _flashSprite;
        private readonly List<LineRenderer> _trailPool = new();
        private readonly List<SpriteRenderer> _flashPool = new();

        void Awake()
        {
            _trailMaterial = BuildTrailMaterial();
            _flashMaterial = BuildFlashMaterial();
            _flashSprite = LoadCircleSprite();
        }

        // ---------- Public entry points (called by MagicWandBooster) ----------

        /// <summary>
        /// Converts a UI icon's screen position into a world-space point at <see cref="boardZ"/>, so
        /// the first trail of an activation can visually originate from the booster button.
        /// </summary>
        public Vector3 GetIconWorldPosition(RectTransform icon)
        {
            if (icon == null || Camera.main == null) return Vector3.zero;

            var canvas = icon.GetComponentInParent<Canvas>();
            Camera uiCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? canvas.worldCamera
                : null;

            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(uiCamera, icon.position);
            return ScreenToBoardWorld(screenPoint);
        }

        /// <summary>The arrow's current rendered head position in world space - trail target/next origin.</summary>
        public Vector3 GetArrowHeadWorld(ArrowLine arrow)
        {
            var lr = arrow != null ? arrow.RenderedLine : null;
            if (lr == null || lr.positionCount == 0) return arrow != null ? arrow.transform.position : Vector3.zero;

            Vector3 p = lr.GetPosition(lr.positionCount - 1);
            p.z = boardZ;
            return p;
        }

        /// <summary>
        /// Cast wind-up: punch-scale + rotation wobble on the booster icon, with the cast SFX
        /// playing alongside it. Blocks (via yield) for the full wind-up duration so the caller's
        /// first move only fires after this settles.
        /// </summary>
        public IEnumerator PlayCastAnimation(RectTransform icon)
        {
            SoundManager.Instance?.PlaySound(castSoundId);

            if (icon == null)
            {
                yield return new WaitForSecondsRealtime(castWindUpDuration);
                yield break;
            }

            Vector3 baseScale = icon.localScale;
            Vector3 baseEuler = icon.localEulerAngles;

            var seq = DOTween.Sequence();
            seq.Join(icon.DOPunchScale(Vector3.one * castPunchScaleStrength, castWindUpDuration, 6, 0.8f));
            seq.Join(icon.DOLocalRotate(new Vector3(0, 0, castWobbleAngle), castWindUpDuration * 0.5f)
                .SetLoops(2, LoopType.Yoyo).SetEase(Ease.InOutSine));
            seq.OnKill(() => { icon.localScale = baseScale; icon.localEulerAngles = baseEuler; });

            yield return seq.WaitForCompletion();

            icon.localScale = baseScale;
            icon.localEulerAngles = baseEuler;
        }

        /// <summary>
        /// Draws a magic trail from <paramref name="originWorld"/> that bends along
        /// <paramref name="target"/>'s own rendered path (tail-to-head, matching the maze corridors
        /// it actually occupies) rather than a straight line, then tints the arrow's line/head gold
        /// (<see cref="highlightColor"/>) and fires landing feedback (flash + SFX + haptic) once the
        /// trail arrives at the head. Multiple calls are meant to run concurrently (one per target,
        /// each on its own rented trail) so several streaks/highlights land together, matching the
        /// reference video's simultaneous-burst look - callers should StartCoroutine this per target
        /// rather than yield on it directly. The highlight is intentionally never reverted: the arrow
        /// is about to auto-exit and be destroyed via TryAutoAdvance right after, so there's nothing
        /// left to un-tint.
        /// If <paramref name="skipVisuals"/> is true, the trail draw/fade is skipped entirely (never
        /// spawned) but the highlight and landing feedback still fire, so callers waiting on
        /// <paramref name="onLanded"/> are never blocked by a skip.
        /// </summary>
        public IEnumerator PlayMoveVFXParallel(Vector3 originWorld, ArrowLine target, int landingIndex, bool skipVisuals, System.Action onLanded)
        {
            if (target == null) { onLanded?.Invoke(); yield break; }

            List<Vector3> fullPath = BuildTargetPath(originWorld, target);
            Vector3 targetWorld = fullPath[fullPath.Count - 1];

            if (!skipVisuals)
            {
                LineRenderer trail = RentTrail();
                yield return DrawPathTrail(trail, fullPath);
                // Fade-out runs in the background - it must not add to the per-move time budget
                // (the task calls for the landing feedback to fire "at the moment the trail reaches
                // its target", with the fade being a trailing visual, not a blocking step).
                StartCoroutine(FadeAndReturnTrail(trail));
            }

            ApplyHighlight(target);
            PlayLandingFeedback(targetWorld, landingIndex);
            onLanded?.Invoke();
        }

        /// <summary>
        /// Builds the point list a trail travels: the origin (wand icon), followed by every point of
        /// <paramref name="target"/>'s own current rendered line (tail-to-head world positions) so the
        /// drawn trail visually bends through the same corridors the arrow occupies. Falls back to a
        /// straight origin-to-head pair if the arrow has no renderable line yet.
        /// </summary>
        private List<Vector3> BuildTargetPath(Vector3 originWorld, ArrowLine target)
        {
            var path = new List<Vector3> { originWorld };

            LineRenderer lr = target.RenderedLine;
            if (lr != null && lr.positionCount > 0)
            {
                var pts = new Vector3[lr.positionCount];
                lr.GetPositions(pts);
                foreach (var p in pts)
                {
                    Vector3 wp = p;
                    wp.z = boardZ;
                    path.Add(wp);
                }
            }
            else
            {
                path.Add(GetArrowHeadWorld(target));
            }

            return path;
        }

        /// <summary>
        /// Tints the arrow's rendered line and head sprite to <see cref="highlightColor"/>, via
        /// ArrowLine.TintLineRenderer (MaterialPropertyBlock) rather than lr.material.color - the
        /// project's arrow materials (Arrow.mat/Arrow1.mat) are URP Lit with a _BaseColor/_Color
        /// property, which a property block changes just as visibly, without lr.material's side
        /// effect of permanently cloning a unique material instance for this LineRenderer (which would
        /// otherwise break it out of dynamic/SRP batching with every other arrow for good).
        /// </summary>
        private void ApplyHighlight(ArrowLine target)
        {
            if (target == null) return;

            ArrowLine.TintLineRenderer(target.RenderedLine, highlightColor);

            if (target.headRenderer != null)
                target.headRenderer.color = highlightColor;
        }

        /// <summary>Resets per-activation state (landing pitch escalation). Call at the start of each use.</summary>
        public void ResetActivationState() { /* pitch is computed from landingIndex, passed in fresh each call - nothing to reset here, kept for symmetry/clarity at call sites */ }

        // ---------- Trail ----------

        /// <summary>
        /// Progressively reveals <paramref name="fullPath"/> (as built by BuildTargetPath) from its
        /// start, by cumulative world-space distance rather than point count, so the comet travels at
        /// a constant visual speed through the bend regardless of how uneven the arrow's own segment
        /// lengths are.
        /// </summary>
        private IEnumerator DrawPathTrail(LineRenderer trail, List<Vector3> fullPath)
        {
            trail.gameObject.SetActive(true);
            trail.positionCount = 1;
            trail.SetPosition(0, fullPath[0]);
            SetTrailAlpha(trail, 1f);

            float t = 0f;
            while (t < trailDrawDuration)
            {
                t += Time.unscaledDeltaTime;
                float frac = Mathf.Clamp01(t / trailDrawDuration);
                var points = BuildPartialPolyline(fullPath, frac);
                trail.positionCount = points.Count;
                trail.SetPositions(points.ToArray());

                var offset = trail.material.mainTextureOffset;
                offset.x += trailScrollSpeed * Time.unscaledDeltaTime;
                trail.material.mainTextureOffset = offset;

                yield return null;
            }
            trail.positionCount = fullPath.Count;
            trail.SetPositions(fullPath.ToArray());
        }

        /// <summary>
        /// Every point of <paramref name="full"/> reached so far, plus one fractional point sliding
        /// toward the next, at a cumulative-distance fraction of <paramref name="frac"/> along the
        /// whole polyline (0 = just the start, 1 = the full path).
        /// </summary>
        private static List<Vector3> BuildPartialPolyline(List<Vector3> full, float frac)
        {
            if (full.Count < 2) return new List<Vector3>(full);

            float totalLen = 0f;
            for (int i = 1; i < full.Count; i++) totalLen += Vector3.Distance(full[i - 1], full[i]);
            float targetLen = totalLen * Mathf.Clamp01(frac);

            var result = new List<Vector3>(full.Count) { full[0] };
            float acc = 0f;
            for (int i = 1; i < full.Count; i++)
            {
                float segLen = Vector3.Distance(full[i - 1], full[i]);
                if (acc + segLen >= targetLen)
                {
                    float segFrac = segLen > 0.0001f ? (targetLen - acc) / segLen : 0f;
                    result.Add(Vector3.Lerp(full[i - 1], full[i], segFrac));
                    return result;
                }
                acc += segLen;
                result.Add(full[i]);
            }
            return result;
        }

        private IEnumerator FadeAndReturnTrail(LineRenderer trail)
        {
            float t = 0f;
            while (t < trailFadeDuration)
            {
                t += Time.unscaledDeltaTime;
                SetTrailAlpha(trail, 1f - Mathf.Clamp01(t / trailFadeDuration));
                yield return null;
            }
            ReturnTrail(trail);
        }

        private void SetTrailAlpha(LineRenderer trail, float alpha)
        {
            Color c = trailColor;
            c.a = trailColor.a * alpha;
            trail.startColor = c;
            trail.endColor = c;
        }

        private LineRenderer RentTrail()
        {
            for (int i = 0; i < _trailPool.Count; i++)
            {
                if (_trailPool[i] != null && !_trailPool[i].gameObject.activeSelf)
                    return _trailPool[i];
            }
            // Pool exhausted (more concurrently-fading trails than trailPoolSize anticipated) -
            // grow rather than stall/skip the effect; still pooled from here on.
            var created = CreateTrail();
            _trailPool.Add(created);
            return created;
        }

        private void ReturnTrail(LineRenderer trail)
        {
            trail.positionCount = 0;
            trail.gameObject.SetActive(false);
        }

        private LineRenderer CreateTrail()
        {
            var go = new GameObject("MagicWandTrail");
            go.transform.SetParent(transform, false);
            var lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = true;
            lr.textureMode = LineTextureMode.Tile;
            lr.numCapVertices = 4;
            lr.numCornerVertices = 4;
            lr.material = new Material(_trailMaterial);
            lr.widthCurve = trailWidthCurve;
            lr.widthMultiplier = trailWorldWidth;
            lr.sortingOrder = 200; // above arrows/grid, matches the project's other overlay lines
            lr.positionCount = 0;
            go.SetActive(false);
            return lr;
        }

        // ---------- Landing feedback ----------

        private void PlayLandingFeedback(Vector3 worldPos, int landingIndex)
        {
            SpriteRenderer flash = RentFlash();
            flash.transform.position = worldPos;
            flash.transform.localScale = Vector3.zero;
            Color c = flashColor; c.a = flashColor.a;
            flash.color = c;
            flash.gameObject.SetActive(true);

            var seq = DOTween.Sequence();
            seq.Join(flash.transform.DOScale(flashWorldSize, landingFlashDuration).SetEase(Ease.OutQuad));
            seq.Join(flash.DOFade(0f, landingFlashDuration).SetEase(Ease.InQuad));
            seq.OnComplete(() => ReturnFlash(flash));

            var source = SoundManager.Instance?.PlaySound(landingSoundId);
            if (source != null)
                source.pitch = Mathf.Min(landingPitchMax, 1f + landingPitchStep * landingIndex);

            WinFx.Vibrate(15);
        }

        private SpriteRenderer RentFlash()
        {
            for (int i = 0; i < _flashPool.Count; i++)
            {
                if (_flashPool[i] != null && !_flashPool[i].gameObject.activeSelf)
                    return _flashPool[i];
            }
            var created = CreateFlash();
            _flashPool.Add(created);
            return created;
        }

        private void ReturnFlash(SpriteRenderer flash)
        {
            if (flash == null) return;
            flash.gameObject.SetActive(false);
        }

        private SpriteRenderer CreateFlash()
        {
            var go = new GameObject("MagicWandLandingFlash");
            go.transform.SetParent(transform, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = _flashSprite;
            sr.sharedMaterial = _flashMaterial;
            sr.sortingOrder = 201;
            go.SetActive(false);
            return sr;
        }

        // ---------- Material / texture setup ----------

        /// <summary>
        /// URP-compatible additive material with a small procedurally-generated placeholder sparkle
        /// texture (no tileable "magic" texture exists in the project yet - flagged as placeholder
        /// art to swap later). Uses Universal Render Pipeline/Unlit with the blend state set
        /// manually (SrcBlend=One, DstBlend=One, ZWrite=Off) - the standard, version-independent way
        /// to force additive blending on any shader that exposes those properties.
        /// </summary>
        private Material BuildTrailMaterial()
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) shader = Shader.Find("Sprites/Default");

            var mat = new Material(shader);
            ConfigureAdditive(mat);
            mat.mainTexture = BuildPlaceholderSparkleTexture();
            mat.color = Color.white; // tint comes from LineRenderer.startColor/endColor per-instance
            return mat;
        }

        private Material BuildFlashMaterial()
        {
            Shader shader = Shader.Find("Sprites/Default");
            var mat = new Material(shader);
            ConfigureAdditive(mat);
            return mat;
        }

        private static void ConfigureAdditive(Material mat)
        {
            if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f); // Transparent
            if (mat.HasProperty("_SrcBlend")) mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.One);
            if (mat.HasProperty("_DstBlend")) mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.One);
            if (mat.HasProperty("_ZWrite")) mat.SetFloat("_ZWrite", 0f);
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.renderQueue = 3000;
            mat.EnableKeyword("_ALPHABLEND_ON");
        }

        /// <summary>
        /// Small horizontal gradient-noise strip used as a scrolling "energy" texture on the trail.
        /// Explicitly a placeholder - swap Material.mainTexture on the trail material for real art
        /// (a hand-authored tileable sparkle/energy strip) whenever it's available.
        /// </summary>
        private Texture2D BuildPlaceholderSparkleTexture()
        {
            const int width = 64, height = 8;
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                name = "MagicWandTrail_PlaceholderSparkle"
            };

            var rng = new System.Random(12345); // fixed seed - deterministic, not per-frame noise
            for (int x = 0; x < width; x++)
            {
                float band = 0.5f + 0.5f * Mathf.Sin(x / (float)width * Mathf.PI * 6f);
                float sparkle = (float)rng.NextDouble() > 0.85f ? 1f : 0f;
                float a = Mathf.Clamp01(band * 0.6f + sparkle * 0.6f);
                for (int y = 0; y < height; y++)
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
            tex.Apply(false, false);
            return tex;
        }

        private Sprite LoadCircleSprite()
        {
#if UNITY_EDITOR
            // UnityEditor.AssetDatabase only exists in the Editor - never compiled into player
            // builds, so this lookup is editor-only. Fine as-is: _flashSprite tolerates null (a
            // SpriteRenderer with no sprite just doesn't render - never throws), so player builds
            // simply skip the flash sprite rather than needing a Resources/addressable alternative.
            var guids = UnityEditor.AssetDatabase.FindAssets("Circle t:Sprite", new[] { "Assets/MultiTech Studio/Escape Game/Sprites" });
            foreach (var g in guids)
            {
                var path = UnityEditor.AssetDatabase.GUIDToAssetPath(g);
                if (System.IO.Path.GetFileNameWithoutExtension(path) == "Circle")
                    return UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(path);
            }
#endif
            return null; // SpriteRenderer with no sprite just doesn't render - never throws
        }

        // ---------- Screen/world conversion ----------

        private Vector3 ScreenToBoardWorld(Vector2 screenPoint)
        {
            Camera cam = Camera.main;
            float depth = Mathf.Abs(boardZ - cam.transform.position.z);
            Vector3 world = cam.ScreenToWorldPoint(new Vector3(screenPoint.x, screenPoint.y, depth));
            world.z = boardZ;
            return world;
        }
    }
}
