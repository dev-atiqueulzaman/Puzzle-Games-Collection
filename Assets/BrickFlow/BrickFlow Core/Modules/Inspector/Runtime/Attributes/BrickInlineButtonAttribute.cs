using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = true, Inherited = true)]
    public class BrickInlineButtonAttribute : Attribute
    {
        public string Title { get; private set; }
        public string MethodName { get; private set; }

        public BrickInlineButtonAttribute(string title, string methodName)
        {
            Title = title;
            MethodName = methodName;
        }
    }
}
