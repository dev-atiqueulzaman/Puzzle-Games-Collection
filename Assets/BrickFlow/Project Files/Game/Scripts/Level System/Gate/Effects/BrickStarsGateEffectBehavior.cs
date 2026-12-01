using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    public sealed class BrickStarsGateEffectBehavior : BrickGateEffectBehavior
    {
        [SerializeField] GameObject visualsPrefab;

        public override void OnCreated(BrickGateBehavior gateBehavior)
        {
            List<BrickBorderData> unifiedElements = linkedGate.Data.UnifiedElements;
            if(!unifiedElements.IsNullOrEmpty())
            {
                foreach(BrickBorderData element in unifiedElements)
                {
                    Vector2Int position = element.Position;
                    Vector3 offset = element.Offset;

                    GameObject visualObject = Instantiate(visualsPrefab, transform);
                    visualObject.transform.position = new Vector3(position.x + offset.x, BrickGameConsts.BLOCK_HEIGHT, position.y + offset.z);
                }
            }
        }
    }
}