using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BrickFlow
{
    public class BrickPagePrefabModificationProcessor : AssetModificationProcessor
    {
        private const string PREFAB_ENDING = ".prefab";

        private static bool busy;

        private static string[] OnWillSaveAssets(string[] paths)
        {
            if (Application.isBatchMode) return paths;
            if (busy) return paths;

            try
            {
                busy = true;

                foreach (string path in paths)
                {
                    if (path.EndsWith(PREFAB_ENDING))
                    {
                        PrefabStage stage = PrefabStageUtility.GetCurrentPrefabStage();
                        if (stage != null && string.Equals(stage.assetPath, path, System.StringComparison.OrdinalIgnoreCase))
                            continue;

                        GameObject root = null;
                        try
                        {
                            root = PrefabUtility.LoadPrefabContents(path);
                            if (root == null) continue;

                            BrickUIPage page = root.GetComponent<BrickUIPage>();
                            if (page == null) continue;

                            if(page.OnPrefabSaving())
                            {
                                PrefabUtility.SaveAsPrefabAsset(root, path);
                            }
                        }
                        finally
                        {
                            if (root != null)
                                PrefabUtility.UnloadPrefabContents(root);
                        }
                    }
                }
            }
            finally
            {
                busy = false;
            }

            return paths;
        }
    }
}
