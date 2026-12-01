namespace BrickFlow
{
    public class BrickHapticData
    {
        public float Duration = 0.05f;
        public float Intensity = 0.0f;

        public BrickHapticData(float duration, float intensity = 0.0f)
        {
            Duration = duration;
            Intensity = intensity;
        }
    }
}
