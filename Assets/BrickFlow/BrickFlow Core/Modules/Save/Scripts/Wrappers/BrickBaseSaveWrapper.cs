namespace BrickFlow
{
    public abstract class BrickBaseSaveWrapper
    {
        public static readonly BrickBaseSaveWrapper ActiveWrapper =
//#if UNITY_EDITOR
            new BrickDefaultSaveWrapper();
//#elif UNITY_WEBGL
//            new BrickWebGLSaveWrapper();
//#else
            //new BrickDefaultSaveWrapper();
//#endif

        public abstract BrickGlobalSave Load(string fileName);
        public abstract void Save(BrickGlobalSave globalSave, string fileName);
        public abstract void Delete(string fileName);

        public virtual bool UseThreads() { return false; }
    }
}
