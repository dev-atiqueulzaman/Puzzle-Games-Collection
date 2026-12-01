using UnityEngine;

namespace BrickFlow
{
    [BrickRegisterModule("Dev Panel")]
    public class BrickDevPanelInitModule : BrickInitModule
    {
        public override string ModuleName => "Dev Panel";

        [SerializeField] BrickDevPanelSettings settings;
        public BrickDevPanelSettings Settings => settings;

        public override void CreateComponent()
        {
            if (settings == null)
            {
                Debug.LogError("Dev Panel settings is not set!", this);

                return;
            }

            BrickDevPanelEnabler.LinkSettings(settings);
        }
    }
}
