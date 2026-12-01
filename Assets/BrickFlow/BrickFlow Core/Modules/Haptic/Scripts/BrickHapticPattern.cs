namespace BrickFlow
{
    [System.Serializable]
    public class BrickHapticPattern
    {
        public string ID;
        public BrickHapticEvent[] Pattern;

        public BrickHapticPattern(string id, BrickHapticEvent[] pattern)
        {
            ID = id;
            Pattern = pattern;
        }
    }
}
