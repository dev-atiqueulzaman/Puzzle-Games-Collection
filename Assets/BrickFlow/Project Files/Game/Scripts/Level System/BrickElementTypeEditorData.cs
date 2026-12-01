using UnityEngine;

namespace BrickFlow {

    [System.Serializable]
    public class BrickElementTypeEditorData
    {
        [SerializeField] private BrickElementType type;
        [SerializeField] private Color color;
        [SerializeField] private Texture2D texture;
    }
}
