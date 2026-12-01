using UnityEngine;

namespace BrickFlow
{
    [CreateAssetMenu(fileName = "Game Data", menuName = "Data/Game Data")]
    public class BrickGameData : ScriptableObject
    {
        [SerializeField] BrickLevelDatabase levelDatabase;
        public BrickLevelDatabase BrickLevelDatabase => levelDatabase;

        [SerializeField] int reviveExtraSeconds = 20;
        public int ReviveExtraSeconds => reviveExtraSeconds;

        [SerializeField] int reviveDuration = 4;
        public int ReviveDuration => reviveDuration;

        [SerializeField] BrickCurrencyAmount defaultReward = new BrickCurrencyAmount(BrickCurrencyType.Coins, 20);
        public BrickCurrencyAmount DefaultReward => defaultReward;

        public static BrickGameData Data { get; private set; }

        public void Init()
        {
            Data = this;
        }
    }
}
