using UnityEngine;

namespace BrickFlow
{
    [BrickRegisterModule("Game Settings")]
    public class BrickGameInitModule : BrickInitModule
    {
        public override string ModuleName => "Game Settings";

        [SerializeField] BrickGameData gameData;

        public override void CreateComponent()
        {
            gameData.Init();
        }
    }
}