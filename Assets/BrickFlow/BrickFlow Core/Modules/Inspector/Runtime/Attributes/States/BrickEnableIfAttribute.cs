using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public class BrickEnableIfAttribute : Attribute
    {
        public string ConditionName { get; private set; }

        public BrickEnableIfAttribute(string conditionName) 
        { 
            ConditionName = conditionName;
        }
    }
}
