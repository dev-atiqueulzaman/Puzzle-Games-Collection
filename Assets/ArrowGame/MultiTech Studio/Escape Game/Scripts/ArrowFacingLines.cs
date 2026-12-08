using System.Collections.Generic;
using UnityEngine;


namespace MultiTechStudio.EscapeGame
{
    public class ArrowFacingLines : MonoBehaviour
    {
        [Header("Visuals")]
        [SerializeField] private Color lineColor = new Color(0.05f, 0.45f, 0.85f, 0.5f); // blue-ish
        private float lineWidth = 0.2f;
        [Tooltip("Fallback stripe half-length (world units) used only when no GridManager is present in the scene.")]
        private float fallbackLineLength = 6f;
        [SerializeField] private Transform linesParent;         // optional parent for created lines

        // Prefabless: we'll create LineRenderers at runtime
        List<LineRenderer> activeLines = new List<LineRenderer>();

        public void ShowFacingLines(Vector3 headWorldPos, Vector2Int rawFacingDir)
        {
            ClearFacingLines();
            if (rawFacingDir == Vector2Int.zero) return;

            // Snap to dominant cardinal axis (in case of diagonal)
            Vector2Int dir = SnapToCardinal(rawFacingDir);
            if (dir == Vector2Int.zero) return;

            bool facingAlongX = Mathf.Abs(dir.x) == 1; // true => moving along X (left/right)

            Vector3 start, end;
            var grid = GridManager.I;
            if (grid != null)
            {
                // Clip the stripe to the grid's actual world extent so it never spills past the
                // board/screen, instead of a fixed length picked without regard to grid size.
                Vector3 minWorld = grid.GridToWorld(new Vector2Int(0, 0));
                Vector3 maxWorld = grid.GridToWorld(new Vector2Int(grid.width - 1, grid.height - 1));
                float pad = grid.spacing * 0.5f;

                if (facingAlongX)
                {
                    start = new Vector3(minWorld.x - pad, headWorldPos.y, headWorldPos.z);
                    end = new Vector3(maxWorld.x + pad, headWorldPos.y, headWorldPos.z);
                }
                else
                {
                    start = new Vector3(headWorldPos.x, minWorld.y - pad, headWorldPos.z);
                    end = new Vector3(headWorldPos.x, maxWorld.y + pad, headWorldPos.z);
                }
            }
            else
            {
                float halfLen = fallbackLineLength * 0.5f;
                if (facingAlongX)
                {
                    start = new Vector3(headWorldPos.x - halfLen, headWorldPos.y, headWorldPos.z);
                    end = new Vector3(headWorldPos.x + halfLen, headWorldPos.y, headWorldPos.z);
                }
                else
                {
                    start = new Vector3(headWorldPos.x, headWorldPos.y - halfLen, headWorldPos.z);
                    end = new Vector3(headWorldPos.x, headWorldPos.y + halfLen, headWorldPos.z);
                }
            }

            var lr = CreateLineRenderer("FacingLine");
            lr.positionCount = 2;
            lr.SetPosition(0, start);
            lr.SetPosition(1, end);
            activeLines.Add(lr);
        }

        Vector2Int SnapToCardinal(Vector2Int v)
        {
            if (v == Vector2Int.zero) return Vector2Int.zero;
            if (Mathf.Abs(v.x) >= Mathf.Abs(v.y))
                return new Vector2Int(Mathf.Sign(v.x) == 0 ? 0 : (v.x > 0 ? 1 : -1), 0);
            else
                return new Vector2Int(0, Mathf.Sign(v.y) == 0 ? 0 : (v.y > 0 ? 1 : -1));
        }
        /// <summary> Remove lines </summary>
        public void ClearFacingLines()
        {
            foreach (var lr in activeLines)
            {
                if (lr != null) Destroy(lr.gameObject);
            }
            activeLines.Clear();
        }

        // Create a minimal runtime LineRenderer with a small material.
        LineRenderer CreateLineRenderer(string name)
        {
            GameObject go = new GameObject(name);
            if (linesParent != null) go.transform.SetParent(linesParent, true);
            else go.transform.SetParent(this.transform, true);

            var lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = true;
            lr.numCornerVertices = 2;
            lr.numCapVertices = 4;
            lr.material = new Material(Shader.Find("Sprites/Default")); // simple shader that supports color
            lr.startColor = lr.endColor = lineColor;
            lr.startWidth = lr.endWidth = lineWidth;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lr.receiveShadows = false;
            lr.sortingOrder = 54;
            // Optional: smoothness / rounded caps
            lr.alignment = LineAlignment.View;
            return lr;
        }

        // Auto-clear when object disabled/destroyed
        void OnDisable() => ClearFacingLines();
        void OnDestroy() => ClearFacingLines();
    }
}
