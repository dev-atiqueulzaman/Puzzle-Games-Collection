using UnityEngine;

namespace BrickFlow
{
    [DefaultExecutionOrder(-5)]
    public class BrickPoolSceneHolder : MonoBehaviour
    {
        [SerializeField] BrickPool[] pools;

        private void Awake()
        {
            foreach(BrickPool pool in pools)
            {
                pool.Init();
            }
        }

        private void OnDestroy()
        {
            foreach (BrickPool pool in pools)
            {
                BrickPoolManager.DestroyPool(pool);
            }
        }
    }
}