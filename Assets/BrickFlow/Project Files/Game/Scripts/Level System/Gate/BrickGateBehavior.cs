using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    public class BrickGateBehavior : MonoBehaviour
    {
        [SerializeField] MeshRenderer graphicsMeshRenderer;
        public MeshRenderer GraphicsMeshRenderer => graphicsMeshRenderer;

        [SerializeField] Transform arrowTransform;
        public Transform ArrowTransform => arrowTransform;

        private BrickBorderData data;
        public BrickBorderData Data => data;

        private List<BrickGateEffectBehavior> effects;
        public List<BrickGateEffectBehavior> Effects => effects;

        public BrickGateBehavior NextGate { get; private set; }
        public BrickGateBehavior PreviousGate { get; private set; }

        public void Init(BrickBorderData borderData)
        {
            data = borderData;

            var colorData = BrickLevelController.GetBlockColorData(borderData.BrickLevelElementData.BrickBlockColor);

            // create a new material for the gate
            Material mat = new Material(colorData.Material);

            //// override with gate-specific material if assigned
            //if (colorData.GateMaterial != null)
            //{
            //    mat = new Material(colorData.GateMaterial);
            //}

            //// ensure the texture is NOT applied for gates, so it uses the color
            //mat.mainTexture = null;

            graphicsMeshRenderer.material = mat;

            arrowTransform.localRotation = Quaternion.Euler(0, BrickGateDirection.DIRECTIONS[(int)borderData.BrickGateDirection].ArrowRotation, 0);

            effects = new List<BrickGateEffectBehavior>();
        }

        public void LinkGatesInClockwiseOrder(BrickGateBehavior nextGate, BrickGateBehavior previousGate)
        {
            NextGate = nextGate;
            PreviousGate = previousGate;
        }

        public bool CanGoThroughGate(BrickLevelBlockBehavior levelBlockBehavior)
        {
            if(!effects.IsNullOrEmpty())
            {
                foreach (BrickGateEffectBehavior effect in effects)
                {
                    if (!effect.IsActive) continue;

                    if (!effect.CanGoThroughGate(levelBlockBehavior))
                        return false;
                }
            }

            return data.BrickLevelElementData.BrickBlockColor == levelBlockBehavior.GetActiveBlockColor();
        }

        public void OnBlockEntered(BrickLevelBlockBehavior pickedBlock) 
        {
            if (!effects.IsNullOrEmpty())
            {
                foreach (BrickGateEffectBehavior effect in effects)
                {
                    if (!effect.IsActive) continue;

                    effect.OnBlockEntered(pickedBlock);
                }
            }
        }

        public void OnBlockDestructed(BrickLevelBlockBehavior destructedBlock)
        {
            if (!effects.IsNullOrEmpty())
            {
                foreach (BrickGateEffectBehavior effect in effects)
                {
                    if (!effect.IsActive) continue;

                    effect.OnBlockDestructed(destructedBlock);
                }
            }
        }

        #region Effect
        public bool HasEffect(BrickGateEffectType effectType)
        {
            if (effects.IsNullOrEmpty())
                return false;

            foreach (BrickGateEffectBehavior effect in effects)
            {
                if (!effect.IsActive) continue;

                if (effect.Type == effectType)
                    return true;
            }

            return false;
        }

        public BrickGateEffectBehavior GetEffect(BrickGateEffectType effectType)
        {
            if (effects.IsNullOrEmpty())
                return null;

            foreach (BrickGateEffectBehavior effect in effects)
            {
                if (!effect.IsActive) continue;

                if (effect.Type == effectType)
                    return effect;
            }

            return null;
        }

        public T GetEffect<T>(BrickGateEffectType effectType) where T : BrickGateEffectBehavior
        {
            if (effects.IsNullOrEmpty())
                return null;

            foreach (BrickGateEffectBehavior effect in effects)
            {
                if (!effect.IsActive) continue;

                if (effect.Type == effectType)
                    return effect as T;
            }

            return null;
        }

        public void ApplyEffect(BrickGateEffectBehavior effect)
        {
            int order = effects.Count;

            effects.Add(effect);

            effect.SetOrder(order);
            effect.OnCreated(this);
        }

        public void UnlinkEffect(BrickGateEffectBehavior effect)
        {
            effects.Remove(effect);
        }

        public void DisableEffects()
        {
            if (effects.IsNullOrEmpty())
                return;

            foreach (BrickGateEffectBehavior effect in effects)
            {
                if (effect.IsActive)
                    effect.OnDisabled(this);

                Destroy(effect.gameObject);
            }

            effects.Clear();
        }

        public void OnEffectDisabled(BrickGateEffectBehavior effect)
        {
            effect.OnDisabled(this);
        }

        public bool HasActiveEffect()
        {
            if (effects.IsNullOrEmpty())
                return false;

            foreach (BrickGateEffectBehavior effect in effects)
            {
                if (effect.IsActive)
                    return true;
            }

            return false;
        }
        #endregion
    }
}
