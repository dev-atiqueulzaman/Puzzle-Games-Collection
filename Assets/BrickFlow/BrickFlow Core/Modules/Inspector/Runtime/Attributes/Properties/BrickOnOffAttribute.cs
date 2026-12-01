using System;
using UnityEngine;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class BrickOnOffAttribute : PropertyAttribute
    {
        public bool IsWide { get; private set; }

        public BrickOnOffAttribute(bool isWide = false) 
        { 
            IsWide = isWide;
        }
    }
}
