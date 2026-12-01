using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public class BrickCachedTargetAttribute : Attribute
    {
        public string TargetVariableName { get; private set; }

        public BrickCachedTargetAttribute(string targetVariableName)
        {
            TargetVariableName = targetVariableName;
        }
    }
}
