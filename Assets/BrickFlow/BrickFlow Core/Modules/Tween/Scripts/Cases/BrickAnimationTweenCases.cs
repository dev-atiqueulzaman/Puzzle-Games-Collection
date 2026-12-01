using UnityEngine;

namespace BrickFlow
{
    public static class BrickAnimationTweenCases
    {
        #region Extensions
        public static BrickTweenCase WaitForEnd(this Animation tweenObject, float delay = 0, bool unscaledTime = false, BrickUpdateMethod updateMethod = BrickUpdateMethod.Update)
        {
            return new Wait(tweenObject).SetDelay(delay).SetUnscaledMode(unscaledTime).SetUpdateMethod(updateMethod).StartTween();
        }

        public static BrickTweenCase DOLayerWeight(this Animator tweenObject, string layerName, float resultValue, float time, float delay = 0, bool unscaledTime = false, BrickUpdateMethod updateMethod = BrickUpdateMethod.Update)
        {
            return new AnimatorWeight(tweenObject, resultValue, tweenObject.GetLayerIndex(layerName)).SetDelay(delay).SetDuration(time).SetUnscaledMode(unscaledTime).SetUpdateMethod(updateMethod).StartTween();
        }

        public static BrickTweenCase DOLayerWeight(this Animator tweenObject, int layerID, float resultValue, float time, float delay = 0, bool unscaledTime = false, BrickUpdateMethod updateMethod = BrickUpdateMethod.Update)
        {
            return new AnimatorWeight(tweenObject, resultValue, layerID).SetDelay(delay).SetDuration(time).SetUnscaledMode(unscaledTime).SetUpdateMethod(updateMethod).StartTween();
        }
        #endregion

        public class Wait : BrickTweenCase
        {
            public Animation animation;

            public Wait(Animation animation)
            {
                this.animation = animation;

                duration = float.MaxValue;
            }

            public override void DefaultComplete()
            {

            }

            public override void Invoke(float deltaTime)
            {
                if (!animation.isPlaying)
                    Complete();
            }

            public override bool Validate()
            {
                return true;
            }
        }

        public class AnimatorWeight : BrickTweenCaseFunction<Animator, float>
        {
            private int layerID;

            public AnimatorWeight(Animator tweenObject, float resultValue, int layerID) : base(tweenObject, resultValue)
            {
                this.layerID = layerID;

                parentObject = tweenObject.gameObject;

                startValue = tweenObject.GetLayerWeight(layerID);
            }

            public override bool Validate()
            {
                return parentObject != null;
            }

            public override void DefaultComplete()
            {
                tweenObject.SetLayerWeight(layerID, resultValue);
            }

            public override void Invoke(float deltaTime)
            {
                tweenObject.SetLayerWeight(layerID, Mathf.LerpUnclamped(startValue, resultValue, Interpolate(state)));
            }
        }
    }
}
