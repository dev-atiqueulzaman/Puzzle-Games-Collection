using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickInteractableObjectData
    {
#if UNITY_EDITOR
        // Mapping from type to the serialized field names we should draw
        public static readonly Dictionary<BrickInteractableObjectType, string[]> FIELDS = new Dictionary<BrickInteractableObjectType, string[]>
        {
            { BrickInteractableObjectType.ColorObstacle, new[] { "obstacleColor" } },
        };
#endif

        [SerializeField] BrickInteractableObjectType type;
        public BrickInteractableObjectType Type => type;

        [SerializeField] BrickBlockColor obstacleColor;
        public BrickBlockColor ObstacleColor => obstacleColor;
    }
}
