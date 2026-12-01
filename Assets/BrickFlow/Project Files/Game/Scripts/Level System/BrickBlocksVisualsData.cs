#pragma warning disable 0649

using UnityEngine;

namespace BrickFlow
{
    [CreateAssetMenu(fileName = "Blocks Visuals Data", menuName = "Data/Level/Blocks Visuals Data")]
    public class BrickBlocksVisualsData : ScriptableObject
    {
        [SerializeField] BrickBlockData[] blocks;
        public BrickBlockData[] Blocks => blocks;

        [SerializeField] BrickBlockColorData[] colors;
        public BrickBlockColorData[] Colors => colors;

        public void Init()
        {
            for (int i = 0; i < blocks.Length; i++)
            {
                blocks[i].Init();
            }
        }

        public BrickBlockData GetBlockData(BrickBlockType blockType)
        {
            for (int i = 0; i < blocks.Length; i++)
            {
                if (blocks[i].Type == blockType)
                    return blocks[i];
            }

            Debug.LogError($"Block data for {blockType} not found.");

            return null;
        }

        public BrickBlockColorData GetColorData(BrickBlockColor type)
        {
            for (int i = 0; i < colors.Length; i++)
            {
                if (colors[i].Type == type)
                    return colors[i];
            }

            Debug.LogError($"Block color data for {type} not found.");

            return null;
        }
    }
}
