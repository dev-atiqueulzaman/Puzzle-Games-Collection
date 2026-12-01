using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickCustomEasingFunction : BrickEase.IEasingFunction
    {
        [SerializeField] string name;
        public string Name => name;

        [SerializeField] AnimationCurve easingCurve;

        private float totalEasingTime;

        public BrickCustomEasingFunction(string name, AnimationCurve easingCurve)
        {
            this.name = name;
            this.easingCurve = easingCurve;

            Init();
        }

        public void Init()
        {
            totalEasingTime = easingCurve.keys[easingCurve.keys.Length - 1].time;
        }

        public float Interpolate(float p)
        {
            return easingCurve.Evaluate(p * totalEasingTime);
        }
    }
}