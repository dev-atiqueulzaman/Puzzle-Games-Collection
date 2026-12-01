using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickSimpleStringSave : BrickISaveObject
    {
        [SerializeField] string value;
        public virtual string Value
        {
            get => value;
            set => this.value = value;
        }

        public virtual void Flush() { }
    }
}