using UnityEngine;

namespace BrickFlow
{
    public abstract class BrickBaseHapticWrapper
    {
        public abstract void Init();

        public abstract void Play(float duration = 0.3f, float intensity = 1.0f);
        public abstract void Play(string patternID);

        public abstract void RegisterPattern(BrickHapticPattern pattern);

        protected void Log(string message)
        {
            if (!BrickHaptic.BrickVerboseLogging) return;

            Debug.Log(string.Format("[BrickHaptic]: {0}", message));
        }

        protected void Try(SimpleCallback action, string errorMessage)
        {
            try
            {
                action();
            }
            catch (System.Exception e)
            {
                Debug.LogError(string.Format("[BrickHaptic]: {0}", errorMessage));
                Debug.LogException(e);
            }
        }
    }
}
