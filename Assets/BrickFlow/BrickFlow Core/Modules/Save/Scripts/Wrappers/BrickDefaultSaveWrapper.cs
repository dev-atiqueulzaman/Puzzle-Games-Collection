namespace BrickFlow
{
    public sealed class BrickDefaultSaveWrapper : BrickBaseSaveWrapper
    {
        public override BrickGlobalSave Load(string fileName)
        {
            return BrickSerializer.Deserialize<BrickGlobalSave>(fileName, logIfFileNotExists: false);
        }

        public override void Save(BrickGlobalSave globalSave, string fileName)
        {
            BrickSerializer.Serialize(globalSave, fileName);
        }

        public override void Delete(string fileName)
        {
            BrickSerializer.DeleteFileAtPDP(fileName);
        }

        public override bool UseThreads()
        {
            return true;
        }
    }
}
