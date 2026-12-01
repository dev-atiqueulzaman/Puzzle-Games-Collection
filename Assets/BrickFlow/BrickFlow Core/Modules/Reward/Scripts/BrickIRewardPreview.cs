using UnityEngine;

namespace BrickFlow
{
    public interface BrickIRewardPreview
    {
        public Sprite Icon { get; }
        public string Text { get; }

        public int SortingOrder { get; }

        GameObject GetCustomUIPrefab();
    }
}
