namespace BrickFlow
{
    public abstract class BrickTweenCaseFunction<TBaseObject, TValue> : BrickTweenCase
    {
        public TBaseObject tweenObject;

        public TValue startValue;
        public TValue resultValue;

        public BrickTweenCaseFunction(TBaseObject tweenObject, TValue resultValue)
        {
            this.tweenObject = tweenObject;
            this.resultValue = resultValue;
        }
    }
}
