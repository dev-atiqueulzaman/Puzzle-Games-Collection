namespace BrickFlow
{
    public static class BrickSlicedFilledImageExtensions
	{
		public static BrickTweenCase DOFillAmount(this BrickSlicedFilledImage tweenObject, float resultValue, float time, float delay = 0, bool unscaledTime = false, BrickUpdateMethod tweenType = BrickUpdateMethod.Update)
		{
			return new TweenCaseSlicedImageFill(tweenObject, resultValue).SetDelay(delay).SetDuration(time).SetUnscaledMode(unscaledTime).SetUpdateMethod(tweenType).StartTween();
		}

		public class TweenCaseSlicedImageFill : BrickTweenCaseFunction<BrickSlicedFilledImage, float>
		{
			public TweenCaseSlicedImageFill(BrickSlicedFilledImage tweenObject, float resultValue) : base(tweenObject, resultValue)
			{
				parentObject = tweenObject.gameObject;

				startValue = tweenObject.fillAmount;
			}

			public override bool Validate()
			{
				return parentObject != null;
			}

			public override void DefaultComplete()
			{
				tweenObject.fillAmount = resultValue;
			}

			public override void Invoke(float deltaTime)
			{
				tweenObject.fillAmount = startValue + (resultValue - startValue) * Interpolate(State);
			}
		}
	}
}