using System;

namespace BrickFlow
{

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class BrickLevelEditorSetting : Attribute
    {
        public BrickLevelEditorSetting()
        {

        }
    }
}
