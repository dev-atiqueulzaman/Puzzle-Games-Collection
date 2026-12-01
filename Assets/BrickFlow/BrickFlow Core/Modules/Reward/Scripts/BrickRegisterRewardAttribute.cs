using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public sealed class BrickRegisterRewardAttribute : Attribute
    {
        public Type ViewType { get; }

        public BrickRegisterRewardAttribute(Type viewType)
        {
            ViewType = viewType;
        }
    }
}
