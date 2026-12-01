using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GetLocalizedPrice : MonoBehaviour
{
    public Text priceText;
    public int productIndex;
    // Start is called before the first frame update
    void Start()
    {
        //priceText.text = Purchaser.instance.InappPrice[productIndex].ToString();
    }

}
