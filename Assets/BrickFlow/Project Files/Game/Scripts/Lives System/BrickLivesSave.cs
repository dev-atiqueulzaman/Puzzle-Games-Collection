using System;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickLivesSave : BrickISaveObject
    {
        public int LivesCount = -1;
        public int MaxLivesCount = -1;

        public bool LifeLocked = false;
        public long NewLifeDateBinary;

        public bool InfiniteLives = false;
        public long InfiniteLivesDateBinary;

        [NonSerialized] BrickLivesStatus status;

        public void Init(BrickLivesStatus status)
        {
            this.status = status;
        }

        public void Flush()
        {
            if (status == null) return;

            LivesCount = status.LivesCount;

            InfiniteLives = status.InfiniteMode;
            InfiniteLivesDateBinary = status.InfiniteModeDate.ToBinary();

            if(status.NewLifeTimerEnabled)
            {
                NewLifeDateBinary = status.NewLifeDate.ToBinary();
            }
            else
            {
                NewLifeDateBinary = (DateTime.Now + BrickLivesSystem.OneLifeSpan).ToBinary();
            }
        }
    }
}