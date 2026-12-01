using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    public class BrickHapticTestController : MonoBehaviour
    {
        [SerializeField] BrickHapticHandler longHapticHandler;

        public void Play()
        {
            BrickHaptic.Play(0.3f);
        }

        public void PlayLong()
        {
            longHapticHandler.Play();
        }

        public void PlayLight()
        {
            BrickHaptic.Play(BrickHaptic.HAPTIC_LIGHT);
        }

        public void PlayMedium()
        {
            BrickHaptic.Play(BrickHaptic.HAPTIC_MEDIUM);
        }

        public void PlayHard()
        {
            BrickHaptic.Play(BrickHaptic.HAPTIC_HARD);
        }

        public void PlayPattern()
        {
            BrickHaptic.Play(BrickHaptic.PATTERN_LIGHT);
        }
    }
}
