using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public class BrickLabelAttribute : Attribute
    {
        private string label;
        public string Label => label;

        public BrickLabelAttribute(string label)
        {
            this.label = label;
        }
    }
}
