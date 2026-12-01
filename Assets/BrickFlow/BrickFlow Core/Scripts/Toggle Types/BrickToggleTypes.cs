using UnityEngine;
using UnityEngine.Serialization;

namespace BrickFlow
{
    [System.Serializable]
    public abstract class BrickToggleType<T>
    {
        [SerializeField] bool enabled;
        public bool Enabled => enabled;

        [FormerlySerializedAs("newValue")]
        [SerializeField] T value;
        public T Value => value;

        public BrickToggleType(bool enabled, T value)
        {
            this.enabled = enabled;
            this.value = value;
        }

        public T Handle(T value)
        {
            if (enabled)
            {
                return this.value;
            }
            else
            {
                return value;
            }
        }
    }

    [System.Serializable]
    public class BrickBoolToggle : BrickToggleType<bool>
    {
        public BrickBoolToggle(bool enabled, bool value) : base(enabled, value) { }
    }

    [System.Serializable]
    public class BrickFloatToggle : BrickToggleType<float>
    {
        public BrickFloatToggle(bool enabled, float value) : base(enabled, value) { }
    }

    [System.Serializable]
    public class BrickIntToggle : BrickToggleType<int>
    {
        public BrickIntToggle(bool enabled, int value) : base(enabled, value) { }
    }

    [System.Serializable]
    public class BrickLongToggle : BrickToggleType<long>
    {
        public BrickLongToggle(bool enabled, long value) : base(enabled, value) { }
    }

    [System.Serializable]
    public class BrickStringToggle : BrickToggleType<string>
    {
        public BrickStringToggle(bool enabled, string value) : base(enabled, value) { }
    }

    [System.Serializable]
    public class BrickDoubleToggle : BrickToggleType<double>
    {
        public BrickDoubleToggle(bool enabled, double value) : base(enabled, value) { }
    }

    [System.Serializable]
    public class BrickObjectToggle : BrickToggleType<GameObject>
    {
        public BrickObjectToggle(bool enabled, GameObject value) : base(enabled, value) { }
    }

    [System.Serializable]
    public class BrickAudioClipToggle : BrickToggleType<AudioClip>
    {
        public BrickAudioClipToggle(bool enabled, AudioClip value) : base(enabled, value) { }
    }

    [System.Serializable]
    public class BrickVector3Toggle : BrickToggleType<Vector3>
    {
        public BrickVector3Toggle(bool enabled, Vector3 value) : base(enabled, value) { }
    }
}