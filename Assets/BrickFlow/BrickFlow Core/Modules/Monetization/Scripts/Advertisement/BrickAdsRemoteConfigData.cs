namespace BrickFlow
{
    [System.Serializable]
    public class BrickAdsRemoteConfigData : BrickRemoteConfigData
    {
        public override string Key => "ads";

        public int minLevel = 3;
        public int intDelay = 30;
        public int intSDelay = 40;
        public int intFSDelay = 40;

        public bool useBanner = true;
    }
}
