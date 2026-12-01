using UnityEngine;

namespace BrickFlow
{
    public sealed class BrickChainEffectBehavior : BrickBlockEffectBehavior, BrickIChainElement
    {
        [SerializeField] ChainVisualsData[] chainVisualsData;

        [Space]
        [SerializeField] float offsetY = 0.1f;

        private int keysAmount;
        public int KeysLeft => keysAmount;

        private int visualKeysAmount;

        public Transform Transform => transform;

        private BrickChainVisualsBehavior chainVisualsBehavior;
        public BrickChainVisualsBehavior BrickChainVisualsBehavior => chainVisualsBehavior;

        public override int EffectSortingOrder => 2;

        public override void OnCreated(BrickLevelBlockBehavior blockBehavior)
        {
            keysAmount = effectData.keysAmount;
            visualKeysAmount = keysAmount;

            ChainVisualsData visualsData = GetVisualsData(blockBehavior.BrickBlockData.Type);
            if (visualsData != null)
            {
                GameObject visualsObject = Instantiate(visualsData.VisualsPrefab, transform);
                visualsObject.transform.localPosition = Vector3.zero;

                chainVisualsBehavior = visualsObject.GetComponent<BrickChainVisualsBehavior>();
            }
            else
            {
                DisableEffect();

                return;
            }

            Bounds bounds = blockBehavior.Figure.GetHorizontalCenterBounds();

            transform.position = blockBehavior.transform.position + bounds.center + visualsData.VisualsOffset + new Vector3(0, offsetY * orderID, 0);

            chainVisualsBehavior.AmountText.text = keysAmount.ToString();

            BrickChainManager.RegisterElement(this);
        }

        public override void OnDisabled(BrickLevelBlockBehavior blockBehavior)
        {
            BrickChainManager.UnregisterElement(this);
        }

        public override bool IsClickable()
        {
            return false;
        }

        public void OnKeyLinked()
        {
            keysAmount--;
        }

        public void OnKeyReached()
        {
            visualKeysAmount--;

            chainVisualsBehavior.AmountText.text = visualKeysAmount.ToString();

            chainVisualsBehavior.KeyParticle.Play();

            if (visualKeysAmount <= 0)
            {
                chainVisualsBehavior.transform.SetParent(null);
                chainVisualsBehavior.PlayOpenAnimation(() =>
                {
                    BrickParticleCase destroyParticleCase = chainVisualsBehavior.DestroyParticle.PlayCase();
                    destroyParticleCase.Disabled += () =>
                    {
                        Destroy(chainVisualsBehavior.gameObject);
                    };

                    DisableEffect();
                });
            }

            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.actionDone);
        }

        private ChainVisualsData GetVisualsData(BrickBlockType blockType)
        {
            for (int i = 0; i < chainVisualsData.Length; i++)
            {
                if (chainVisualsData[i].BrickBlockType == blockType)
                {
                    return chainVisualsData[i];
                }
            }

            Debug.LogError($"Chain visuals data not found for element type: {blockType} in {gameObject.name}.", gameObject);

            return null;
        }

        public override bool CanBeReapplied()
        {
            return false;
        }

        public override BrickBlockEffectData GetCurrentEffectData()
        {
            return new BrickBlockEffectData(effectData) { keysAmount = keysAmount };
        }

        [System.Serializable]
        public class ChainVisualsData
        {
            [SerializeField] BrickBlockType blockType;
            public BrickBlockType BrickBlockType => blockType;

            [SerializeField] GameObject visualsPrefab;
            public GameObject VisualsPrefab => visualsPrefab;

            [SerializeField] Vector3 visualsOffset;
            public Vector3 VisualsOffset => visualsOffset;
        }
    }
}
