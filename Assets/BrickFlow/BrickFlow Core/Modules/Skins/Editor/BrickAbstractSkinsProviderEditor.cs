using UnityEditor;
using UnityEngine;

namespace BrickFlow
{
    [CustomEditor(typeof(BrickAbstractSkinDatabase), true)]
    public class BrickAbstractSkinsProviderEditor : BrickCustomInspector
    {
        private BrickSkinController skinsController;
        private bool isRegistered;

        protected override void OnEnable()
        {
            base.OnEnable();

            BrickAbstractSkinDatabase database = (BrickAbstractSkinDatabase)target;

            BrickEditorSkinsProvider.AddDatabase(database);

#if UNITY_6000_0_OR_NEWER
            skinsController = GameObject.FindFirstObjectByType<BrickSkinController>();
#else
            skinsController = GameObject.FindObjectOfType<BrickSkinController>();
#endif

            if(skinsController != null && skinsController.Handler != null)
            {
                isRegistered = skinsController.Handler.HasSkinsProvider(database);
            }
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            if(skinsController != null)
            {
                if (!isRegistered)
                {
                    GUILayout.Space(12);

                    EditorGUILayout.BeginVertical();

                    EditorGUILayout.HelpBox("This database isn't linked to SkinsController", MessageType.Warning);

                    if (GUILayout.Button("Add to Skins Handler"))
                    {
                        SerializedObject skinsHandlerSerializedObject = new SerializedObject(skinsController);

                        skinsHandlerSerializedObject.Update();

                        SerializedProperty handlerProperty = skinsHandlerSerializedObject.FindProperty("handler");

                        SerializedProperty providersProperty = handlerProperty.FindPropertyRelative("skinProviders");
                        int index = providersProperty.arraySize;

                        providersProperty.arraySize = index + 1;

                        SerializedProperty providerProperty = providersProperty.GetArrayElementAtIndex(index);
                        providerProperty.objectReferenceValue = target;

                        skinsHandlerSerializedObject.ApplyModifiedProperties();

                        isRegistered = true;
                    }

                    EditorGUILayout.EndVertical();
                }
            }
        }
    }
}
