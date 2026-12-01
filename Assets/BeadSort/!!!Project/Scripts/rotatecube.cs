using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class rotatecube : MonoBehaviour
{
    public float rotationSpeed = 10.3f;
    public float oscillationSpeed = 0.6f; 
    public float oscillationRange = 4f;
    private void Start()
    {
        GameObject bowls = GameObject.Find("Bowl 18");
        if(bowls !=null)
        {
            gameObject.GetComponent<rotatecube>().enabled = false;
        }
    }

    void Update()
    {
        
        RotateYAxis();
        OscillateZAndXRotations();
    }

    void RotateYAxis()
    {
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
    }

    void OscillateZAndXRotations()
    {
        float oscillationValue = Mathf.Sin(Time.time * oscillationSpeed) * oscillationRange;

        float xRotation = oscillationValue;
        float zRotation = oscillationValue;

        transform.rotation = Quaternion.Euler(xRotation, transform.rotation.eulerAngles.y, zRotation);
    }

}

