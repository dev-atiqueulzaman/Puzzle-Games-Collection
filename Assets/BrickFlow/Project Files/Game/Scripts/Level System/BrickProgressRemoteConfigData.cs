namespace BrickFlow
{
    [System.Serializable]
    public class BrickProgressRemoteConfigData : BrickRemoteConfigData
    {
        public override string Key => "progress";

        public int skipMenuUntilLevel = 15;
    }
}
