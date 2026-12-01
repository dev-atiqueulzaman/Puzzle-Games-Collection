using UnityEngine;

namespace BrickFlow
{
    public class BrickStartPointHandles : MonoBehaviour
    {
        [Header("Disk")]
        public Color diskColor;
        public float diskRadius;

        [Header("Text")]
        public Vector3 textPositionOffset;
        public Color textColor;
        public bool displayText;
        [BrickInfoBox("If \"useTextVariable\" is false then name of gameobject will be displayed.", BrickInfoBoxType.Normal)]
        public bool useTextVariable;
        public string text;
        public float thickness;
    }
}