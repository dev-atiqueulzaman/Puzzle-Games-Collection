using UnityEngine;

namespace BrickFlow
{
    public abstract class BrickSDKBehavior : MonoBehaviour
    {
        public virtual void Init() { }

        public abstract void OnUserConsentReceived();
    }
}
