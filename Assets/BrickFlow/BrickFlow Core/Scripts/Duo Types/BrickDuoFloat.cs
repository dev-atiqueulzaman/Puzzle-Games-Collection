using UnityEngine;
using System.Runtime.CompilerServices;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickDuoFloat
    {
        public float firstValue;
        public float secondValue;

        public float this[int i] => i == 0 ? firstValue : secondValue;

        public BrickDuoFloat(float firstValue, float secondValue)
        {
            this.firstValue = firstValue;
            this.secondValue = secondValue;
        }
        public BrickDuoFloat(float value)
        {
            this.firstValue = value;
            this.secondValue = value;
        }

        public static BrickDuoFloat One => new BrickDuoFloat(1);
        public static BrickDuoFloat Zero => new BrickDuoFloat(0);
        public static BrickDuoFloat ZeroOne => new BrickDuoFloat(0, 1);
        public static BrickDuoFloat OneZero => new BrickDuoFloat(1, 0);
        public static BrickDuoFloat MinusOneOne => new BrickDuoFloat(-1, 1);

        public static BrickDuoFloat operator -(BrickDuoFloat value) => new BrickDuoFloat(-value.x, -value.y);

        public float Random()
        {
            return UnityEngine.Random.Range(firstValue, secondValue);
        }

        public float Lerp(float t)
        {
            return Mathf.Lerp(firstValue, secondValue, t);
        }

        public static BrickDuoFloat Lerp(BrickDuoFloat a, BrickDuoFloat b, float t)
        {
            return a + (b - a) * Mathf.Clamp01(t);
        }

        public float Clamp(float value)
        {
            return Mathf.Clamp(value, firstValue, secondValue);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Remap(float value, BrickDuoFloat inMinMax, BrickDuoFloat outMinMax)
        {
            return outMinMax.firstValue + (value - inMinMax.firstValue) * (outMinMax.secondValue - outMinMax.firstValue) / (inMinMax.secondValue - inMinMax.firstValue);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static BrickDuoFloat Remap(BrickDuoFloat value, BrickDuoFloat inMin, BrickDuoFloat inMax, BrickDuoFloat outMin, BrickDuoFloat outMax)
        {
            return new BrickDuoFloat(
                Remap(value.x, new BrickDuoFloat(inMin.x, inMax.x), new BrickDuoFloat(outMin.x, outMax.x)),
                Remap(value.y, new BrickDuoFloat(inMin.y, inMax.y), new BrickDuoFloat(outMin.y, outMax.y))
            );
        }

        public static implicit operator Vector2(BrickDuoFloat value) => value.xy;

        public static implicit operator BrickDuoFloat(Vector2 vec) => new BrickDuoFloat(vec.x, vec.y);
        public static implicit operator BrickDuoFloat(float value) => new BrickDuoFloat(value);
        public static implicit operator BrickDuoFloat(int value) => new BrickDuoFloat(value);

        public static BrickDuoFloat operator +(BrickDuoFloat a, BrickDuoFloat b) => new BrickDuoFloat(a.firstValue + b.firstValue, a.secondValue + b.secondValue);
        public static BrickDuoFloat operator -(BrickDuoFloat a, BrickDuoFloat b) => new BrickDuoFloat(a.firstValue - b.firstValue, a.secondValue - b.secondValue);
        public static BrickDuoFloat operator *(BrickDuoFloat a, BrickDuoFloat b) => new BrickDuoFloat(a.firstValue * b.firstValue, a.secondValue * b.secondValue);
        public static BrickDuoFloat operator /(BrickDuoFloat a, BrickDuoFloat b)
        {
            if ((b.firstValue == 0) || (b.secondValue == 0))
            {
                throw new System.DivideByZeroException();
            }

            return new BrickDuoFloat(a.firstValue / b.firstValue, a.secondValue / b.secondValue);
        }

        public static BrickDuoFloat operator *(BrickDuoFloat a, float b) => new BrickDuoFloat(a.firstValue * b, a.secondValue * b);
        public static BrickDuoFloat operator /(BrickDuoFloat a, float b)
        {
            if (b == 0)
            {
                throw new System.DivideByZeroException();
            }

            return new BrickDuoFloat(a.firstValue / b, a.secondValue / b);
        }

        public override string ToString()
        {
            return "(" + FormatValue(firstValue) + ", " + FormatValue(secondValue) + ")";
        }

        private string FormatValue(float value)
        {
            return value.ToString("0.0").Replace(',', '.');
        }

        public float Max => firstValue > secondValue ? firstValue : secondValue;
        public float Min => firstValue < secondValue ? firstValue : secondValue;

        public float x => firstValue;
        public float y => secondValue;

        public Vector2 xy => new Vector2(firstValue, secondValue);
        public Vector2 yx => new Vector2(secondValue, firstValue);
        public Vector3 x0y => new Vector3(firstValue, 0, secondValue);
        public Vector3 y0x => new Vector3(secondValue, 0, firstValue);

        public float r => UnityEngine.Random.Range(firstValue, secondValue);
        public Vector2 rr => new Vector2(r, r);
        public Vector3 rrr => new Vector3(r, r, r);
        public Vector3 r0r => new Vector3(r, 0, r);

        public static BrickDuoFloat XZ(Vector3 value) => new BrickDuoFloat(value.x, value.z);
    }
}