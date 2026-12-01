#pragma warning disable 0649

using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickAdDummyContainer
    {
        [SerializeField] BrickBannerPosition bannerPosition = BrickBannerPosition.Bottom;
        public BrickBannerPosition BrickBannerPosition => bannerPosition;
    }
}