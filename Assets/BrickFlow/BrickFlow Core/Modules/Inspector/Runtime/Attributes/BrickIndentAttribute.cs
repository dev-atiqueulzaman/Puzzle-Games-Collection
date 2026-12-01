using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class BrickIndentAttribute : Attribute
    {
        public float Space { get; private set; }

        public BrickIndentAttribute(float space = 24) 
        { 
            Space = space;
        }
    }
}
