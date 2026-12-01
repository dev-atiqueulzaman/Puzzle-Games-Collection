using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    public class BrickSelectedBlock : MonoBehaviour
    {
        private static BrickSelectedBlock instance;
        public static BrickSelectedBlock Instance { get => instance; }

        [BrickUnpackNested]
        public BrickLevelElementData data; // this should be public for [BrickUnpackNested] to work
        public BrickLevelElementData Data { get => data; set => data = value; }

        public BrickSelectedBlock()
        {
            instance = this;
        }
    }
}
