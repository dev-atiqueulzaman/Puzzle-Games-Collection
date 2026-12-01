using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickCurrencyData
    {
        [SerializeField] bool displayAlways = false;
        public bool DisplayAlways => displayAlways;

        public void Init(BrickCurrency currency)
        {

        }
    }
}