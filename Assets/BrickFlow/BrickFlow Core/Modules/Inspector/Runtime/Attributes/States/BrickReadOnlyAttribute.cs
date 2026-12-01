using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public class BrickReadOnlyAttribute : Attribute
    {
        public BrickReadOnlyAttribute() { }
    }
}
