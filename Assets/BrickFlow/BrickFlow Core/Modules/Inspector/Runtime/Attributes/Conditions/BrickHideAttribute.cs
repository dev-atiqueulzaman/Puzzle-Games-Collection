using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class BrickHideAttribute : BrickConditionAttribute
    {
        public BrickHideAttribute()
        {

        }
    }
}