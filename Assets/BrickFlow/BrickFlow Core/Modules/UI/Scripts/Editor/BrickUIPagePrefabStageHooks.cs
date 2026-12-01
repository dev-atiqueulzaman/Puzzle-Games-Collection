using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BrickFlow
{
    [InitializeOnLoad]
    public static class BrickUIPagePrefabStageHooks
    {
        static BrickUIPagePrefabStageHooks()
        {
            // Fire before Unity saves the open prefab in Prefab Mode
            PrefabStage.prefabSaving += OnPrefabStageSaving;
        }

        private static void OnPrefabStageSaving(GameObject root)
        {
            if (root == null) return;

            // If you have exactly one BrickUIPage at the root:
            BrickUIPage page = root.GetComponent<BrickUIPage>();
            if (page == null) return;

            if (page.OnPrefabSaving())
            {
                EditorUtility.SetDirty(page);
                EditorSceneManager.MarkSceneDirty(root.scene);
            }
        }
    }
}
