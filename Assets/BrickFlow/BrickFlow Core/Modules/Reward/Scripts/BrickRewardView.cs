using System;

namespace BrickFlow
{
    [Serializable]
    public abstract class BrickRewardView
    {
        protected BrickReward reward;
        public BrickReward BrickReward => reward;

        protected BrickIRewardHolder holder;

        public void Init(BrickReward reward, BrickIRewardHolder holder)
        {
            this.reward = reward;
            this.holder = holder;

            OnInitialized();
        }

        protected abstract void OnInitialized();

        public virtual void OnPurchased() { }
        public virtual void OnDestroy() { }

        public virtual void Fill(BrickReward reward) { }

        public void MarkAsDirty()
        {
            holder?.MarkAsDirty();
        }
    }
}
