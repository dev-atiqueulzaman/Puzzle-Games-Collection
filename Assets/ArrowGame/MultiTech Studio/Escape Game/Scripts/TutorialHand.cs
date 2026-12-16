using UnityEngine;

namespace MultiTechStudio.EscapeGame
{
    /// <summary>Keeps a tutorial hand on its target, wherever the layout puts that button.</summary>
    public class TutorialHand : MonoBehaviour
    {
        [SerializeField] private RectTransform target;
        [SerializeField] private Vector2 offset = new Vector2(60f, -70f);

        void LateUpdate()
        {
            if (target == null) return;
            transform.position = target.position + transform.parent.TransformVector(offset);
        }
    }
}
