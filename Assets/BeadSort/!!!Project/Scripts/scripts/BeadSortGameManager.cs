using UnityEngine;

public class BeadSortGameManager : MonoBehaviour
{
    public GameObject[] beads;
    static public BeadSortGameManager instant;

    private void Awake()
    {
        if (instant != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instant = this;
            DontDestroyOnLoad(gameObject);
        }      
    }
}