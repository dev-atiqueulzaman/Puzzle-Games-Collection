using UnityEngine;

namespace BrickFlow
{
    [CreateAssetMenu(fileName = "Dev Panel Settings", menuName = "Data/Core/Dev Panel Settings")]
    public class BrickDevPanelSettings : ScriptableObject
    {
        [SerializeField] bool isEnabled = true;
        public bool IsEnabled => isEnabled;
    }
}
