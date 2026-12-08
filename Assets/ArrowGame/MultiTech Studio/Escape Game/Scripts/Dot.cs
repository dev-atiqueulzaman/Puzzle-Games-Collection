using UnityEngine;
using UnityEngine.Serialization;


namespace MultiTechStudio.EscapeGame
{
    /// <summary>
    /// Represents a single grid point that can be occupied by an arrow line.
    /// </summary>
    public class Dot : MonoBehaviour
    {
        public Vector2Int G;

        // Occupancy is purely a runtime relationship (which arrow currently sits here), never
        // hand-authored in a prefab/scene, but FormerlySerializedAs costs nothing and removes any
        // doubt about the old public "occupant" field's serialized data surviving this rename.
        [FormerlySerializedAs("occupant")] [SerializeField] private ArrowLine _occupant;

        /// <summary>
        /// Fired whenever ANY Dot's occupant actually changes (claimed or released), regardless of
        /// cause - a normal step, an exit, an Eraser removal, or a level reset. Static/centralized so
        /// every existing `dot.occupant = x` call site across the codebase (ArrowLine, GridManager,
        /// the editor painter/solver tools) keeps working unmodified while still feeding this single
        /// signal - see ArrowLine's Wrong-Move auto-resolve sweep, the one current subscriber.
        /// </summary>
        public static event System.Action OnAnyOccupancyChanged;

        public ArrowLine occupant
        {
            get => _occupant;
            set
            {
                if (_occupant == value) return;
                _occupant = value;
                OnAnyOccupancyChanged?.Invoke();
            }
        }

        public bool IsFree => occupant == null;

        public void HideDot()
        {
            if (TryGetComponent(out SpriteRenderer spriteRenderer))
            {
                spriteRenderer.enabled = false;
            }
        }
        public void ShowDot()
        {
            if (TryGetComponent(out SpriteRenderer spriteRenderer))
            {
                spriteRenderer.enabled = true;
            }
        }
    }
}
