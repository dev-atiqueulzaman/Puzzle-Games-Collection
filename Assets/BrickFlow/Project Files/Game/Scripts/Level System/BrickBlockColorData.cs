#pragma warning disable 0649

using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickBlockColorData
    {
        //[SerializeField] BrickBlockColor type;
        //public BrickBlockColor Type => type;

        //[SerializeField] Material material;
        //public Material Material => material;

        //[SerializeField] Texture blockTexture;
        //public Texture BlockTexture => blockTexture;

        //[SerializeField] Material gateMaterial;
        //public Material GateMaterial => gateMaterial;

        //[SerializeField] Color color;
        //public Color Color => color;

        [SerializeField] BrickBlockColor type;
        public BrickBlockColor Type => type;

        [SerializeField] Material material;
        public Material Material => material;

        [SerializeField] Color color;
        public Color Color => color;
    }
}
