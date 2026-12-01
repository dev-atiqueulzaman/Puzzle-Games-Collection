using UnityEngine;

namespace BrickFlow
{
    [CreateAssetMenu(fileName = "Lives Data", menuName = "Data/Lives")]
    public class BrickLivesData : ScriptableObject
    {
        [SerializeField] int maxLivesCount = 5;
        public int MaxLivesCount => maxLivesCount;

        [Tooltip("In seconds")]
        [SerializeField] int oneLifeRestorationDuration = 1200;
        public int OneLifeRestorationDuration => oneLifeRestorationDuration;

        [Header("BrickReward")]
        [SerializeField] Sprite rewardPreviewSprite;
        public Sprite RewardPreviewSprite => rewardPreviewSprite;

        [BrickFoldout("Custom reward","Customize BrickReward Prefabs", 1)]
        [SerializeField] GameObject rewardPreviewPrefab;
        public GameObject RewardPreviewPrefab => rewardPreviewPrefab;

        [BrickFoldout("Custom reward")]
        [SerializeField] GameObject rewardMaxLivesPreviewPrefab;
        public GameObject RewardMaxLivesPreviewPrefab => rewardMaxLivesPreviewPrefab;

        [BrickFoldout("Custom reward")]
        [SerializeField] GameObject rewardInfiniteModePreviewPrefab;
        public GameObject RewardInfiniteModePreviewPrefab => rewardInfiniteModePreviewPrefab;
    }
}