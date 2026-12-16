using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace MultiTechStudio.EscapeGame
{
    /// <summary>
    /// Full-screen dim overlay with a soft circular "hole" cut around a target UI element, drawn
    /// behind a tutorial's existing hand/pointer graphic to focus attention on it. Procedurally
    /// generates its own gradient texture at runtime (no dedicated spotlight-mask art exists in this
    /// project), so it needs no new art assets and stays purely additive to the existing tutorial
    /// GameObjects. Rebuilds automatically whenever it is enabled, since the tutorial GameObjects it
    /// lives alongside are only ever SetActive(true/false) by TutorialManager - never resized.
    ///
    /// Also acts as a raycast blocker: while a tutorial is showing, only the highlighted target
    /// button should be tappable - everything else (other buttons, the grid, arrows) must be
    /// unreachable so the player follows the tutorial. ICanvasRaycastFilter is Unity's own mechanism
    /// for a "blocker with a hole": the visual gradient hole (radius/edgeSoftness, cosmetic) is
    /// intentionally separate from this functional hole (target's exact rect), since the visual hole
    /// is just a soft glow while the functional one must exactly match the button's real tap area.
    /// </summary>
    [RequireComponent(typeof(RawImage))]
    public class TutorialSpotlight : MonoBehaviour, ICanvasRaycastFilter
    {
        [Tooltip("UI element to cut the bright hole around. Leave empty for a hole centered on this overlay's own rect (e.g. a tutorial step that highlights the play area rather than one specific button).")]
        [SerializeField] private RectTransform target;
        [SerializeField] private float holeRadius = 130f;
        [SerializeField] private float edgeSoftness = 70f;
        [SerializeField] private Color dimColor = new Color(0f, 0f, 0f, 0.75f);
        [Tooltip("Texture is generated at (rect size / downsample) and stretched back up - the soft gradient hides the reduced resolution while keeping the generation cost small.")]
        [SerializeField, Min(1)] private int downsample = 4;

        private RawImage image;
        private Texture2D texture;

        void OnEnable()
        {
            Rebuild();
        }

        void OnDestroy()
        {
            if (texture != null) Destroy(texture);
        }

        /// <summary>
        /// Unity calls this for every raycast that would otherwise hit this overlay. Returning true
        /// means "this overlay legitimately blocks the tap here"; returning false makes the overlay
        /// transparent to the raycast at that point, letting it fall through to the target button
        /// underneath. No target (e.g. the Eraser step that asks the player to tap any arrow, not one
        /// fixed button) means there's nothing valid to carve a functional hole around, so nothing is
        /// blocked at all in that case.
        /// </summary>
        public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
        {
            if (target == null) return false;
            return !RectTransformUtility.RectangleContainsScreenPoint(target, screenPoint, eventCamera);
        }

        private void Rebuild()
        {
            if (image == null) image = GetComponent<RawImage>();
            image.raycastTarget = target != null; // blocks everywhere except the target's rect (see IsRaycastLocationValid); no target = nothing to protect, so don't block at all
            var rect = (RectTransform)transform;
            float width = rect.rect.width;
            float height = rect.rect.height;
            if (width <= 0f || height <= 0f) return;

            Vector2 holeCenter = new Vector2(width * 0.5f, height * 0.5f);
            if (target != null)
            {
                Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(null, target.position);
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, screenPoint, null, out var local))
                    holeCenter = local + new Vector2(width * rect.pivot.x, height * rect.pivot.y);
            }

            int texW = Mathf.Max(8, Mathf.RoundToInt(width / downsample));
            int texH = Mathf.Max(8, Mathf.RoundToInt(height / downsample));
            float scale = texW / Mathf.Max(1f, width);

            if (texture == null || texture.width != texW || texture.height != texH)
            {
                if (texture != null) Destroy(texture);
                texture = new Texture2D(texW, texH, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            }

            Vector2 centerTex = holeCenter * scale;
            float radiusTex = holeRadius * scale;
            float softTex = Mathf.Max(1f, edgeSoftness * scale);

            var pixels = new Color32[texW * texH];
            for (int y = 0; y < texH; y++)
            {
                for (int x = 0; x < texW; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), centerTex);
                    float t = Mathf.Clamp01((dist - radiusTex) / softTex);
                    var c = dimColor;
                    c.a *= t;
                    pixels[y * texW + x] = c;
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false);

            image.texture = texture;
            image.color = Color.white;
        }
    }
}
