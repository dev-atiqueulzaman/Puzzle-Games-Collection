using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickFloatingTextCase
    {
        [SerializeField] string name;
        public string Name => name;

        [SerializeField] BrickFloatingTextBaseBehavior floatingTextBehavior;
        public BrickFloatingTextBaseBehavior BrickFloatingTextBehavior => floatingTextBehavior;

        private BrickPool floatingTextPool;
        public BrickPool FloatingTextPool => floatingTextPool;

        public void Init()
        {
            floatingTextPool = new BrickPool(floatingTextBehavior.gameObject);
        }
    }
}