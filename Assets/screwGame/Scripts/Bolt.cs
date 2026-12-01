using Unity.Mathematics;
using UnityEngine;

public class Bolt : MonoBehaviour
{
	public bool Locked;

	private void Start()
	{
		if (Locked)
		{
			base.transform.GetChild(1).gameObject.SetActive(value: true);
		}
	}

	public void Select()
	{
		Vector3 eulers = new Vector3(35f, 0f, 0f);
		base.transform.Rotate(eulers);
	}

	public void Deselect()
	{
		base.transform.rotation = quaternion.identity;
	}

	public void Unlock()
	{
		Locked = false;
		base.transform.GetChild(1).gameObject.SetActive(value: false);
	}
}
