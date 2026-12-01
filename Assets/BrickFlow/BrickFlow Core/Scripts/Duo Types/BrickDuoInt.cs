using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickDuoInt
    {
        public int firstValue;
        public int secondValue;

        public BrickDuoInt(int firstValue, int secondValue)
        {
            this.firstValue = firstValue;
            this.secondValue = secondValue;
        }

        public BrickDuoInt(int value)
        {
            this.firstValue = value;
            this.secondValue = value;
        }

        public static BrickDuoInt One => new BrickDuoInt(1);
        public static BrickDuoInt Zero => new BrickDuoInt(0);

        public int Random()
        {
            return UnityEngine.Random.Range(firstValue, secondValue + 1); // Because second parameter is exclusive. Withot + 1 method Random.Range(1,2) will always return 1
        }

        public int Clamp(int value)
        {
            return Mathf.Clamp(value, firstValue, secondValue);
        }

        public int Lerp(float t)
        {
            return Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(firstValue, secondValue, t)), firstValue, secondValue);
        }

        public static implicit operator Vector2Int(BrickDuoInt value) => new Vector2Int(value.firstValue, value.secondValue);
        public static explicit operator BrickDuoInt(Vector2Int vec) => new BrickDuoInt(vec.x, vec.y);

        public static BrickDuoInt operator *(BrickDuoInt a, BrickDuoInt b) => new BrickDuoInt(a.firstValue * b.firstValue, a.secondValue * b.secondValue);
        public static BrickDuoInt operator /(BrickDuoInt a, BrickDuoInt b)
        {
            if ((b.firstValue == 0) || (b.secondValue == 0))
            {
                throw new System.DivideByZeroException();
            }

            return new BrickDuoInt(a.firstValue / b.firstValue, a.secondValue / b.secondValue);
        }

        public static BrickDuoInt operator *(BrickDuoInt a, float b) => new BrickDuoInt((int)(a.firstValue * b), (int)(a.secondValue * b));
        public static BrickDuoInt operator /(BrickDuoInt a, float b)
        {
            if (b == 0)
            {
                throw new System.DivideByZeroException();
            }

            return new BrickDuoInt((int)(a.firstValue / b), (int)(a.secondValue / b));
        }

        public BrickDuoFloat ToDuoFloat()
        {
            return new BrickDuoFloat(firstValue, secondValue);
        }

        public override string ToString()
        {
            return "(" + firstValue + ", " + secondValue + ")";
        }
    }
}