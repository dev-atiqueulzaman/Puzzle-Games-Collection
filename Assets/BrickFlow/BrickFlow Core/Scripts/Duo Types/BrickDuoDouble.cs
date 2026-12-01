namespace BrickFlow
{
    [System.Serializable]
    public class BrickDuoDouble
    {
        public double firstValue;
        public double secondValue;
        private static System.Random random;

        public BrickDuoDouble(double firstValue, double secondValue)
        {
            this.firstValue = firstValue;
            this.secondValue = secondValue;
        }

        public BrickDuoDouble(double value)
        {
            this.firstValue = value;
            this.secondValue = value;
        }

        public static BrickDuoDouble One => new BrickDuoDouble(1);
        public static BrickDuoDouble Zero => new BrickDuoDouble(0);

        public double Random()
        {
            if (random == null)
            {
                random = new System.Random();
            }

            return random.NextDouble() * (this.secondValue - this.firstValue) + this.firstValue;
        }

        public double Clamp(double value)
        {
            if (value < firstValue)
            {
                return firstValue;
            }
            else if (value > secondValue)
            {
                return secondValue;
            }
            else
            {
                return value;
            }
        }

        public static BrickDuoDouble operator *(BrickDuoDouble a, BrickDuoDouble b) => new BrickDuoDouble(a.firstValue * b.firstValue, a.secondValue * b.secondValue);
        public static BrickDuoDouble operator /(BrickDuoDouble a, BrickDuoDouble b)
        {
            if ((b.firstValue == 0) || (b.secondValue == 0))
            {
                throw new System.DivideByZeroException();
            }

            return new BrickDuoDouble(a.firstValue / b.firstValue, a.secondValue / b.secondValue);
        }

        public override string ToString()
        {
            return "(" + FormatValue(firstValue) + ", " + FormatValue(secondValue) + ")";
        }

        private string FormatValue(double value)
        {
            return value.ToString("0.0").Replace(',', '.');
        }
    }
}