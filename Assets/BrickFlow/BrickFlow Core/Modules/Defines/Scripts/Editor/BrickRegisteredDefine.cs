namespace BrickFlow
{
    public class BrickRegisteredDefine
    {
        public readonly string Define;
        public readonly string AssemblyType;
        public readonly string FilePath;

        public BrickRegisteredDefine(string define, string assemblyType, string filePath)
        {
            Define = define;
            AssemblyType = assemblyType;
            FilePath = filePath;
        }

        public BrickRegisteredDefine(BrickDefineAttribute defineAttribute)
        {
            Define = defineAttribute.Define;
            AssemblyType = defineAttribute.AssemblyType;
            FilePath = defineAttribute.FilePath;
        }
    }
}