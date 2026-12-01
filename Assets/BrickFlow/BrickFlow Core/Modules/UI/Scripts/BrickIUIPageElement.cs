namespace BrickFlow
{
    public interface BrickIUIPageElement
    {
        public void Init(BrickUIPage page);
        public void OnPageStateChanged(bool state);
    }
}