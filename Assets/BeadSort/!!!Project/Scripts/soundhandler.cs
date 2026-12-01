using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class soundhandler : MonoBehaviour
{  
    public void ButtonsClick_sounds()
    {
        SoundManager.instance.Play("Menuclick");
    }
}