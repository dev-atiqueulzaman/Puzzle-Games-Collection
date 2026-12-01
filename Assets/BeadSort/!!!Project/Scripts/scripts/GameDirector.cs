using System;
using System.Collections;
using System.Collections.Generic;
using game.scripts;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Linq;
using TMPro;
using MoreMountains.NiceVibrations;

public class GameDirector : MonoBehaviour
{
    public bool RandomLevels;
    public bool RandomAll, InOnePlace;
    public List<Color> ListImagecolors;
    public GameObject shape;
    public GameObject[] shapesN2;
    public Color[] Imagecolors;
    public string[] NameOfColors;
    public List<GameObject> buttonsColor;
    public List<Text> textPercentage;
    public GameObject[] coliddersColor;
    public GameObject[] spawnerPositions;
    public Image progressbar;
    public GameObject ringColor;
    public GameObject pipecolor;
    public Material[] BallMaterials;
    public int ballsCount;
    public GameObject[] BallPrefab;
    public List<string> ListBallsColor;
    public List<GameObject> ListOfDifferentPositions;
    public List<GameObject> listTempPosition;
    GameObject detector;
    SignalGuard _signalGuardScript;
    GameObject manageui;
    UiSettelment manageuiScript;
    GameObject pipe;
    PipeMechanics _pipeMechanicsScript;
    private Renderer customrenderer;
    private Image customimage;
    private MeshRenderer customeMeshRenderer;
    public int ballsSum;
    public int countAllBallsInBowls;
    public List<string> listNameOfAllColors;
    public GameObject assignground;
    [HideInInspector]
    public bool GameWon;

    // Start is called before the first frame update
    void Start()
    {
        GameWon = true;

        GameObject[] objectsWithSameName = GameObject.FindObjectsOfType<GameObject>()
             .Where(obj => obj.name == "Ground")
             .ToArray();

        // Find the GameObject with MeshRenderer among the objects with the same name
        GameObject objectWithMeshRenderer = objectsWithSameName
            .FirstOrDefault(obj => obj.GetComponent<MeshRenderer>() != null);

        // Check if the GameObject with MeshRenderer is found
        if (objectWithMeshRenderer != null)
        {
            // Do something with the found GameObject
            objectWithMeshRenderer.SetActive(false);
        }
        else
        {
            // Handle the case when no GameObject with MeshRenderer is found
            Debug.LogWarning("No GameObject with MeshRenderer found.");
        }

        GameObject Ground = GameObject.Find("Level") ? GameObject.Find("Level") : GameObject.Find("level");
        assignground = Ground.transform.GetChild(0).gameObject;
        assignground.AddComponent<rotatecube>().enabled = false;
        manageui = GameObject.FindGameObjectWithTag("manageui");
        manageui.TryGetComponent(out manageuiScript);
        textPercentage = new List<Text>();
        buttonsColor = new List<GameObject>();
        progressbar = manageuiScript.progressbar;
        for (int i = 0; i < manageuiScript.textcolor.Count; i++)
        {
            textPercentage.Add(manageuiScript.textcolor[i].GetComponent<Text>());
        }
        for (int j = 0; j < manageuiScript.ButtonScript.Length; j++)
        {
            buttonsColor.Add(manageuiScript.ButtonScript[j].gameObject);
        }
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(106f / 255f, 106f / 255f, 106f / 255f);
        listNameOfAllColors = new List<string>();
        filloutColorsOfImages();
        SetColorsToAllObjects();
        ballsSum = ballsCount * spawnerPositions.Length;
        detector = GameObject.FindGameObjectWithTag("detector");
        detector.TryGetComponent(out _signalGuardScript);
        pipecolor.TryGetComponent(out customrenderer);
        pipe = GameObject.FindGameObjectWithTag("pipe");

        pipe.TryGetComponent(out _pipeMechanicsScript);
        ListBallsColor = new List<string>();
        listTempPosition = new List<GameObject>(spawnerPositions);
        ListOfDifferentPositions = new List<GameObject>();
        getColors();
        spawnInaDifferentColorPlace();
        StartCoroutine(Ballspawner());

    }

    IEnumerator Ballspawner()
    {
        if (InOnePlace)
        {
            int rann1 = UnityEngine.Random.Range(0, ListBallsColor.Count);
            yield return new WaitForSeconds(1f);
            for (int i = 0; i < ballsCount; i++)
            {
                for (int j = 0; j < ListBallsColor.Count; j++)
                {
                    Vector3 tmp = ListOfDifferentPositions[rann1].transform.position;
                    tmp.x += UnityEngine.Random.Range(-.01f, .01f);
                    tmp.z += UnityEngine.Random.Range(-.01f, .01f);
                    GameObject obj = Instantiate(BallPrefab[UnityEngine.Random.Range(0, BallPrefab.Length)], tmp, Quaternion.identity);
                    BeadManager customballs;
                    obj.TryGetComponent(out customballs);
                    customballs.BeadColor = ListBallsColor[j];
                    obj.TryGetComponent(out customeMeshRenderer);
                    customeMeshRenderer.material = getMaterial(ListBallsColor[j]);

                    yield return new WaitForSeconds(.1f);
                }
            }

            yield return new WaitForSeconds(1f);
            pipecolor.TryGetComponent(out customeMeshRenderer);
            customeMeshRenderer.enabled = true;
            int rdm = UnityEngine.Random.Range(0, ListBallsColor.Count);
            _signalGuardScript.DetectorColor = ListBallsColor[rdm];
            ringColor.TryGetComponent(out customeMeshRenderer);
            customeMeshRenderer.material = getMaterial(ListBallsColor[rdm]);
            pipecolor.TryGetComponent(out customrenderer);
            Material[] mats = customrenderer.materials;
            mats[1] = getMaterial(ListBallsColor[rdm]);
            pipecolor.TryGetComponent(out customeMeshRenderer);
            customeMeshRenderer.materials = mats;
            ringColor.SetActive(true);
            manageuiScript.FirstActiveButton(ListBallsColor[rdm]);
        }
        else if (RandomAll)
        {
            yield return new WaitForSeconds(1f);
            for (int i = 0; i < ballsCount; i++)
            {
                for (int j = 0; j < ListBallsColor.Count; j++)
                {
                    int rann = UnityEngine.Random.Range(0, ListBallsColor.Count);
                    Vector3 tmp = ListOfDifferentPositions[rann].transform.position;
                    tmp.x += UnityEngine.Random.Range(-.01f, .01f);
                    tmp.z += UnityEngine.Random.Range(-.01f, .01f);
                    GameObject obj = Instantiate(BallPrefab[UnityEngine.Random.Range(0, BallPrefab.Length)], tmp, Quaternion.identity);
                    BeadManager customballs;
                    obj.TryGetComponent(out customballs);
                    customballs.BeadColor = ListBallsColor[j];
                    obj.TryGetComponent(out customeMeshRenderer);
                    customeMeshRenderer.material = getMaterial(ListBallsColor[j]);
                    yield return new WaitForSeconds(.1f);
                }
            }
            yield return new WaitForSeconds(1f);
            pipecolor.TryGetComponent(out customeMeshRenderer);
            customeMeshRenderer.enabled = true;
            int rdm = UnityEngine.Random.Range(0, ListBallsColor.Count);
            _signalGuardScript.DetectorColor = ListBallsColor[rdm];
            ringColor.TryGetComponent(out customeMeshRenderer);
            customeMeshRenderer.material = getMaterial(ListBallsColor[rdm]);
            pipecolor.TryGetComponent(out customrenderer);
            Material[] mats = customrenderer.materials;
            mats[1] = getMaterial(ListBallsColor[rdm]);
            pipecolor.TryGetComponent(out customeMeshRenderer);
            customeMeshRenderer.materials = mats;
            ringColor.SetActive(true);
            manageuiScript.FirstActiveButton(ListBallsColor[rdm]);
        }
        else
        {
            yield return new WaitForSeconds(1f);
            for (int i = 0; i < ballsCount; i++)
            {
                for (int j = 0; j < ListBallsColor.Count; j++)
                {
                    Vector3 tmp = ListOfDifferentPositions[j].transform.position;
                    tmp.x += UnityEngine.Random.Range(-.01f, .01f);
                    tmp.z += UnityEngine.Random.Range(-.01f, .01f);
                    GameObject obj = Instantiate(BallPrefab[UnityEngine.Random.Range(0, BallPrefab.Length)], tmp, Quaternion.identity);
                    BeadManager customballs;
                    obj.TryGetComponent(out customballs);
                    customballs.BeadColor = ListBallsColor[j];
                    obj.TryGetComponent(out customeMeshRenderer);
                    customeMeshRenderer.material = getMaterial(ListBallsColor[j]);
                }
                yield return new WaitForSeconds(.15f);
            }
            yield return new WaitForSeconds(1f);
            pipecolor.TryGetComponent(out customeMeshRenderer);
            customeMeshRenderer.enabled = true;
            int rdm = UnityEngine.Random.Range(0, ListBallsColor.Count);
            _signalGuardScript.DetectorColor = ListBallsColor[rdm];
            ringColor.TryGetComponent(out customeMeshRenderer);
            customeMeshRenderer.material = getMaterial(ListBallsColor[rdm]);
            pipecolor.TryGetComponent(out customrenderer);
            Material[] mats = customrenderer.materials;
            mats[1] = getMaterial(ListBallsColor[rdm]);
            pipecolor.TryGetComponent(out customeMeshRenderer);
            customeMeshRenderer.materials = mats;
            ringColor.SetActive(true);
            manageuiScript.FirstActiveButton(ListBallsColor[rdm]);
        }
        assignground.GetComponent<rotatecube>().enabled = true;
    }

    public void getColors()
    {
        foreach (var spawner in spawnerPositions)
        {
            spawner.TryGetComponent(out OriginPattern mycustonspawn);
            ListBallsColor.Add(mycustonspawn.spawnerPlaceColor);
        }
    }

    public void spawnInaDifferentColorPlace()
    {
        for (int i = 0; i < ListBallsColor.Count; i++)
        {
            foreach (var color in listTempPosition)
            {
                color.TryGetComponent(out OriginPattern mypattern);
                if (i == ListBallsColor.Count - 1 && (ListBallsColor.Count) % 2 == 1)
                {
                    ListOfDifferentPositions.Add(color);
                    listTempPosition.Remove(color);
                    break;
                }
                else if (ListBallsColor[i] != mypattern.spawnerPlaceColor)
                {
                    ListOfDifferentPositions.Add(color);
                    listTempPosition.Remove(color);
                    Invoke(nameof(Beadsoundplay), 3f);
                    break;
                }
            }
        }
    }

    private void Beadsoundplay()
    {        
        SoundManager.instance.Play("balldrop");
    }

    public Material getMaterial(string name)
    {
        Material mat = null;
        foreach (var m in BallMaterials)
        {
            if (m.name == name)
            {
                mat = m;
                break;
            }
        }

        return mat;
    }
    public int getIndexOfMatrial(Material mat)
    {
        int index = Array.IndexOf(BallMaterials, mat);
        return index;
    }
    public void Changecolor(string clr)
    {
        _signalGuardScript.DetectorColor = clr;
        ringColor.TryGetComponent(out customeMeshRenderer);
        customeMeshRenderer.material = getMaterial(clr);
        pipecolor.TryGetComponent(out customrenderer);
        Material[] mats = customrenderer.materials;
        mats[1] = getMaterial(clr);
        pipecolor.TryGetComponent(out customeMeshRenderer);
        customeMeshRenderer.materials = mats;
    }

    public IEnumerator WinChecker()
    {
        yield return new WaitForSeconds(1f);
        countAllBallsInBowls++;
        float percentage = ((float)countAllBallsInBowls / (float)ballsSum);
        progressbar.fillAmount = percentage;
        int progrss = (int)percentage * 100;     
        if (countAllBallsInBowls == ballsSum && GameWon == true)
        {
            Debug.Log(GameWon);

            _pipeMechanicsScript.GameRun = false;
            CustomInputModule.BlockInput = false;

            pipe.SetActive(false);

            GameWon = false;

            StartCoroutine(manageuiScript.WinPanel());
            assignground.GetComponent<rotatecube>().enabled = false;
        }
    }

    public void DecreaseAmoutProgrress()
    {
        countAllBallsInBowls--;
        float percentage = ((float)countAllBallsInBowls / (float)ballsSum);
        progressbar.fillAmount = percentage;
        int progrss = (int)percentage * 100;
    }

    public Vector3 RetunBalls(string clrName)
    {
        Vector3 temp = new Vector3();
        for (int i = 0; i < spawnerPositions.Length; i++)
        {
            spawnerPositions[i].TryGetComponent(out OriginPattern myspawner);
            if (clrName != myspawner.spawnerPlaceColor)
            {
                temp = spawnerPositions[i].transform.position;
                break;
            }
        }
        return temp;
    }

    public void SetColorsToAllObjects()
    {
        if (shape != null)
        {
            shape.TryGetComponent(out Renderer customshape);
            Material[] mats = customshape.materials;

            for (int i = 0; i < NameOfColors.Length; i++)
            {
                //buttons
                Image myImage;
                buttonsColor[i].TryGetComponent(out myImage);
                myImage.color = ListImagecolors[getIndexOfMatrial(getMaterial(NameOfColors[i]))];
                ChangeColorButton customchangecolor;
                buttonsColor[i].TryGetComponent(out customchangecolor);
                customchangecolor.ButtonColor = NameOfColors[i];
                //colliders
                SpecifyCollider sepratecollider;
                coliddersColor[i].TryGetComponent(out sepratecollider);
                sepratecollider.colliderColor = NameOfColors[i];
                sepratecollider.PercentageText = textPercentage[i];
                //spawners
                OriginPattern myspawner;
                spawnerPositions[i].TryGetComponent(out myspawner);
                myspawner.spawnerPlaceColor = NameOfColors[i];
                //shape
                if (shape.tag == "shape4")
                {
                    mats[i] = getMaterial(NameOfColors[i]);
                }
                else if (mats.Length == 3 || mats.Length == 4 || mats.Length == 5)
                {
                    mats[i + 1] = getMaterial(NameOfColors[i]);
                }               
            }
            shape.TryGetComponent(out customeMeshRenderer);
            customeMeshRenderer.materials = mats;
        }
        else
        {
            Material[][] mats = new Material[shapesN2.Length][];
            for (int i = 0; i < shapesN2.Length; i++)
            {
                Renderer customsrenderer;
                shapesN2[i].TryGetComponent(out customsrenderer);
                mats[i] = customsrenderer.materials;
            }
            for (int i = 0; i < shapesN2.Length; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    /*print(mats[i][j].name);*/
                }
            }
            for (int i = 0; i < NameOfColors.Length; i++)
            {
                //buttons
                Image myimage;
                buttonsColor[i].TryGetComponent(out myimage);
                myimage.color = ListImagecolors[getIndexOfMatrial(getMaterial(NameOfColors[i]))];
                ChangeColorButton customchangecolor;
                buttonsColor[i].TryGetComponent(out customchangecolor);
                customchangecolor.ButtonColor = NameOfColors[i];
                //colliders
                SpecifyCollider mycustomcollider;
                coliddersColor[i].TryGetComponent(out mycustomcollider);
                mycustomcollider.colliderColor = NameOfColors[i];
                mycustomcollider.PercentageText = textPercentage[i];
                //spawners
                OriginPattern Customspawner;
                spawnerPositions[i].TryGetComponent(out Customspawner);
                Customspawner.spawnerPlaceColor = NameOfColors[i];
                //shape  
                for (int j = 0; j < 2; j++)
                {
                    mats[i][j] = getMaterial(NameOfColors[i]);
                }
            }
            for (int i = 0; i < shapesN2.Length; i++)
            {
                shapesN2[i].TryGetComponent(out customeMeshRenderer);
                customeMeshRenderer.materials = mats[i];
            }

        }

        pipecolor.GetComponent<MeshRenderer>().material = gameplaytomenu.Instance.assignedpipematerial;
        if (shape != null && manageuiScript.fourcanvas == false)
            shape.GetComponent<MeshRenderer>().material = gameplaytomenu.Instance.assignedtubmaterial;

    }
    public void filloutColorsOfImages()
    {
        ListImagecolors = new List<Color>();
        for (int i = 0; i < BallMaterials.Length; i++)
        {
            ListImagecolors.Add(BallMaterials[i].color);
        }
    }
    public void randomLevels()
    {
        if (RandomLevels)
        {
            foreach (var mat in BallMaterials)
            {
                listNameOfAllColors.Add(mat.name);
            }
            int rn = UnityEngine.Random.Range(0, NameOfColors.Length);
            if (rn == 0)
            {
                RandomAll = true;
            }
            else if (rn == 2)
            {
                InOnePlace = true;
            }
            int randomBead = UnityEngine.Random.Range(0, BeadSortGameManager.instant.beads.Length);
            if (BallPrefab.Length == 1)
            {
                BallPrefab[0] = BeadSortGameManager.instant.beads[randomBead] as GameObject;
            }
            else if (BallPrefab.Length == 2)
            {
                BallPrefab[0] = BeadSortGameManager.instant.beads[0] as GameObject;
                BallPrefab[1] = BeadSortGameManager.instant.beads[1] as GameObject;
            }
            for (int i = 0; i < NameOfColors.Length; i++)
            {
                int rand = UnityEngine.Random.Range(0, listNameOfAllColors.Count);
                NameOfColors[i] = listNameOfAllColors[rand];
                listNameOfAllColors.RemoveAt(rand);
            }
            ballsCount = UnityEngine.Random.Range(20, 40);
        }
    }
    public void backbutton()
    {
        SceneManager.LoadScene(0);
    }
}