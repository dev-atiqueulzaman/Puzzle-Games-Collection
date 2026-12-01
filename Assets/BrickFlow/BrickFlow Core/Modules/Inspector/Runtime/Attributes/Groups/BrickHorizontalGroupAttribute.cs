using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class BrickHorizontalGroupAttribute : BrickGroupAttribute
    {
        public BrickHorizontalGroupAttribute(string id, int order = 0) : base(id, "", order)
        {
        }
    }
}
