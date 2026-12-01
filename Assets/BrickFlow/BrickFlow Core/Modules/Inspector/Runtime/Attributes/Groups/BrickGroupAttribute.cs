using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class BrickGroupAttribute : Attribute
    {
        public string ID { get; private set; }
        public string Label { get; private set; }
        public int Order { get; private set; }

        public BrickGroupAttribute(string id, string label = "", int order = 0)
        {
            ID = id;
            Label = label;
            Order = order;
        }

        public override int GetHashCode()
        {
            return ID.GetHashCode();
        }
    }
}