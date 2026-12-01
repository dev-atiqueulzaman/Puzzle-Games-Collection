using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickSimpleIntSave : BrickISaveObject
    {
        [SerializeField] int value;
        public virtual int Value
        {
            get => value; set
            {
                this.value = value;
            }
        }

        public virtual void Flush() { }
    }
}