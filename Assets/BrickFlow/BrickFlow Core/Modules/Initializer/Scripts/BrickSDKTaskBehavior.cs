using UnityEngine;

namespace BrickFlow
{
    public abstract class BrickSDKTaskBehavior : MonoBehaviour
    {
        public abstract void Init(BrickSDKInitializer initializer);

        public BrickLoadingTask Task { get; protected set; }
    }
}
