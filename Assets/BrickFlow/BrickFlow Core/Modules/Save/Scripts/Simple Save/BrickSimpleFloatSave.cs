using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    public class BrickSimpleFloatSave : BrickISaveObject
    {
        [SerializeField] float value;
        public float Value { get => value; set => this.value = value; }

        public virtual void Flush() { }
    }
}