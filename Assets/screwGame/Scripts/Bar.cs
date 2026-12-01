using System.Linq;
using UnityEngine;

public class Bar : MonoBehaviour
{
	[HideInInspector]
	public bool screwed = true;

	private void Awake()
	{
		DisableCollisionWithOtherBars();
	}

	private void DisableCollisionWithOtherBars()
	{
		int layer = base.gameObject.layer;
		for (int i = 9; i <= 15; i++)
		{
			if (i != layer)
			{
				Physics2D.IgnoreLayerCollision(layer, i);
			}
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.CompareTag("Wall"))
		{
			screwed = false;
		}
		else
		{
			if (!other.CompareTag("Key"))
			{
				return;
			}
			GameManager.instance.PlayClip(GameManager.instance.KeyCollectedSound);
			MonoBehaviour.print("bolt unlocked");
			other.gameObject.SetActive(value: false);
			Bolt[] array = (from b in Object.FindObjectsOfType<Bolt>()
				where b.Locked
				select b).ToArray();
			BoardHole[] array2 = (from b in Object.FindObjectsOfType<BoardHole>()
				where b.Locked
				select b).ToArray();
			if (array.Length >= 1)
			{
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Unlock();
				}
			}
			if (array2.Length >= 1)
			{
				for (int j = 0; j < array2.Length; j++)
				{
					array2[j].Unlock();
				}
			}
		}
	}
}
