using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public class BrickHideScriptFieldAttribute : Attribute { }
}
