using UnityEngine;

namespace BrickFlow
{
    public sealed class BrickStarsEffectBehavior : BrickBlockEffectBehavior
    {
        [SerializeField] GameObject visualsPrefab;

        public override void OnCreated(BrickLevelBlockBehavior blockBehavior)
        {
            BrickLevelFigure figure = blockBehavior.Figure;
            Vector2Int size = figure.Size;

            for (int x = 0; x < size.x; x++)
            {
                for (int y = 0; y < size.y; y++)
                {
                    int index = x + y * size.x;

                    if (figure.Points[index].IsFilled)
                    {
                        GameObject visualObject = Instantiate(visualsPrefab, transform);
                        visualObject.transform.position = blockBehavior.transform.position + new Vector3(x, BrickGameConsts.BLOCK_HEIGHT, y);
                    }
                }
            }
        }

        public override bool CanGoThroughGate(BrickGateBehavior gateBehavior)
        {
            if (gateBehavior.Data.BrickLevelElementData.BrickBlockColor == linkedBlock.GetActiveBlockColor())
            {
                if (gateBehavior.HasEffect(BrickGateEffectType.Stars))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
