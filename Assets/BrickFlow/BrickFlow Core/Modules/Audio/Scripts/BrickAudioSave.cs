namespace BrickFlow
{
    [System.Serializable]
    public class BrickAudioSave : BrickISaveObject
    {
        public VolumeData[] VolumeDatas;

        public void Flush()
        {
            BrickAudioType[] audioTypes = BrickEnumUtils.GetEnumArray<BrickAudioType>();

            VolumeDatas = new VolumeData[audioTypes.Length];

            for (int i = 0; i < audioTypes.Length; i++)
            {
                VolumeDatas[i] = new VolumeData() { BrickAudioType = audioTypes[i], Volume = BrickAudioController.GetVolume(audioTypes[i]) };
            }
        }

        [System.Serializable]
        public class VolumeData
        {
            public BrickAudioType BrickAudioType;
            public float Volume;
        }
    }
}