using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public class BrickShowIfAttribute : BrickConditionAttribute
    {
        public string ConditionName { get; private set; }

        public BrickShowIfAttribute(string conditionName)
        {
            ConditionName = conditionName;
        }
    }
}