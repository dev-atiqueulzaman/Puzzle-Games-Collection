using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickBlockEffectData
    {
#if UNITY_EDITOR
        // Mapping from type to the serialized field names we should draw
        public static readonly Dictionary<BrickBlockEffectType, string[]> FIELDS = new Dictionary<BrickBlockEffectType, string[]>
        {
            { BrickBlockEffectType.FixedDirection, new[] { "horizontalDirection" } },
            { BrickBlockEffectType.Layered,        new[] { "layeredBlockColor" } },
            { BrickBlockEffectType.Bomb,           new[] { "bombDuration" } },
            { BrickBlockEffectType.Ice,            new[] { "iceTurnsAmount" } },
            { BrickBlockEffectType.Chain,          new[] { "keysAmount" } },
            { BrickBlockEffectType.Ropes,          new[] { "ropesColors" } },
            { BrickBlockEffectType.Scissors,       new[] { "scissorsColor" } },
            { BrickBlockEffectType.Combines,       new[] { "combineGroupID" } },
        };
#endif

        [SerializeField] BrickBlockEffectType type;
        public BrickBlockEffectType Type => type;

        public bool horizontalDirection;
        public BrickBlockColor layeredBlockColor;
        public int bombDuration;
        public int iceTurnsAmount;
        public int keysAmount;
        public BrickBlockColor[] ropesColors;
        public BrickBlockColor scissorsColor;
        public int combineGroupID = 0;

        public BrickBlockEffectData(BrickBlockEffectData blockEffectData)
        {
            type = blockEffectData.type;
            horizontalDirection = blockEffectData.horizontalDirection;
            layeredBlockColor = blockEffectData.layeredBlockColor;
            bombDuration = blockEffectData.bombDuration;
            iceTurnsAmount = blockEffectData.iceTurnsAmount;
            keysAmount = blockEffectData.keysAmount;
            ropesColors = blockEffectData.ropesColors;
            scissorsColor = blockEffectData.scissorsColor;
            combineGroupID = blockEffectData.combineGroupID;
        }
    }
}
