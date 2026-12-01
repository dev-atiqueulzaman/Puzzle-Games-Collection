using UnityEngine;

namespace BrickFlow
{
    public interface BrickIClickableObject
    {
        public void OnObjectClicked();
        public bool CanBeClicked();
        public void OnClickBlocked();
    }
}
