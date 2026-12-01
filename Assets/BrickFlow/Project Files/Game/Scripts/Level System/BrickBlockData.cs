#pragma warning disable 0649

using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickBlockData
    {
        [SerializeField] BrickBlockType type;
        public BrickBlockType Type => type;

        [SerializeField] GameObject prefab;
        public GameObject Prefab => prefab;

        public BrickLevelBlockBehavior BlockBehavior { get; private set; }
        public BrickLevelFigure Figure { get; private set; }

        public void Init()
        {
            if(prefab == null)
            {
                Debug.LogError($"Prefab for block type {type} is not assigned.");

                return;
            }

            BrickLevelBlockBehavior levelBlockBehavior = prefab.GetComponent<BrickLevelBlockBehavior>();
            if(levelBlockBehavior == null)
            {
                Debug.LogError($"Prefab for block type {type} does not have BrickLevelBlockBehavior component.");
                
                return;
            }

            BlockBehavior = levelBlockBehavior;
            Figure = levelBlockBehavior.Figure;
        }
    }
}
