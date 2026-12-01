using UnityEngine;

namespace BrickFlow
{
    [CreateAssetMenu(fileName = "Power Ups Database", menuName = "Data/Power Ups/Database")]
    public class BrickPUDatabase : ScriptableObject
    {
        [SerializeField] BrickPUSettings[] powerUps;
        public BrickPUSettings[] PowerUps => powerUps;
    }
}
