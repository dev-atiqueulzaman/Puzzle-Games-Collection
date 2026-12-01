#pragma warning disable 0649

using UnityEngine;

namespace BrickFlow
{
    [BrickRegisterModule("BrickTween", core: true, order: 800)]
    public class BrickTweenInitModule : BrickInitModule
    {
        public override string ModuleName => "BrickTween";

        [SerializeField] BrickCustomEasingFunction[] customEasingFunctions;

        [Space]
        [SerializeField] int tweensUpdateCount = 300;
        [SerializeField] int tweensFixedUpdateCount = 30;
        [SerializeField] int tweensLateUpdateCount = 0;

        [Space]
        [SerializeField] bool verboseLogging;

        public override void CreateComponent()
        {
            Tween tween = BrickInitializer.GameObject.AddComponent<Tween>();
            tween.Init(tweensUpdateCount, tweensFixedUpdateCount, tweensLateUpdateCount, verboseLogging);

            BrickEase.Init(customEasingFunctions);
        }
    }
}
