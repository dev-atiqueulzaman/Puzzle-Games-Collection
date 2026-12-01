using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class BrickOrderAttribute : Attribute
    {
        public int Order { get; private set; }

        public BrickOrderAttribute(int order)
        {
            Order = order;
        }
    }
}
