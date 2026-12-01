using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public class BrickLabelWidthAttribute : Attribute
    {
        private float width;
        public float Width => width;

        public BrickLabelWidthAttribute(float width)
        {
            this.width = width;
        }
    }
}
