using UnityEngine;
using UnityEngine.Serialization;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickPointData
    {
        [SerializeField, FormerlySerializedAs("isActive")] bool isFilled;
        public bool IsFilled => isFilled;

        [SerializeField] bool useInHorizontalCenteredBounds;
        public bool UseInHorizontalCenteredBounds => useInHorizontalCenteredBounds;

        [SerializeField] bool useInVerticalCenteredBounds;
        public bool UseInVerticalCenteredBounds => useInVerticalCenteredBounds;

        public BrickPointData(BrickPointData pointData)
        {
            this.isFilled = pointData.isFilled;
            this.useInHorizontalCenteredBounds = pointData.useInHorizontalCenteredBounds;
            this.useInVerticalCenteredBounds = pointData.useInVerticalCenteredBounds;
        }

        public BrickPointData(bool isFilled, bool useInHorizontalCenteredBounds, bool useInVerticalCenteredBounds)
        {
            this.isFilled = isFilled;
            this.useInHorizontalCenteredBounds = useInHorizontalCenteredBounds;
            this.useInVerticalCenteredBounds = useInVerticalCenteredBounds;
        }
    }
}
