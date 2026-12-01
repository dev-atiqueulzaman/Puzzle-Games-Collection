using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickSimpleBoolSave : BrickISaveObject
    {
        [SerializeField] bool value;
        public virtual bool Value
        {
            get => value;
            set => this.value = value;
        }

        public virtual void Flush() { }
    }
}