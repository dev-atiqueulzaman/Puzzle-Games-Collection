using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickTutorialBaseSave : BrickISaveObject
    {
        public bool isActive;
        public bool isFinished;

        public int progress;

        public void Flush()
        {

        }
    }
}