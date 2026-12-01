using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow
{
    [CustomEditor(typeof(BrickUIController))]
    public class BrickUIControllerEditor : Editor
    {
        [InitializeOnLoadMethod]
        public static void CheckCanvasSize()
        {
#if UNITY_6000_0_OR_NEWER
            BrickUIController uiController = FindFirstObjectByType<BrickUIController>();
#else
            BrickUIController uiController = FindObjectOfType<BrickUIController>();
#endif

            if (uiController != null)
            {
                CanvasScaler canvasScaler = uiController.gameObject.GetComponent<CanvasScaler>();
                canvasScaler.matchWidthOrHeight = BrickUIUtils.IsWideScreen(Camera.main) ? 1 : 0;
            }
        }

        [MenuItem("CONTEXT/BrickUIController/Create Canvas")]
        public static void CreateNewCanvas(MenuCommand menuCommand)
        {
            BrickUIController uiController = (BrickUIController)menuCommand.context;

            // Create a custom game object
            GameObject canvasObject = new GameObject("UI Custom Canvas");
            canvasObject.transform.SetParent(uiController.transform);
            canvasObject.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            canvasObject.layer = LayerMask.NameToLayer("UI");

            RectTransform canvasRectTransform = canvasObject.AddComponent<RectTransform>();
            canvasRectTransform.anchorMin = new Vector2(0, 0);
            canvasRectTransform.anchorMax = new Vector2(1.0f, 1.0f);
            canvasRectTransform.sizeDelta = Vector2.zero;

            canvasObject.AddComponent<Canvas>();
            canvasObject.AddComponent<GraphicRaycaster>();

            // Register the creation in the undo system
            Undo.RegisterCreatedObjectUndo(canvasObject, "Create " + canvasObject.name);

            Selection.activeObject = canvasObject;
        }
    }
}
