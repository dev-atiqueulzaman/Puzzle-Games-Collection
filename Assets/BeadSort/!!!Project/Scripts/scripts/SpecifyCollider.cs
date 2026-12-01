using UnityEngine;
using UnityEngine.UI;

public class SpecifyCollider : MonoBehaviour
{
    public string colliderColor;
    public int countBalls;
    public Text PercentageText;
    public GameObject controlegm;
    public GameDirector controlegmScript;

    void Start()
    {
        controlegm = GameObject.FindGameObjectWithTag("controlegame");
        controlegm.TryGetComponent(out controlegmScript);
    }

    public void IncreasePercentage()
    {
        countBalls++;
        float percentage = ((float)countBalls / (float)controlegmScript.ballsCount) * 100;
        PercentageText.text = (int)percentage + "%";
        StartCoroutine(controlegmScript.WinChecker());
    }

    public void DecreasePercentage()
    {
        countBalls--;
        float percentage = ((float)countBalls / (float)controlegmScript.ballsCount) * 100;
        PercentageText.text = (int)percentage + "%";
        controlegmScript.DecreaseAmoutProgrress();
    }
}