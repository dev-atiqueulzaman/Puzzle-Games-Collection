using UnityEngine;

namespace BrickFlow
{
    [BrickRegisterModule("BrickHaptic")]
    public class BrickHapticInitModule : BrickInitModule
    {
        [SerializeField] bool verboseLogging = false;

        public override string ModuleName => "BrickHaptic";

        public override void CreateComponent()
        {
            if (verboseLogging)
                BrickHaptic.EnableVerboseLogging();

            BrickHaptic.Init();
        }
    }
}
