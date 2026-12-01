using UnityEngine;

namespace BrickFlow
{
    public class BrickBlockEffect : MonoBehaviour
    {
        private static BrickBlockEffect instance;
        public static BrickBlockEffect Instance { get => instance; }

        //[BrickUnpackNested]
        public BrickBlockEffectData[] data; // this should be public for [BrickUnpackNested] to work
        public BrickBlockEffectData[] Data { get => data; set => data = value; }

        public BrickBlockEffect()
        {
            instance = this;
        }
    }
}
