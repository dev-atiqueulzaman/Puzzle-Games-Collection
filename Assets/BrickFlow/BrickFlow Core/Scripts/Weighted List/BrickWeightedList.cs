using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickWeightedList<T> where T : class
    {
        [SerializeField] List<BrickWeightedItem<T>> items = new List<BrickWeightedItem<T>>();
        public List<BrickWeightedItem<T>> Items => items;

        public float TotalWeight => items.Sum(x => x.Weight);

        public BrickWeightedList()
        {

        }

        public BrickWeightedList(List<BrickWeightedItem<T>> items)
        {
            this.items = items;
        }

        public void Add(BrickWeightedItem<T> item)
        {
            items.Add(item);
        }

        public T GetRandomItem()
        {
            if (items.IsNullOrEmpty())
            {
                Debug.LogError("Weighted list can't be empty");
                return null;
            }

            if (TotalWeight == 0f)
            {
                Debug.LogWarning("All weights are 0. Returning element with index 0.");
                return items[0].Item;
            }

            float randomValue = Random.Range(0f, TotalWeight);
            float currentWeight = 0f;

            foreach (BrickWeightedItem<T> item in items)
            {
                currentWeight += item.Weight;

                if (currentWeight >= randomValue)
                {
                    return item.Item;
                }
            }

            // probably impossible case, but we have to return something just in case
            return items[0].Item;
        }
    }

    [System.Serializable]
    public class BrickWeightedItem<I>
    {
        [SerializeField] float weight = 1f;
        public float Weight => weight;

        [SerializeField] I item;
        public I Item => item;

        public BrickWeightedItem(float weight, I item)
        {
            this.weight = weight;
            this.item = item;
        }
    }
}