using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class BrickBoxGroupAttribute : BrickGroupAttribute
    {
        public BrickBoxGroupAttribute(string id, string label = "", int order = 0) : base(id, label, order)
        {
        }
    }
}
