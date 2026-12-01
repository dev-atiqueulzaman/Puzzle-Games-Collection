using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickEditorColorData
    {
        [SerializeField] BrickBlockColor type;
        [SerializeField] Color color;
    }
}