using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoadingPanel : MonoBehaviour
{
    [Header("UI")]
    public Image fillImage; // Image type = Filled hona chahiye

    [Header("Settings")]
    public float loadTime = 2f; // total time (seconds)

    private float timer = 0f;
    private bool isLoading = false;

    public string tutorialSceneName;
    public string GameSceneName;

    private void OnEnable()
    {
        StartLoading();
    }

    private void Start()
    {
       // Invoke(nameof(showAppOpen), 1f);
    }

    //void showAppOpen()
    //{
    //    AdsAdapter.canShowAppOpen = true;
    //    AdsAdapter.showAppOpenWithDelay();
    //}

    public void StartLoading()
    {
        timer = 0f;
        isLoading = true;

        if (fillImage != null)
            fillImage.fillAmount = 0f;
    }

    private void Update()
    {
        if (!isLoading) return;

        timer += Time.deltaTime;

        float progress = timer / loadTime;

        if (fillImage != null)
            fillImage.fillAmount = progress;

        if (timer >= loadTime)
        {
            isLoading = false;

            if (fillImage != null)
                fillImage.fillAmount = 1f;

            LoadGame();
        }
    }

    public void LoadGame()
    {
        //if(PlayerPrefsManager.GetTutorial() == 0)
        //{
        //    if (tutorialSceneName != string.Empty)
        //    {
        //        SceneManager.LoadScene(tutorialSceneName);
        //        PlayerPrefsManager.SaveTutorial(1);
        //    }
        //}
        //else
        //{
            if (GameSceneName != string.Empty)
                SceneManager.LoadScene(GameSceneName);
        //}
    }
}