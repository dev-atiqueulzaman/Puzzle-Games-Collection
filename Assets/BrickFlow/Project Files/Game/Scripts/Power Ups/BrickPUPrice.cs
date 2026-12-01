using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickPUPrice
    {
        [SerializeField] BrickPUType powerUpType;
        public BrickPUType PowerUpType => powerUpType;

        [SerializeField] int amount;
        public int Amount => amount;
    }
}
