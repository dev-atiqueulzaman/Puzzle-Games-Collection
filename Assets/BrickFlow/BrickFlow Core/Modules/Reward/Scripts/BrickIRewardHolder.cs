namespace BrickFlow
{
    public interface BrickIRewardHolder
    {
        bool IsDirty { get; }
        void MarkAsDirty();
    }
}