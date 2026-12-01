using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true, Inherited = true)]
    public class BrickOnValueChangedAttribute : Attribute
    {
        public string CallbackName { get; private set; }

        public BrickOnValueChangedAttribute(string callbackName)
        {
            CallbackName = callbackName;
        }
    }
}