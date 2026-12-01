

using System;
using System.Collections;
using dotmob;
using UnityEngine;

public class Splash : MonoBehaviour
{
    private IEnumerator Start()
    {
        yield return new WaitForSeconds(1f);
        dotmob.GameManager.LoadScene("WaterSortMenu");
    }
}
