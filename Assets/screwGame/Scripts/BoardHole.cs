using UnityEngine;

public class BoardHole : MonoBehaviour
{
	public bool Locked;

	public bool Reward;

	private LayerMask collisionLayer;

	private void Start()
	{
		string[] layerNames = new string[8] { "Bolt", "Bar1", "Bar2", "Bar3", "Bar4", "Bar5", "Bar6", "Bar7" };
		collisionLayer = LayerMask.GetMask(layerNames);
		if (Locked)
		{
			base.transform.GetChild(1).gameObject.SetActive(value: true);
		}
	}

	public bool checkIfCollidingWithBars()
	{
		if (Physics2D.OverlapCircle(base.transform.position, 0.4f, collisionLayer) != null)
		{
			return true;
		}
		return false;
	}

	public void Unlock()
	{
		Locked = false;
		base.transform.GetChild(1).gameObject.SetActive(value: false);
	}

	public void RewardHole()
	{
		//Advertisements.Instance.ShowRewardedVideo(CompleteMethod);
	}

	private void CompleteMethod(bool completed, string advertiser)
	{
		Debug.Log("Closed rewarded from: " + advertiser + " -> Completed " + completed);
		if (completed)
		{
			Reward = false;
			base.transform.GetChild(2).gameObject.SetActive(value: false);
		}
	}
}
