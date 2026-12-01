using UnityEngine;
using UnityEditor;
using System.IO;

namespace BrickFlow
{
    [CustomEditor(typeof(BrickCurrencyInitModule))]
    public class BrickCurrencyInitModuleEditor : BrickInitModuleEditor
    {
        public override void OnCreated()
        {
            BrickCurrencyDatabase currenciesDatabase = BrickEditorUtils.GetAsset<BrickCurrencyDatabase>();
            if (currenciesDatabase == null)
            {
                currenciesDatabase = (BrickCurrencyDatabase)ScriptableObject.CreateInstance<BrickCurrencyDatabase>();
                currenciesDatabase.name = "Currencies Database";

                string referencePath = AssetDatabase.GetAssetPath(target);
                string directoryPath = Path.GetDirectoryName(referencePath);

                // Create a unique file path for the ScriptableObject
                string assetPath = Path.Combine(directoryPath, currenciesDatabase.name + ".asset");
                assetPath = AssetDatabase.GenerateUniqueAssetPath(assetPath);

                // Save the ScriptableObject to the determined path
                AssetDatabase.CreateAsset(currenciesDatabase, assetPath);
                AssetDatabase.SaveAssets();

                EditorUtility.SetDirty(target);
            }

            serializedObject.Update();
            serializedObject.FindProperty("currenciesDatabase").objectReferenceValue = currenciesDatabase;
            serializedObject.ApplyModifiedProperties();
        }
    }
}