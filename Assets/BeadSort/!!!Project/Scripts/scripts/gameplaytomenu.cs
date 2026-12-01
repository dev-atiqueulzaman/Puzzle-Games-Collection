using UnityEngine;
using UnityEngine.SceneManagement;

public class gameplaytomenu : MonoBehaviour
{
    private static gameplaytomenu _instance;
    public Sprite Next_Level;
    public Texture2D[] Ground_textures;
    public string gound;
    public GameObject celebrate;
    public Material freewae;
    public GameObject prefab, secondpreb;
    public ParticleSystem airparticles;
    public AudioClip airinhale, airexhale;
    public GameObject titleprefeb;
    public Texture[] gametubmatrerial;
    public Material assignedtubmaterial;
    public Texture[] mypipetexture;
    public Material assignedpipematerial;

    public static gameplaytomenu Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = GameObject.FindObjectOfType<gameplaytomenu>();
            }
            return _instance;
        }
    }

    private void Awake()
    {
        int pipematerialindex = Random.Range(0, mypipetexture.Length);
        assignedpipematerial.SetTexture("_MainTex", mypipetexture[pipematerialindex]);
        Instantiate(secondpreb);
        Instantiate(prefab, new Vector3(0, 1, 0), Quaternion.identity);
    }

    private void Start()
    {

        GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject>();
        foreach (GameObject obj in allObjects)
        {
            MeshRenderer rendererComponent;
            obj.TryGetComponent(out rendererComponent);
            if (rendererComponent != null && rendererComponent.gameObject.name == "Ground")
            {

                for (int i = 0; i < Ground_textures.Length; i++)
                {
                    int ground = Random.Range(0, Ground_textures.Length - 1);
                    rendererComponent.material.mainTexture = Ground_textures[ground];
                    rendererComponent.material.SetTextureScale("_MainTex", new Vector2(3f, 1f));
                }
                break;
            }
        }
        GameObject light = GameObject.Find("Directional Light");
        Light mylight;
        light.TryGetComponent(out mylight);
        mylight.shadows = LightShadows.None;
        GameObject backbutton = GameObject.Find("back 1");
    }

    public void GameplayToMenu()
    {
        Debug.LogError("ShowInterestitial here");
        // AdsManager.Instance.ShowInterstitialAd();
        // SceneManager.LoadScene(1);
        SceneManager.LoadScene("BeadSortMenu");
        PlayerPrefs.SetInt("BeadCurrentLevel", PlayerPrefs.GetInt("BeadCurrentLevel") + 1);
        SoundManager.instance.Play("Menuclick");
    }
}