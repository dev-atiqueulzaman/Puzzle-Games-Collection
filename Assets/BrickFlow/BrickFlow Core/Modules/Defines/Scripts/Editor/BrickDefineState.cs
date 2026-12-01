namespace BrickFlow
{
    [System.Serializable]
    public class BrickDefineState
    {
        public readonly string Define;
        public readonly bool State;

        public BrickDefineState(string define, bool state)
        {
            Define = define;
            State = state;
        }
    }
}