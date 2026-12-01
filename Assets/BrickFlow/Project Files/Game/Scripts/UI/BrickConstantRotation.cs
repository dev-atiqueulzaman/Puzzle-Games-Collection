using UnityEngine;

namespace BrickFlow
{
    public class BrickConstantRotation : MonoBehaviour, BrickIUIPageElement
    {
        [SerializeField] Vector3 rotationSpeed = new Vector3(0, 0, 100);

        public void Init(BrickUIPage page)
        {

        }

        public void OnPageStateChanged(bool state)
        {
            enabled = state;
        }

        private void Update()
        {
            transform.Rotate(rotationSpeed * Time.unscaledDeltaTime);
        }
    }
}
