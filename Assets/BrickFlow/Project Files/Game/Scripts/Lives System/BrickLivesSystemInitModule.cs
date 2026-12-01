using UnityEngine;

namespace BrickFlow
{
    [BrickRegisterModule("Lives System", core: false)]
    public class BrickLivesSystemInitModule : BrickInitModule
    {
        public override string ModuleName => "Lives System";

        [SerializeField] BrickLivesData livesData;

        public override void CreateComponent()
        {
            if (livesData == null)
            {
                Debug.LogError("BrickLivesData is not assigned in Project Init Settings", this);

                return;
            }

            BrickLivesSystem.Init(livesData);
        }
    }
}