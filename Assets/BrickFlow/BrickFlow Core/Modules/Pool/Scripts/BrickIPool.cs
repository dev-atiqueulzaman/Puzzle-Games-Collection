using UnityEngine;

namespace BrickFlow
{
    public interface BrickIPool
    {
        public string Name { get; }

        public void Init();

        public GameObject GetPooledObject();

        public void CreatePoolObjects(int count);
        public void ReturnToPoolEverything(bool resetParent = false);

        public void Clear();
    }
}