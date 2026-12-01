using UnityEngine;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;

public class PopFlyMoney : MonoBehaviour
{
    [Header("References")]
    public GameObject moneyPrefab; // Prefab for the flying money object
    public Transform startPoint;   // Start position for the animation
    public Transform endPoint;     // End position for the animation
    public Transform parent;
    public AudioClip moneyFlyClip;

    [Header("Pool Settings")]
    public int poolSize = 10;      // Number of objects in the pool
    public float flyTime = 1.5f;   // Time for one object to reach the end
    public float delayBetweenFlies = 0.2f; // Delay between each object's animation

    public Queue<GameObject> moneyPool = new Queue<GameObject>();

    private void Awake()
    {
        InitializePool();
    }

    //private void OnEnable()
    //{
    //    FlyMoney();
    //}

    /// <summary>
    /// Initializes the object pool by creating pooled money objects.
    /// </summary>
    private void InitializePool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject pooledObject = Instantiate(moneyPrefab, parent);
            pooledObject.SetActive(false);
            moneyPool.Enqueue(pooledObject);
        }
    }

    /// <summary>
    /// Retrieves a pooled object or logs a warning if none are available.
    /// </summary>
    private GameObject GetPooledObject()
    {
        if (moneyPool.Count > 0)
        {
            return moneyPool.Dequeue();
        }

        Debug.LogWarning("No available pooled objects! Consider increasing the pool size.");
        return null;
    }

    /// <summary>
    /// Returns an object back to the pool for reuse.
    /// </summary>
    private void ReturnToPool(GameObject pooledObject)
    {
        pooledObject.SetActive(false);
        moneyPool.Enqueue(pooledObject);
    }

    /// <summary>
    /// Triggers the money fly animation for all pooled objects with a delay between each.
    /// </summary>
    public void FlyMoney()
    {
        StartCoroutine(FlyAllMoneyCoroutine());
    }

    /// <summary>
    /// Coroutine to animate all money objects with delays between each.
    /// </summary>
    private IEnumerator FlyAllMoneyCoroutine()
    {
        int moneyCount = Mathf.Min(poolSize, moneyPool.Count); // Ensure we only attempt to fly as many objects as are available in the pool.
        //PlayClipIfCan(moneyFlyClip);
        for (int i = 0; i < moneyCount; i++)
        {
            GameObject money = GetPooledObject();
            if (money == null) yield break;

            money.SetActive(true);
            money.transform.position = startPoint.position;

            money.transform.DOMove(endPoint.position, flyTime)
                .SetEase(Ease.InOutQuad)
                .OnComplete(() =>
                {
                    ReturnToPool(money);
                });

            yield return new WaitForSeconds(delayBetweenFlies); // Wait before animating the next object
        }
    }

    private void PlayClipIfCan(AudioClip clip, float volume = 1f)
    {
        AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volume);
    }

    /// <summary>
    /// Clears and destroys all pooled objects.
    /// </summary>
    public void ClearPool()
    {
        while (moneyPool.Count > 0)
        {
            Destroy(moneyPool.Dequeue());
        }
    }
}
