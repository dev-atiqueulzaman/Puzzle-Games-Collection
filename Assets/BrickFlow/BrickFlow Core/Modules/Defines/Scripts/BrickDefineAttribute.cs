using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class BrickDefineAttribute : Attribute
    {
        public string Define { get; private set; }
        public string AssemblyType { get; private set; }
        public string FilePath { get; private set; }

        public BrickDefineAttribute(string define, string assemblyType = "", string filePath = "")
        {
            Define = define;

            AssemblyType = assemblyType;
            FilePath = filePath;
        }
    }
}
