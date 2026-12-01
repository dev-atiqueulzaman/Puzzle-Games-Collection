using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SplashSceneScript : MonoBehaviour
{
	public Image Bar;

	private void Start()
	{
		Invoke("LoadMenu", 3f);
	}

	private void Update()
	{
		Bar.fillAmount = Mathf.Lerp(Bar.fillAmount, 1f, 0.5f * Time.deltaTime);
	}

	public void LoadMenu()
	{
		SceneManager.LoadScene(1);
	}
}
