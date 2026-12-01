#pragma warning disable 0649

using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    public class BrickLevelBlockBehavior : MonoBehaviour, BrickIClickableObject
    {
        protected BrickBlockData blockData;
        public BrickBlockData BrickBlockData => blockData;

        protected BrickBlockColorData colorData;
        public BrickBlockColorData ColorData => colorData;

        [SerializeField] BrickLevelFigure figure;
        public BrickLevelFigure Figure => figure;

        [SerializeField] MeshRenderer meshRenderer;
        public MeshRenderer MeshRenderer => meshRenderer;

        public Vector2Int MatrixPosition => new Vector2Int(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.z));

        private Vector3 figurePivotOffset;
        public Vector3 FigurePivotOffset => figurePivotOffset;

        private List<BrickBlockEffectBehavior> effects;
        public List<BrickBlockEffectBehavior> Effects => effects;

        private BrickTweenCase shakeTweenCase;

        private bool isCollected;
        public bool IsCollected => isCollected;

        public event SimpleCallback BlockCollected;

        public void Init(BrickBlockData blockData)
        {
            this.blockData = blockData;

            figurePivotOffset = new Vector3(figure.PivotPoint.x, 0, figure.PivotPoint.y);

            isCollected = false;

            effects = new List<BrickBlockEffectBehavior>();
        }

        //public void SetColor(BrickBlockColorData colorData)
        //{
        //    this.colorData = colorData;

        //    // create a new instance of material so each block can have its own texture
        //    Material mat = new Material(colorData.Material);

        //    // apply the texture if it exists
        //    if (colorData.BlockTexture != null)
        //    {
        //        mat.mainTexture = colorData.BlockTexture;
        //    }

        //    // assign this material to the block
        //    meshRenderer.material = mat;
        //    mat.color = Color.white;
        //}

        
        public void SetColor(BrickBlockColorData colorData)
        {
            this.colorData = colorData;

            if (colorData == null || colorData.Material == null)
                return;

            // Directly assign material (Gate-like behavior)
            meshRenderer.material = colorData.Material;
        }

        private void OnDestroy()
        {
            shakeTweenCase.KillActive();
        }

        public void OnClickBlocked()
        {
            shakeTweenCase.KillActive();
            shakeTweenCase = transform.DOShake(0.05f, 0.15f);
        }

        public void OnObjectClicked()
        {
            BrickLevelController.OnObjectPicked(this);
        }

        public bool CanBeClicked()
        {
            foreach (BrickBlockEffectBehavior effect in effects)
            {
                if (!effect.IsActive) continue;

                if (!effect.IsClickable())
                    return false;
            }

            return true;
        }

        public List<BrickLevelBlockBehavior> GetLinkedBlocks()
        {
            List<BrickLevelBlockBehavior> linked = new List<BrickLevelBlockBehavior>();
            foreach (BrickBlockEffectBehavior effect in effects)
            {
                if (!effect.IsActive) continue;

                foreach (BrickLevelBlockBehavior block in effect.GetLinkedBlocks())
                    linked.Add(block);
            }

            return linked;
        }

        public bool MoveMultiplyObjects()
        {
            foreach (BrickBlockEffectBehavior effect in effects)
            {
                if (!effect.IsActive) continue;

                if (effect.MoveMultiplyObjects())
                    return true;
            }
            return false;
        }

        public bool CanGoThroughGate(BrickGateBehavior gateBehavior)
        {
            foreach (BrickBlockEffectBehavior effect in effects)
            {
                if (!effect.IsActive) continue;

                if (!effect.CanGoThroughGate(gateBehavior))
                    return false;
            }

            return gateBehavior.Data.BrickLevelElementData.BrickBlockColor == GetActiveBlockColor();
        }

        public void OnBlockEnteredGate(BrickLevelBlockBehavior levelBlockBehavior, BrickGateBehavior gateBehavior)
        {
            foreach (BrickBlockEffectBehavior effect in effects)
            {
                if (!effect.IsActive) continue;

                effect.OnBlockEnteredGate(levelBlockBehavior, gateBehavior);
            }
        }

        public void OnBlockDestructed(BrickLevelBlockBehavior levelBlockBehavior)
        {
            foreach (BrickBlockEffectBehavior effect in effects)
            {
                if (!effect.IsActive) continue;

                effect.OnBlockDestructed(levelBlockBehavior);
            }
        }

        public void OnBlockCollected()
        {
            if (isCollected) return;

            isCollected = true;
            BlockCollected?.Invoke();

            foreach (BrickBlockEffectBehavior effect in effects)
            {
                if (!effect.IsActive) continue;

                effect.OnBlockCollected();
            }

            BrickLevelRepresentation levelRepresentation = BrickLevelController.BrickLevelRepresentation;
            List<BrickLevelBlockBehavior> levelBlocks = levelRepresentation.ActiveBlocks;
            foreach(BrickLevelBlockBehavior block in levelBlocks)
            {
                List<BrickBlockEffectBehavior> blockEffects = block.Effects;
                foreach (BrickBlockEffectBehavior effect in blockEffects)
                {
                    if (!effect.IsActive) continue;

                    effect.OnBlockCollectedGlobal(this);
                }
            }

            List<BrickGateBehavior> levelGates = levelRepresentation.BrickEnvironmentSpawner.Gates;
            foreach(BrickGateBehavior gate in levelGates)
            {
                List<BrickGateEffectBehavior> gateEffects = gate.Effects; 
                foreach (BrickGateEffectBehavior effect in gateEffects)
                {
                    if (!effect.IsActive) continue;

                    effect.OnBlockCollectedGlobal(this);
                }
            }
        }

        public void OnBlockSplit(List<BrickLevelBlockBehavior> newBlocks)
        {
            if (newBlocks.Count == 0)
            {
                OnBlockCollected();

                return;
            }

            isCollected = true;
            BlockCollected?.Invoke();

            List<BrickBlockEffectData> reapplicableEffects = new List<BrickBlockEffectData>();
            List<BrickBlockEffectData> totalActiveEffects = new List<BrickBlockEffectData>();
            foreach (BrickBlockEffectBehavior effect in effects)
            {
                effect.OnBlockSplit();

                if (!effect.IsActive) continue;

                BrickBlockEffectData effectData = effect.GetCurrentEffectData();

                totalActiveEffects.Add(effectData);

                if (!effect.CanBeReapplied()) continue;

                reapplicableEffects.Add(effectData);
            }


            BrickLevelBlockBehavior randomBlock = newBlocks.GetRandomItem();
            foreach (BrickLevelBlockBehavior block in newBlocks)
            {
                List<BrickBlockEffectData> blockEffects = reapplicableEffects;
                if (block == randomBlock)
                    blockEffects = totalActiveEffects;

                foreach(BrickBlockEffectData effect in blockEffects)
                {
                    BrickLevelBlockEffectData effectData = BrickLevelController.GetEffectData(effect.Type);

                    effectData.Behavior.ApplyEffect(block, effect);
                }
            }
        }

        public bool OnGateEntered(BrickGateBehavior gateBehavior, BrickGateDirection gateDirection)
        {
            if (!gateBehavior.CanGoThroughGate(this))
                return false;

            foreach (BrickBlockEffectBehavior effect in effects)
            {
                if (!effect.IsActive) continue;

                if (!effect.OnGateEntered(gateBehavior, gateDirection))
                    return false;
            }

            return true;
        }

        public BrickBlockColor GetActiveBlockColor()
        {
            foreach (BrickBlockEffectBehavior effect in effects)
            {
                if (!effect.IsActive) continue;

                BrickBlockColor overrideColor = effect.GetOverridedBlockColor();
                if (overrideColor != colorData.Type)
                    return overrideColor;
            }

            return colorData.Type;
        }

        public Vector2Int[] GetOccupiedCells()
        {
            Vector2Int[] occupiedCells = new Vector2Int[figure.ActivePoints];

            Vector2Int size = figure.Size;
            Vector2Int currentPosition = MatrixPosition;

            int tempIndex = 0;
            for (int y = 0; y < size.y; y++)
            {
                for (int x = 0; x < size.x; x++)
                {
                    int index = x + y * size.x;

                    if (figure.Points[index].IsFilled)
                    {
                        occupiedCells[tempIndex] = new Vector2Int(currentPosition.x + x, currentPosition.y + y);

                        tempIndex++;
                    }
                }
            }

            return occupiedCells;
        }

        public Vector2Int GetRandomOccupiedCell()
        {
            int pointIndex = Random.Range(0, figure.ActivePoints);

            Vector2Int size = figure.Size;
            int tempIndex = 0;

            for (int y = 0; y < size.y; y++)
            {
                for (int x = 0; x < size.x; x++)
                {
                    int index = x + y * size.x;

                    if (figure.Points[index].IsFilled)
                    {
                        if (tempIndex == pointIndex)
                            return new Vector2Int(x, y);

                        tempIndex++;
                    }
                }
            }

            return new Vector2Int(0, 0);
        }

        #region Effect
        public bool HasEffect(BrickBlockEffectType effectType)
        {
            if (effects.IsNullOrEmpty())
                return false;

            foreach (BrickBlockEffectBehavior effect in effects)
            {
                if (!effect.IsActive) continue;

                if (effect.Type == effectType)
                    return true;
            }

            return false;
        }

        public BrickBlockEffectBehavior GetEffect(BrickBlockEffectType effectType)
        {
            if (effects.IsNullOrEmpty())
                return null;

            foreach (BrickBlockEffectBehavior effect in effects)
            {
                if (!effect.IsActive) continue;

                if (effect.Type == effectType)
                    return effect;
            }

            return null;
        }

        public T GetEffect<T>(BrickBlockEffectType effectType) where T : BrickBlockEffectBehavior
        {
            if (effects.IsNullOrEmpty())
                return null;

            foreach (BrickBlockEffectBehavior effect in effects)
            {
                if (!effect.IsActive) continue;

                if (effect.Type == effectType)
                    return effect as T;
            }

            return null;
        }

        public void ApplyEffect(BrickBlockEffectBehavior effect)
        {
            int effectsCount = effects.Count;

            effects.Add(effect);

            effect.SetOrder(effectsCount);
            effect.OnCreated(this);

            for(int i = 0; i < effectsCount; i++)
            {
                effects[i].OnNewEffectAddedToBlock(effect);
            }
        }

        public void DisableEffects()
        {
            if (effects.IsNullOrEmpty())
                return;

            foreach (BrickBlockEffectBehavior effect in effects)
            {
                if(effect.IsActive)
                    effect.OnDisabled(this);

                Destroy(effect.gameObject);
            }

            effects.Clear();
        }

        public void OnEffectDisabled(BrickBlockEffectBehavior effect)
        {
            effect.OnDisabled(this);
        }

        public bool HasActiveEffect()
        {
            if (effects.IsNullOrEmpty())
                return false;

            foreach (BrickBlockEffectBehavior effect in effects)
            {
                if (effect.IsActive)
                    return true;
            }

            return false;
        }
        #endregion

        private void OnDrawGizmos()
        {
            if (figure == null)
                return;

            var size = figure.Size;

            for (int x = 0; x < size.x; x++)
            {
                for (int y = 0; y < size.y; y++)
                {
                    int index = x + y * size.x;

                    if (!figure.Points.IsNullOrEmpty() && figure.Points.IsInRange(index) && figure.Points[index].IsFilled)
                    {
                        Gizmos.color = Color.red;
                        Gizmos.DrawWireCube(transform.position + new Vector3(x, 0.5f, y), Vector3.one);
                    }
                }
            }
        }
    }
}
