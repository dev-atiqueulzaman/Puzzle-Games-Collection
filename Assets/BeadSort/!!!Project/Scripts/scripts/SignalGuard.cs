using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SignalGuard : MonoBehaviour
{
    public string DetectorColor;
    public GameObject[] ballsPosition;
    public List<GameObject> listPositionEmpty;
    public List<GameObject> listBallInPipe;
    Color newcolor;
    Material existingcolor;
    MeshRenderer ballmaterial;

    void Start()
    {
        ballsPosition = GameObject.FindGameObjectsWithTag("ballposition");
        listPositionEmpty = new List<GameObject>(ballsPosition);
        listBallInPipe = new List<GameObject>();
    }

    public void ResetBallsInPipes()
    {
        foreach (var ball in listBallInPipe)
        {
            BeadManager mycustombead;
            ball.TryGetComponent(out mycustombead);
            MeshRenderer mymeshrenderer;
            ball.TryGetComponent(out mymeshrenderer);
            Rigidbody rb;
            ball.TryGetComponent(out rb);
            mycustombead.TryGetComponent(out mymeshrenderer);
            existingcolor = mymeshrenderer.material;
            mycustombead.speed = 5f;
            mycustombead.IsReached = false;
            mycustombead.IsMagnet = false;
            rb.isKinematic = false;
            mycustombead.pos = null;
            rb.linearVelocity = Vector3.down * 5f;
        }
        listPositionEmpty.Clear();
        listPositionEmpty = new List<GameObject>(ballsPosition);
        listBallInPipe.Clear();
    }

    public void addToPipelist(GameObject go)
    {
        listBallInPipe.Add(go);
    }

    public void AddPosition(GameObject go)
    {
        listPositionEmpty.Add(go);
    }

    public GameObject GetPosition()
    {
        GameObject temp = listPositionEmpty[Random.Range(0, listPositionEmpty.Count - 1)];
        deletePosition(temp);
        return temp;
    }

    public void deletePosition(GameObject go)
    {
        listPositionEmpty.Remove(go);
    }
}