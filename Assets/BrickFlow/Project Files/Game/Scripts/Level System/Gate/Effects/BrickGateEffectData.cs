using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickGateEffectData
    {
#if UNITY_EDITOR
        // Mapping from type to the serialized field names we should draw
        public static readonly Dictionary<BrickGateEffectType, string[]> FIELDS = new Dictionary<BrickGateEffectType, string[]>
        {
            { BrickGateEffectType.Chains,        new[] { "keysAmount" } },
            { BrickGateEffectType.Doors,         new[] { "isOpened" } },
            { BrickGateEffectType.Ice,           new[] { "iceTurnsAmount" } },
        };
#endif

        [SerializeField] BrickGateEffectType type;
        public BrickGateEffectType Type => type;

        [SerializeField] bool isOpened;
        public bool IsOpened => isOpened;

        [SerializeField] int keysAmount;
        public int KeysAmount => keysAmount;

        [SerializeField] int iceTurnsAmount;
        public int IceTurnsAmount => iceTurnsAmount;

        [SerializeField] bool jumpClockwise = true;
        public bool JumpClockwise => jumpClockwise;
    }
}