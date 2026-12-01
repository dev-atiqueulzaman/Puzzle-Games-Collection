using UnityEngine;

namespace BrickFlow
{
    [BrickRegisterModule("Currencies", false)]
    public class BrickCurrencyInitModule : BrickInitModule
    {
        public override string ModuleName => "Currencies";

        [SerializeField] BrickCurrencyDatabase currenciesDatabase;
        public BrickCurrencyDatabase Database => currenciesDatabase;

        public override void CreateComponent()
        {
            BrickCurrencyController.Init(currenciesDatabase);
        }
    }
}
