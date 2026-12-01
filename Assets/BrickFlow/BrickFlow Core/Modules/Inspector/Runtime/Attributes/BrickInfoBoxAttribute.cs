using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Method | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
    public class BrickInfoBoxAttribute : Attribute
    {
        public BrickInfoBoxAttribute(string text, BrickInfoBoxType type = BrickInfoBoxType.Normal)
        {
            Text = text;
            Type = type;
        }

        public string Text { get; private set; }
        public BrickInfoBoxType Type { get; private set; }
    }

    public enum BrickInfoBoxType
    {
        Normal,
        Warning,
        Error
    }
}
