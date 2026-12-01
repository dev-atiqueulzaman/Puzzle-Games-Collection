using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public abstract class BrickBaseFoldoutGroupAttribute : BrickGroupAttribute
    {
        public bool DefaultState { get; private set; } = true;

        public BrickBaseFoldoutGroupAttribute(string id, string label = "", int order = 0, bool defaultState = true) : base(id, label, order)
        {
            DefaultState = defaultState;
        }
    }
}
