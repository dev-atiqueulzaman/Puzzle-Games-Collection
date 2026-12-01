using UnityEngine;

namespace BrickFlow
{
    public class BrickInteractableObjectBehavior : MonoBehaviour
    {
        protected Vector2Int position;
        public Vector2Int Position => position;

        protected BrickInteractableObjectData data;
        public BrickInteractableObjectData Data => data;

        public void Init(BrickInteractableObjectData data, Vector2Int position)
        {
            this.position = position;
            this.data = data;

            OnCreated();
        }

        public virtual void OnCreated() { }

        public virtual void OnBlockPicked(BrickLevelBlockBehavior levelBlockBehavior) { }
        public virtual void OnBlockReleased(BrickLevelBlockBehavior levelBlockBehavior) { }

        public virtual bool IsMovable(BrickLevelBlockBehavior levelBlockBehavior) => false;
    }
}
