using UnityEngine;

namespace BrickFlow
{
    public static class BrickMaterialTweenCases
    {
        #region Extensions
        /// <summary>
        /// Change color of material
        /// </summary>
        public static BrickTweenCase DOColor(this Material tweenObject, int colorID, Color resultValue, float time, float delay = 0, bool unscaledTime = false, BrickUpdateMethod updateMethod = BrickUpdateMethod.Update)
        {
            return new MaterialColor(colorID, tweenObject, resultValue).SetDelay(delay).SetDuration(time).SetUnscaledMode(unscaledTime).SetUpdateMethod(updateMethod).StartTween();
        }

        /// <summary>
        /// Change float of material
        /// </summary>
        public static BrickTweenCase DoFloat(this Material material, int floatId, float resultValue, float time, float delay = 0, bool unscaledTime = false, BrickUpdateMethod updateMethod = BrickUpdateMethod.Update)
        {
            return new MaterialFloat(floatId, material, resultValue).SetDelay(delay).SetDuration(time).SetUnscaledMode(unscaledTime).SetUpdateMethod(updateMethod).StartTween();
        }
        #endregion

        public class MaterialColor : BrickTweenCaseFunction<Material, Color>
        {
            private int colorID;

            public MaterialColor(int colorID, Material tweenObject, Color resultValue) : base(tweenObject, resultValue)
            {
                this.colorID = colorID;

                startValue = tweenObject.GetColor(colorID);
            }

            public override bool Validate()
            {
                return true;
            }

            public override void DefaultComplete()
            {
                tweenObject.SetColor(colorID, resultValue);
            }

            public override void Invoke(float deltaTime)
            {
                tweenObject.SetColor(colorID, Color.LerpUnclamped(startValue, resultValue, Interpolate(State)));
            }
        }

        public class MaterialFloat : BrickTweenCaseFunction<Material, float>
        {
            private int floatID;

            public MaterialFloat(int floatID, Material tweenObject, float resultValue) : base(tweenObject, resultValue)
            {
                this.floatID = floatID;

                startValue = tweenObject.GetFloat(floatID);
            }

            public override bool Validate()
            {
                return true;
            }

            public override void DefaultComplete()
            {
                tweenObject.SetFloat(floatID, resultValue);
            }

            public override void Invoke(float deltaTime)
            {
                tweenObject.SetFloat(floatID, startValue + (resultValue - startValue) * Interpolate(State));
            }
        }
    }
}
