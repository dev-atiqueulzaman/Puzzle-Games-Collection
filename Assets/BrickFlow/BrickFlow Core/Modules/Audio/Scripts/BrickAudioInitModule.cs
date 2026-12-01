#pragma warning disable 0649

using UnityEngine;

namespace BrickFlow
{
    [BrickRegisterModule("Audio Controller", core: true)]
    public class BrickAudioInitModule : BrickInitModule
    {
        public override string ModuleName => "Audio Controller";

        [SerializeField] BrickAudioClips audioSettings;
        [SerializeField] int audioSourcesPoolSize = 4;

        [Header("3D")]
        [SerializeField] float maxDistance = 30;

        [BrickSlider(0.0f, 360.0f)]
        [SerializeField] float spread = 180;
        [SerializeField] AnimationCurve rolloffCurve = new AnimationCurve(new Keyframe(0.0f, 1.0f), new Keyframe(1.0f, 0.0f));

        public override void CreateComponent()
        {
            BrickAudioController.OverrideDefault3DAudioSettings(maxDistance, spread, rolloffCurve);
            BrickAudioController.Init(audioSettings, audioSourcesPoolSize);
        }
    }
}