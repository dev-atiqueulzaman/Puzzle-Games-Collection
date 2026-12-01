namespace BrickFlow
{
    [System.Serializable]
    public class BrickLevelRemoteConfigData : BrickRemoteConfigData
    {
        public override string Key => "level1";
        public override bool PrettyPrint => false;

        public int duration = -1;

        public string hash;
    }
}

