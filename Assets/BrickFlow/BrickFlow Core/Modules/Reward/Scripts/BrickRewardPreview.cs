using UnityEngine;

namespace BrickFlow
{
    public class BrickRewardPreview : BrickIRewardPreview
    {
        private Sprite icon;
        public Sprite Icon => icon;

        private string text;
        public string Text => text;

        private int sortingOrder;
        public int SortingOrder => sortingOrder;

        private GameObject customPrefab;
        public GameObject CustomPrefab => customPrefab;

        public BrickRewardPreview(Sprite icon, string text, int sortingOrder = 0, GameObject customPrefab = null)
        {
            this.icon = icon;
            this.text = text;
            this.sortingOrder = sortingOrder;
            this.customPrefab = customPrefab;
        }

        public GameObject GetCustomUIPrefab() => customPrefab;
    }
}
