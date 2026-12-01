using UnityEngine;

namespace BrickFlow
{
    public class BrickIAPSettings : ScriptableObject
    {
        [BrickGroup("Settings")]
        [SerializeField] bool useFakeStore;
        public bool UseFakeStore => useFakeStore;

        [BrickGroup("Settings")]
        [SerializeField] BrickFakeStoreMode fakeStoreMode;
        public BrickFakeStoreMode BrickFakeStoreMode => fakeStoreMode;

        [SerializeField, BrickHide] BrickIAPItem[] storeItems;
        public BrickIAPItem[] StoreItems => storeItems;
    }
}