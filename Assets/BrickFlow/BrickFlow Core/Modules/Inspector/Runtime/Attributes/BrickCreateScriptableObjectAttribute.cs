using System;
using UnityEngine;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public class BrickCreateScriptableObjectAttribute : PropertyAttribute
    {
        public BrickCreateScriptableObjectAttribute() { }
    }
}
