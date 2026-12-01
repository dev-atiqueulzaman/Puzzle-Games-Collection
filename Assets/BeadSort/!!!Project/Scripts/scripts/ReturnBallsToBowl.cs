using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReturnBallsToBowl : MonoBehaviour
{
    bool Isout , isreached;
    GameObject controlegm;
    GameDirector controlegmScript;
    Vector3 pos;

    private void Start()
    {
        
        controlegm = GameObject.FindGameObjectWithTag("controlegame");
        controlegm.TryGetComponent(out controlegmScript);
        /*controlegmScript = GameController.GetComponent<GameDirector>();*/
    }

    private void Update()
    {
        if (Isout)
        {
            transform.position = Vector3.MoveTowards(transform.position, pos , 10 * Time.deltaTime);

            if (Vector3.Distance(transform.position, pos) <= .2f && !isreached)
            {
                isreached = true;
            }

        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "bead" && !Isout)
        {
            BeadManager mybeads;
            collision.gameObject.TryGetComponent(out mybeads);
            pos = controlegmScript.RetunBalls(mybeads.BeadColor);
            Isout = true;
        }
    }
}
