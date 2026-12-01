using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickLevelElementData
    {
        [SerializeField, BrickHide] BrickElementType type; // we hide it in editor to avoid unexpected behaviour
        public BrickElementType Type => type;

        [SerializeField, BrickHide] Vector2Int position;// we hide it in editor to avoid unexpected behaviour
        public Vector2Int Position => position;

        [Space]
        [SerializeField] BrickBlockType blockType;
        public BrickBlockType BrickBlockType => blockType;

        [SerializeField] BrickBlockColor blockColor;
        public BrickBlockColor BrickBlockColor => blockColor;

        [Header("Interactable Object")]
        [SerializeField, BrickShowIf("IsInteractableObject")] BrickInteractableObjectData interactableObjectData;
        public BrickInteractableObjectData BrickInteractableObjectData => interactableObjectData;

        [Header("Special Effects")]
        [SerializeField, BrickShowIf("IsBlock")] BrickBlockEffectData[] blockEffects;
        public BrickBlockEffectData[] BlockEffects => blockEffects;

        [SerializeField, BrickShowIf("IsGate")] BrickGateEffectData[] gateEffects;
        public BrickGateEffectData[] GateEffects => gateEffects;

        public void OnValidate()
        {
            blockEffects = blockEffects.OrderBy(x => BrickEditorEffectsHelper.GetSortingOrder(x.Type)).ToArray();
        }

        #region editor stuff

        public bool IsInteractableObject()
        {
            return type == BrickElementType.InteractableObject;
        }

        public bool IsBlock()
        {
            return type == BrickElementType.Block;
        }

        public bool IsGate()
        {
            return type == BrickElementType.Gate;
        }

        public bool IsBlockEffectVisible()
        {
            return (IsBlock() && (blockEffects.Length > 0));
        }

        public bool IsGateEffectVisible()
        {
            return (IsGate() && (gateEffects.Length > 0));
        }

        #endregion
    }
}
