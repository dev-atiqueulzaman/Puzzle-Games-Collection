using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BrickFlow
{
    public class BrickLevelRepresentation
    {
        public BrickLevelData BrickLevelData { get; private set; }
        public Vector2Int Size => BrickLevelData.Size;

        public Transform LevelTransform { get; private set; }
        public BrickEnvironmentData BrickEnvironmentData { get; private set; }
        public BrickEnvironmentSpawner BrickEnvironmentSpawner { get; private set; }

        public BrickLevelElementData[,] LevelMatrix { get; private set; }
        public List<BrickLevelBlockBehavior> ActiveBlocks { get; private set; }
        public List<BrickInteractableObjectBehavior> InteractableObjects { get; private set; }

        public bool AllBlocksCleared => ActiveBlocks.Count == 0;

        public Bounds LevelBounds => BrickEnvironmentSpawner.GetBounds();

        public BrickLevelRepresentation(BrickLevelData level, BrickEnvironmentData environmentData)
        {
            BrickEnvironmentData = environmentData;
            BrickLevelData = level;

            GameObject levelObject = new GameObject("[LEVEL]");
            LevelTransform = levelObject.transform;

            Vector2Int levelSize = Size;
            BrickLevelElementData[] levelElements = level.LevelElements;

            LevelMatrix = new BrickLevelElementData[levelSize.x, levelSize.y];

            BrickLevelElementData element;

            for (int i = 0; i < levelElements.Length; i++)
            {
                element = levelElements[i];

                LevelMatrix[element.Position.x, element.Position.y] = element;
            }

            BrickEnvironmentSpawner = new BrickEnvironmentSpawner(this);
        }

        public void SpawnEnvironment()
        {
            BrickEnvironmentSpawner.SpawnBorders(BrickLevelData.LevelElements);
        }

        public void SpawnInteractiveObjects()
        {
            InteractableObjects = new List<BrickInteractableObjectBehavior>();

            BrickLevelElementData[] levelElements = BrickLevelData.LevelElements;
            for(int i = 0; i < levelElements.Length; i++)
            {
                if (levelElements[i].Type == BrickElementType.InteractableObject)
                {
                    BrickInteractableObjectType interactableObjectType = levelElements[i].BrickInteractableObjectData.Type;
                    if(interactableObjectType != BrickInteractableObjectType.None)
                    {
                        BrickLevelInteractableObjectData interactableObjectData = BrickLevelController.GetInteractableObject(interactableObjectType);
                        if (interactableObjectData != null)
                        {
                            GameObject interactableObject = Object.Instantiate(interactableObjectData.Prefab, LevelTransform);

                            interactableObject.transform.position = new Vector3(levelElements[i].Position.x, 0, levelElements[i].Position.y);

                            BrickInteractableObjectBehavior interactableObjectBehavior = interactableObject.GetComponent<BrickInteractableObjectBehavior>();
                            interactableObjectBehavior.Init(levelElements[i].BrickInteractableObjectData, levelElements[i].Position);

                            InteractableObjects.Add(interactableObjectBehavior);
                        }
                    }
                }
            }
        }

        public BrickLevelBlockBehavior SpawnBlock(Vector2Int position, BrickBlockType blockType, BrickBlockColor blockColor, IEnumerable<BrickBlockEffectData> effects)
        {
            BrickBlockData blockData = BrickLevelController.GetBlockData(blockType);
            if (blockData != null)
            {
                GameObject blockPrefab = blockData.Prefab;

                GameObject block = Object.Instantiate(blockPrefab, LevelTransform);

                BrickLevelBlockBehavior blockBehavior = block.GetComponent<BrickLevelBlockBehavior>();
                Vector2Int pivotPoint = blockBehavior.Figure.PivotPoint;

                int x = position.x - pivotPoint.x;
                int y = position.y - pivotPoint.y;

                block.transform.position = new Vector3(x, 0, y);

                blockBehavior.Init(blockData);

                BrickBlockColorData colorData = BrickLevelController.GetBlockColorData(blockColor);

                blockBehavior.SetColor(colorData);

                if (effects != null)
                {
                    foreach (BrickBlockEffectData effect in effects)
                    {
                        BrickBlockEffectType effectType = effect.Type;
                        if (effectType != BrickBlockEffectType.None)
                        {
                            BrickLevelBlockEffectData effectData = BrickLevelController.GetEffectData(effectType);

                            effectData.Behavior.ApplyEffect(blockBehavior, effect);
                        }
                    }
                }

                ActiveBlocks.Add(blockBehavior);

                return blockBehavior;
            }

            return null;
        }

        public void SpawnBlocks()
        {
            ActiveBlocks = new List<BrickLevelBlockBehavior>();

            BrickLevelElementData[] levelElements = BrickLevelData.LevelElements;
            for (int i = 0; i < levelElements.Length; i++)
            {
                BrickLevelElementData levelElement = levelElements[i];
                if (levelElement.Type == BrickElementType.Block)
                {
                    SpawnBlock(levelElement.Position, levelElement.BrickBlockType, levelElement.BrickBlockColor, levelElement.BlockEffects);
                }
            }

            CombineBlocks();
        }

        public void CombineBlocks()
        {
            IEnumerable<List<BrickLevelBlockBehavior>> combinedBlocks = ActiveBlocks.Where(block => block.HasEffect(BrickBlockEffectType.Combines)).GroupBy(block => block.GetEffect(BrickBlockEffectType.Combines).EffectData.combineGroupID).Select(group => group.ToList());
            foreach (List<BrickLevelBlockBehavior> blockGroup in combinedBlocks)
            {
                BrickCombinedEffectBehavior.CombineBlocks(blockGroup);
            }
        }

        public void OnBlockDestructed(BrickLevelBlockBehavior block)
        {
            ActiveBlocks.Remove(block);
        }

        public void DrawGizmos()
        {
            if (BrickEnvironmentSpawner == null) return;

            var levelBounds = BrickEnvironmentSpawner.GetBounds();

            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(levelBounds.center, levelBounds.size);
        }
    }
}
