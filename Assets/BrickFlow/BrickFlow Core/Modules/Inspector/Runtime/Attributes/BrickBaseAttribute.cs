using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public abstract class BrickBaseAttribute : Attribute
    {
        public Type TargetAttributeType { get; private set; }

        public BrickBaseAttribute(Type targetAttributeType)
        {
            TargetAttributeType = targetAttributeType;
        }
    }
}
