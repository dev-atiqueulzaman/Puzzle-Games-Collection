using System;
using UnityEngine;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public class BrickSkinPickerAttribute : PropertyAttribute
    {
        public Type DatabaseType { get; private set; }

        public BrickSkinPickerAttribute() { }

        public BrickSkinPickerAttribute(Type databaseType)
        {
            DatabaseType = databaseType;
        }
    }
}
