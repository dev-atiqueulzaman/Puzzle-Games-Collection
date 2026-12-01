using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class BrickBoxFoldoutAttribute : BrickBaseFoldoutGroupAttribute
    {
        public BrickBoxFoldoutAttribute(string id, string label = "", int order = 0, bool defaultState = true) : base(id, label, order, defaultState)
        {

        }
    }
}
