using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickSimpleLongSave : BrickISaveObject
    {
        [SerializeField] long value;
        public virtual long Value
        {
            get => value; set
            {
                this.value = value;
            }
        }

        public virtual void Flush() { }
    }
}