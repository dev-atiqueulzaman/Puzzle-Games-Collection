using TMPro;
using UnityEngine;

namespace BrickFlow
{
    public abstract class BrickFloatingTextBaseBehavior : MonoBehaviour
    {
        [SerializeField] protected TMP_Text textRef;

        public SimpleCallback OnAnimationCompleted;

        public virtual void Activate(string text, float scaleMultiplier, Color color)
        {
            textRef.text = text;
            textRef.color = color;

            InvokeCompleteEvent();
        }

        protected void InvokeCompleteEvent()
        {
            OnAnimationCompleted?.Invoke();
        }
    }
}