using UnityEngine;

namespace BrickFlow
{
    public class BrickBlockDestructionParticle
    {
        private static readonly int PARTICLE_HASH = "Block Destruction".GetHashCode();

        private readonly BrickParticleCase[] particleCases;

        public BrickBlockDestructionParticle(BrickLevelBlockBehavior blockBehavior, Material material, BrickGateBehavior gateBehavior, BrickGateDirection gateDirection)
        {
            int size = gateDirection.GetAlignedSize(blockBehavior.Figure);
            particleCases = new BrickParticleCase[size];
            for (int i = 0; i < size; i++)
            {
                Vector2Int pos = gateDirection.CalculateAlignedPosition(blockBehavior.MatrixPosition, blockBehavior.Figure, i);

                Vector3 particlePosition = new Vector3(pos.x, 0, pos.y);

                BrickParticleCase particleCase = BrickParticlesController.PlayParticle(PARTICLE_HASH);
                particleCase.SetPosition(particlePosition);
                particleCase.SetRotation(gateDirection.ParticleRotation);

                ParticleSystem particleSystem = particleCase.ParticleSystem;

                ParticleSystemRenderer renderer = particleSystem.GetComponent<ParticleSystemRenderer>();
                renderer.material = material;

                particleCases[i] = particleCase;
            }
        }

        public void Stop()
        {
            foreach (BrickParticleCase particleCase in particleCases)
            {
                if (particleCase != null)
                {
                    particleCase.ParticleSystem.Stop();
                }
            }
        }
    }
}