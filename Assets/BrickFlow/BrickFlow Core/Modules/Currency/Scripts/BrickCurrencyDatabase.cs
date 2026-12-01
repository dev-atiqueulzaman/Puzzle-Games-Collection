using UnityEngine;

namespace BrickFlow
{
    [CreateAssetMenu(fileName = "BrickCurrency Database", menuName = "Data/BrickCurrency/Database")]
    public class BrickCurrencyDatabase : ScriptableObject
    {
        [SerializeField] BrickCurrency[] currencies;
        public BrickCurrency[] Currencies => currencies;
    }
}