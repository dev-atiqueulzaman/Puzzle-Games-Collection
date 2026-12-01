using System;
using UnityEngine;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class BrickLineSpacerAttribute : PropertyAttribute
    {
        public string title;
        public int height;

        public BrickLineSpacerAttribute(string title = "", int height = 18)
        {
            this.title = title;
            this.height = height;
        }
    }
}
