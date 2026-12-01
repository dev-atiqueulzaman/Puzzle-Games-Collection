#pragma warning disable 0649

using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickLevelSkinData : BrickAbstractSkinData
    {
        [SerializeField] BrickBlocksVisualsData blocksVisualsData;
        public BrickBlocksVisualsData BrickBlocksVisualsData => blocksVisualsData;
    }
}