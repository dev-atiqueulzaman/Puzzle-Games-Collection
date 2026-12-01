using UnityEditor;

namespace BrickFlow
{
    [CustomEditor(typeof(BrickCoreSettings))]
    public class BrickCoreSettingsEditor : Editor
    {
        private BrickCoreSettings coreSettings;

        private void OnEnable()
        {
            coreSettings = (BrickCoreSettings)target;
        }

        public override void OnInspectorGUI()
        {
            EditorGUI.BeginChangeCheck();

            base.OnInspectorGUI();

            if (EditorGUI.EndChangeCheck())
            {
                if (coreSettings != null)
                {
                    BrickCoreEditor.ApplySettings(coreSettings);
                }
            }
        }

        [MenuItem("Window/BrickFlow Core/Core Settings", priority = 50)]
        private static void SelectSettings()
        {
            BrickCoreSettings coreSettings = BrickEditorUtils.GetAsset<BrickCoreSettings>();
            if(coreSettings != null)
            {
                Selection.activeObject = coreSettings;

                EditorGUIUtility.PingObject(coreSettings);
            }
        }
    }
}