using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace BrickFlow
{
    public class BrickWebGLPreBuildCheck : IPreprocessBuildWithReport
    {
        public int callbackOrder => int.MaxValue;

        public void OnPreprocessBuild(BuildReport report)
        {
#if UNITY_WEBGL
            BrickProjectInitSettings projectInitSettings = BrickEditorUtils.GetAsset<BrickProjectInitSettings>();
            if (projectInitSettings == null)
                return;

            BrickSaveInitModule saveInitModule = projectInitSettings.GetModule<BrickSaveInitModule>();
            if (saveInitModule == null)
                return;

            SerializedObject serializedObject = new SerializedObject(saveInitModule);
            SerializedProperty prefixProperty = serializedObject.FindProperty("webGLPrefix");

            if (!string.IsNullOrEmpty(prefixProperty.stringValue))
                return;

            // Generate a unique prefix based on the current time
            string uniquePrefix = $"build_{DateTime.UtcNow:yyyyMMdd_HHmmss}";

            serializedObject.Update();
            prefixProperty.stringValue = uniquePrefix;
            serializedObject.ApplyModifiedProperties(); 
            
            EditorUtility.SetDirty(saveInitModule);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

#endif
        }
    }
}