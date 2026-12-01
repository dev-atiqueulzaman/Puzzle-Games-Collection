using UnityEngine;

namespace BrickFlow
{
    public static class BrickParticleTweenCases
    {
        #region Extensions
        public static BrickTweenCase WaitForEnd(this ParticleSystem tweenObject, float delay = 0, bool unscaledTime = false, BrickUpdateMethod tweenType = BrickUpdateMethod.Update)
        {
            return new Wait(tweenObject).SetDelay(delay).SetUnscaledMode(unscaledTime).SetUpdateMethod(tweenType).StartTween();
        }
        #endregion

        public class Wait : BrickTweenCase
        {
            public ParticleSystem particleSystem;

            public Wait(ParticleSystem particleSystem)
            {
                this.particleSystem = particleSystem;

                duration = float.MaxValue;
            }

            public override void DefaultComplete()
            {

            }

            public override void Invoke(float deltaTime)
            {
                if (!particleSystem.IsAlive())
                    Complete();
            }

            public override bool Validate()
            {
                return particleSystem != null;
            }
        }
    }
}