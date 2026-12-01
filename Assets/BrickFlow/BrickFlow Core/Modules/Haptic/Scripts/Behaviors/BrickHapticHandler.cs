using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickHapticHandler
    {
        [SerializeField] float duration = 0.1f;

        [BrickSlider(0.0f, 1.0f)]
        [SerializeField] float intensity = 0.0f;

        [SerializeField] bool advancedSettings;

        [BrickShowIf("advancedSettings")]
        [SerializeField] float minDelay;

        [BrickShowIf("advancedSettings")]
        [SerializeField] bool dynamicIntensity;
        [BrickShowIf("advancedSettings")]
        [SerializeField] BrickDuoFloat intensityRange = new BrickDuoFloat(0.2f, 1.0f);
        [BrickShowIf("advancedSettings")]
        [SerializeField] int intensitySteps = 10;
        [BrickShowIf("advancedSettings")]
        [SerializeField] float intensityResetTime = 1.0f;

        private float lastPlayedTime = float.MinValue;

        private int currentIntensityStep;
        private float lastIntensityStepTime;

        public void Play()
        {
            if (advancedSettings)
            {
                if (Time.timeSinceLevelLoad < lastPlayedTime + minDelay) return;

                lastPlayedTime = Time.timeSinceLevelLoad;

                if (dynamicIntensity)
                {
                    currentIntensityStep++;

                    if (Time.timeSinceLevelLoad > lastIntensityStepTime)
                        currentIntensityStep = 0;

                    lastIntensityStepTime = Time.timeSinceLevelLoad + intensityResetTime;

                    BrickHaptic.Play(duration, intensityRange.Lerp((float)currentIntensityStep / intensitySteps));
                }
                else
                {
                    BrickHaptic.Play(duration, intensity);
                }
            }
            else
            {
                BrickHaptic.Play(duration, intensity);
            }
        }
    }
}
