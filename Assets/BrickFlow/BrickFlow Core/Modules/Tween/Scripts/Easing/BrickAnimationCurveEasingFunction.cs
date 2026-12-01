using UnityEngine;

namespace BrickFlow
{
    public class BrickAnimationCurveEasingFunction : BrickEase.IEasingFunction
    {
        private AnimationCurve easingCurve;
        private float totalEasingTime;

        public BrickAnimationCurveEasingFunction(AnimationCurve easingCurve)
        {
            this.easingCurve = easingCurve;

            totalEasingTime = easingCurve.keys[easingCurve.keys.Length - 1].time;
        }

        public float Interpolate(float p)
        {
            return easingCurve.Evaluate(p * totalEasingTime);
        }
    }
}