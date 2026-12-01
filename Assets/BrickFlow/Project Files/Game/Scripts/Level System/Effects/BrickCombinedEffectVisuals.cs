using UnityEngine;

namespace BrickFlow
{
    public class BrickCombinedEffectVisuals : MonoBehaviour
    {
        [SerializeField] MeshRenderer blockAMeshRenderer;
        [SerializeField] MeshRenderer blockBMeshRenderer;

        private BrickCombinedEffectBehavior.ConnectedBlocks connectedBlocks;

        public void Init(BrickCombinedEffectBehavior.ConnectedBlocks connectedBlocks)
        {
            this.connectedBlocks = connectedBlocks;

            blockAMeshRenderer.material = connectedBlocks.BlockA.ColorData.Material;
            blockBMeshRenderer.material = connectedBlocks.BlockB.ColorData.Material;
        }
    }
}
