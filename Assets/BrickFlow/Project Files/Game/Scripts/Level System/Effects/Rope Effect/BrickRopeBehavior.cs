using UnityEngine;

namespace BrickFlow
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class BrickRopeBehavior : MonoBehaviour
    {
        [BrickOnValueChanged("OnRopeTypeChanged")]
        [SerializeField] BrickRopeType ropeType;
        public BrickRopeType BrickRopeType => ropeType;

        [SerializeField] ParticleSystem cutParticleSystem;

        [Space]
        [SerializeField] VisualData[] visualDatas;

        private BrickRopeEffectBehavior ropeEffectBehavior;

        private VisualData visualData;
        private BrickBlockColorData colorData;

        private MeshFilter meshFilter;
        private MeshRenderer meshRenderer;

        private bool isCut;
        public bool IsCut => isCut;

        public BrickBlockColor RopeColor => colorData.Type;

        public void Init(BrickRopeEffectBehavior ropeEffectBehavior, BrickRopeEffectBehavior.RopeTransform transformData, BrickBlockColor color)
        {
            this.ropeEffectBehavior = ropeEffectBehavior;

            meshFilter = GetComponent<MeshFilter>();
            meshRenderer = GetComponent<MeshRenderer>();

            visualData = GetVisualData(transformData.BrickRopeType);
            colorData = BrickLevelController.GetBlockColorData(color);

            transform.localPosition = transformData.Position;
            transform.localEulerAngles = transformData.Rotation;
            transform.localScale = transformData.Scale;

            meshFilter.mesh = visualData.Mesh;
            meshRenderer.material = colorData.Material;

            ParticleSystem.MainModule mainParticle = cutParticleSystem.main;
            mainParticle.startColor = colorData.Material.color;
        }

        public void OnRopeLinked()
        {
            if (isCut) return;

            isCut = true;
        }

        public void OnRopeCut()
        {
            cutParticleSystem.Play();

            meshFilter.mesh = visualData.CutMesh;

            ropeEffectBehavior.OnRopeCut(this);
        }

        public void OnRopeTypeChanged()
        {
            VisualData visualData = GetVisualData(ropeType);
            if (visualData != null)
            {
                MeshFilter meshFilter = GetComponent<MeshFilter>();
                meshFilter.mesh = visualData.Mesh;
            }
        }

        private VisualData GetVisualData(BrickRopeType ropeType)
        {
            for (int i = 0; i < visualDatas.Length; i++)
            {
                if (visualDatas[i].BrickRopeType == ropeType)
                {
                    return visualDatas[i];
                }
            }

            Debug.LogError($"Rope visuals data not found for element type: {ropeType} in {gameObject.name}.", gameObject);

            return visualDatas[0];
        }

        [System.Serializable]
        public class VisualData
        {
            [SerializeField] BrickRopeType ropeType;
            public BrickRopeType BrickRopeType => ropeType;

            [SerializeField] Mesh mesh;
            public Mesh Mesh => mesh;

            [SerializeField] Mesh cutMesh;
            public Mesh CutMesh => cutMesh;
        }
    }
}
