using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace BrickFlow
{
    public sealed class BrickRopeEffectBehavior : BrickBlockEffectBehavior
    {
        [SerializeField] Transform labelTransform;
        [SerializeField] TextMeshProUGUI amountText;
        [SerializeField] GameObject ropePrefab;

        [Space]
        [SerializeField] RopePositionData[] ropePositionDatas;

        private List<BrickRopeBehavior> ropes = new List<BrickRopeBehavior>();
        public List<BrickRopeBehavior> Ropes => ropes;

        private BrickTweenCase delayTweenCase;

        public override void OnCreated(BrickLevelBlockBehavior blockBehavior)
        {
            BrickBlockColor[] ropesColors = effectData.ropesColors;

            RopePositionData positionData = GetPositionData(linkedBlock.BrickBlockData.Type);
            if (ropesColors.Length > positionData.TransformDatas.Length)
            {
                Debug.LogError($"Ropes amount is more than available positions for element type: {linkedBlock.BrickBlockData.Type} in {gameObject.name}.", gameObject);

                DisableEffect();

                return;
            }

            Bounds bounds = blockBehavior.Figure.GetHorizontalCenterBounds();
            transform.position = blockBehavior.transform.position + bounds.center;

            for (int i = 0; i < ropesColors.Length; i++)
            {
                GameObject ropeObject = Instantiate(ropePrefab, transform);

                BrickRopeBehavior ropeBehavior = ropeObject.GetComponent<BrickRopeBehavior>();
                ropeBehavior.Init(this, positionData.TransformDatas[i], ropesColors[i]);

                ropes.Add(ropeBehavior);
            }

            amountText.text = ropes.Count.ToString();

            BrickRopesManager.RegisterElement(this);
        }

        public override void OnDisabled(BrickLevelBlockBehavior blockBehavior)
        {
            BrickRopesManager.UnregisterElement(this);
        }

        public void OnRopeCut(BrickRopeBehavior ropeBehavior)
        {
            ropes.Remove(ropeBehavior);

            amountText.text = ropes.Count.ToString();

            if (ropes.Count == 0)
            {
                labelTransform.gameObject.SetActive(false);

                delayTweenCase = transform.DOScaleY(0, 0.6f).OnComplete(() =>
                {
                    DisableEffect();
                });
            }

            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.actionDone);
        }

        public override bool IsClickable()
        {
            return ropes.Count == 0;
        }

        private void OnDestroy()
        {
            delayTweenCase.KillActive();
        }

        public RopePositionData GetPositionData(BrickBlockType blockType)
        {
            for (int i = 0; i < ropePositionDatas.Length; i++)
            {
                if (ropePositionDatas[i].BrickBlockType == blockType)
                {
                    return ropePositionDatas[i];
                }
            }

            Debug.LogError($"Rope visuals data not found for element type: {blockType} in {gameObject.name}.", gameObject);

            return null;
        }

        public override bool CanBeReapplied()
        {
            return false;
        }

        public override BrickBlockEffectData GetCurrentEffectData()
        {
            BrickBlockColor[] currentRopesColors = effectData.ropesColors;
            if (currentRopesColors.Length != ropes.Count)
                currentRopesColors = ropes.Select(x => x.RopeColor).ToArray();

            return new BrickBlockEffectData(effectData)
            {
                ropesColors = currentRopesColors,
            };
        }

        [System.Serializable]
        public class RopePositionData
        {
            [SerializeField] BrickBlockType blockType;
            public BrickBlockType BrickBlockType => blockType;

            [SerializeField] RopeTransform[] transformDatas;
            public RopeTransform[] TransformDatas => transformDatas;
        }

        [System.Serializable]
        public class RopeTransform
        {
            [SerializeField] Vector3 position;
            public Vector3 Position => position;

            [SerializeField] Vector3 rotation;
            public Vector3 Rotation => rotation;

            [SerializeField] Vector3 scale = new Vector3(1, 1, 1);
            public Vector3 Scale => scale;

            [Space]
            [SerializeField] BrickRopeType ropeType;
            public BrickRopeType BrickRopeType => ropeType;
        }
    }
}
