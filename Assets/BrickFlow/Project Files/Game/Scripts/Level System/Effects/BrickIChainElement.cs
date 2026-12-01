using UnityEngine;

namespace BrickFlow
{
    public interface BrickIChainElement
    {
        public int KeysLeft { get; }
        public Transform Transform { get; }
        public BrickChainVisualsBehavior BrickChainVisualsBehavior { get; }

        void OnKeyLinked();
        void OnKeyReached();
    }
}
