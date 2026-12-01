using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class BrickHideIfAttribute : BrickConditionAttribute
    {
        public string ConditionName { get; private set; }

        public BrickHideIfAttribute(string conditionName)
        {
            ConditionName = conditionName;
        }
    }
}