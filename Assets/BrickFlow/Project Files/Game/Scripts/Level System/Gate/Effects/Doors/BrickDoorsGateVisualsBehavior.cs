using UnityEngine;

namespace BrickFlow
{
    public abstract class BrickDoorsGateVisualsBehavior : MonoBehaviour
    {
        protected BrickDoorsGateEffectBehavior doorsGateEffect;
        protected int doorsSize;

        public virtual void Init(BrickDoorsGateEffectBehavior doorsGateEffect, int doorsSize)
        {
            this.doorsGateEffect = doorsGateEffect;
            this.doorsSize = doorsSize;
        }

        public abstract void Open();
        public abstract void Close();

        public virtual void Unload() { }
    }
}