#pragma warning disable 0414

using UnityEngine;
using System.Collections.Generic;

namespace BrickFlow
{
    /// <summary>
    /// Class that manages all pool operations.
    /// </summary>
    [BrickStaticUnload]
    public static class BrickPoolManager
    {
        private const string OBJECT_FORMAT = "{0} e{1}";

        /// <summary>
        /// List of all existing pools.
        /// </summary>
        private static List<BrickIPool> poolsList = new List<BrickIPool>();

        /// <summary>
        /// Dictionary which allows to acces BrickPool by name.
        /// </summary>
        private static Dictionary<int, BrickIPool> poolsDictionary;

        public static Transform DefaultContainer { get; private set; }

        static BrickPoolManager()
        {
            poolsList = new List<BrickIPool>();
            poolsDictionary = new Dictionary<int, BrickIPool>();
        }

        public static void ReturnToPool()
        {
            if (!poolsList.IsNullOrEmpty())
            {
                for (int i = 0; i < poolsList.Count; i++)
                {
                    poolsList[i].ReturnToPoolEverything(true);
                }
            }
        }

        /// <summary>
        /// Returns reference to BrickPool by it's name.
        /// </summary>
        /// <param name="poolName">Name of BrickPool which should be returned.</param>
        /// <returns>Reference to BrickPool.</returns>
        public static BrickIPool GetPoolByName(string poolName)
        {
            int poolHash = poolName.GetHashCode();

            if (poolsDictionary.ContainsKey(poolHash))
            {
                return poolsDictionary[poolHash];
            }

            Debug.LogError("[BrickPool] Not found pool with name: '" + poolName + "'");

            return null;
        }

        public static void AddPool(BrickIPool pool)
        {
            if(pool == null)
            {
                Debug.LogError("[BrickPool]: Attempted to add a null pool reference. Please ensure a valid BrickIPool instance is provided.");

                return;
            }

            int poolHash = pool.Name.GetHashCode();

            if (poolsDictionary.ContainsKey(poolHash))
            {
                Debug.LogError("[BrickPool] Adding a new pool failed. Name \"" + pool.Name + "\" already exists.");

                return;
            }

            poolsDictionary.Add(poolHash, pool);
            poolsList.Add(pool);
        }

        public static bool HasPool(string name)
        {
            return poolsDictionary.ContainsKey(name.GetHashCode());
        }

        public static void DestroyPool(BrickIPool pool)
        {
            if (pool == null)
            {
                Debug.LogError("[BrickPool]: Attempted to destroy a null pool reference. Please ensure a valid BrickIPool instance is provided.");

                return;
            }

            pool.Clear();

            poolsDictionary.Remove(pool.Name.GetHashCode());
            poolsList.Remove(pool);
        }

        public static bool PoolExists(string name)
        {
            return poolsDictionary.ContainsKey(name.GetHashCode());
        }

        public static Transform GetContainer(Transform poolContainer)
        {
#if UNITY_EDITOR
            if (poolContainer == null)
            {
                if(DefaultContainer == null)
                {
                    // Create container object
                    GameObject containerObject = new GameObject("[POOL OBJECTS]");
                    DefaultContainer = containerObject.transform;
                    DefaultContainer.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                    DefaultContainer.localScale = Vector3.one;

                    GameObject.DontDestroyOnLoad(DefaultContainer);
                }

                return DefaultContainer;
            }
#endif

            return poolContainer;
        }

        public static string FormatName(string name, int elementIndex)
        {
            return string.Format(OBJECT_FORMAT, name, elementIndex);
        }

        private static void UnloadStatic()
        {
            poolsList.Clear();
            poolsDictionary.Clear();
        }
    }
}