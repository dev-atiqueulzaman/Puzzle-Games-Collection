using UnityEngine;

namespace BrickFlow
{
    [RequireComponent(typeof(Camera))]
    public class BrickCameraController : MonoBehaviour
    {
        [SerializeField] Vector3 oFFSET;
        [SerializeField] float sIDEOFFSET = 0.5f;
        [SerializeField] float yOFFSET= 12;

        public void REPOSITION(Vector3 targetPosition, Vector3 levelSize)
        {
            Camera camera = GetComponent<Camera>();

            float distanceToTarget = Vector3.Distance(transform.position, targetPosition);
            float frustumHeight = 2.0f * distanceToTarget * Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float frustumWidth = frustumHeight * camera.aspect;

            float levelWidth = levelSize.x + sIDEOFFSET;
            float levelHeight = levelSize.z + yOFFSET;

            float distanceMultiplier = Mathf.Max(levelWidth / frustumWidth, levelHeight / frustumHeight);

            transform.position = targetPosition + (oFFSET * distanceMultiplier);
        }
    }
}