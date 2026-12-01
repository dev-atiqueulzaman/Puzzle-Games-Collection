using UnityEngine;

namespace BrickFlow
{
    [CreateAssetMenu(fileName = "PU Freeze Timer Settings", menuName = "Data/Power Ups/PU Freeze Timer Settings")]
    public class BrickPUFreezeTimerSettings : BrickPUSettings
    {
        [BrickLineSpacer("Timer")]
        [SerializeField] float timeFreezeDuration = 10.0f;
        public float TimeFreezeDuration => timeFreezeDuration;

        public override void Init()
        {

        }
    }
}
