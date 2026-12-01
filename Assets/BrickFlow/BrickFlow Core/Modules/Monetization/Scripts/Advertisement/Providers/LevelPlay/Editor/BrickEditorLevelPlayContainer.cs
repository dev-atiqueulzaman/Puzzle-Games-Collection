using UnityEngine;
using UnityEditor;

namespace BrickFlow
{
    public class BrickEditorLevelPlayContainer : BrickEditorAdsContainer
    {
        public BrickEditorLevelPlayContainer(string containerName, string propertyName) : base(containerName, propertyName)
        {
        }

        protected override void SpecialButtons()
        {
            GUILayout.Space(8);

            if (GUILayout.Button("Getting Started Guide", BrickEditorCustomStyles.button))
            {
                Application.OpenURL(@"https://docs.unity.com/en-us/grow/levelplay/sdk/unity/get-started");
            }

            if (GUILayout.Button("Integration Testing", BrickEditorCustomStyles.button))
            {
                Application.OpenURL(@"https://docs.unity.com/en-us/grow/levelplay/sdk/unity/integration-test-suite");
            }

            GUILayout.Space(8);

            EditorGUILayout.HelpBox("Tested with LevelPlay v9.1.0", MessageType.Info);
        }
    }
}