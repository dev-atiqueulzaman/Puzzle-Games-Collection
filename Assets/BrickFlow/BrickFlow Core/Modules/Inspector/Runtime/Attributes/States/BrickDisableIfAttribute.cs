using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public class BrickDisableIfAttribute : Attribute
    {
        public string ConditionName { get; private set; }

        public BrickDisableIfAttribute(string conditionName)
        {
            ConditionName = conditionName;
        }
    }
}
