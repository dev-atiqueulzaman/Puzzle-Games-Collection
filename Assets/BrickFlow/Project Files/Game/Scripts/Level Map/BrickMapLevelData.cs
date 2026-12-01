using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickMapLevelData
    {
        [SerializeField] BrickLevelType levelType;
        public BrickLevelType BrickLevelType => levelType;

        [SerializeField] GameObject prefab;
        public GameObject Prefab => prefab;

        [SerializeField] string lable;
        public string Lable => lable;

        [Space]
        [SerializeField] Sprite icon;
        public Sprite Icon => icon;

        [SerializeField] float iconScale = 1.0f;
        public float IconScale => iconScale;

        [SerializeField] Color iconColor = Color.white;
        public Color IconColor => iconColor;

        [SerializeField] Color textColor = Color.white;
        public Color TextColor => textColor;

        private BrickPool pool;
        public BrickPool BrickPool => pool;

        public void Init()
        {
            pool = new BrickPool(prefab, $"map_{levelType}");
        }

        public void Destroy()
        {
            BrickPoolManager.DestroyPool(pool);
        }
    }
}