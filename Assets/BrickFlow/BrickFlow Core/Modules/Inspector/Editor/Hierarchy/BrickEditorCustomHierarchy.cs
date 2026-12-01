using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BrickFlow
{
    [InitializeOnLoad]
    public static class BrickEditorCustomHierarchy
    {
        public static Dictionary<int, Texture> hierarchyTextures;

        private static BrickEditorData editorData;

        private static int dataLoadAttempt = 0;

        static BrickEditorCustomHierarchy()
        {
            LoadEditorData();
        }

        private static void LoadEditorData()
        {
            if (editorData != null)
            {
                return;
            }

            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += LoadEditorData;

                return;
            }

            editorData = BrickEditorUtils.GetAsset<BrickEditorData>();

            if (editorData != null)
            {
                hierarchyTextures = new Dictionary<int, Texture>();

                BrickEditorData.HierarchyItem[] hierarchyIcons = editorData.HierarchyIcons;
                foreach (BrickEditorData.HierarchyItem hierarchyIcon in hierarchyIcons)
                {
                    int hash = hierarchyIcon.Name.GetHashCode();
                    if (!hierarchyTextures.ContainsKey(hash))
                    {
                        hierarchyTextures.Add(hash, hierarchyIcon.Texture);
                    }
                }

                EditorApplication.hierarchyWindowItemOnGUI -= HighlightItems;
                //EditorApplication.hierarchyWindowItemOnGUI += HighlightItems; 
                
                PrefabStage.prefabStageClosing += OnPrefabStageClosing;
            }
            else
            {
                dataLoadAttempt++;

                if (dataLoadAttempt <= 10)
                {
                    EditorApplication.delayCall += LoadEditorData;
                }
            }
        }

        private static void OnPrefabStageClosing(PrefabStage stage)
        {
            BrickHierarchy.ClearHierarchies();
        }

        private static void HighlightItems(int instanceID, Rect selectionRect)
        {
            if (!BrickCoreEditor.UseHierarchyIcons)
            {
                BrickHierarchy.ClearHierarchies();

                return;
            }

            BrickHierarchy hierarchy = BrickHierarchy.GetLastHierarchy();
            hierarchy.DrawElementGUI(instanceID, selectionRect);
        }

        public static Texture GetTexture(UnityEngine.Object hierarchyObject)
        {
            int instanceID = hierarchyObject.name.GetHashCode();

            if (hierarchyTextures.ContainsKey(instanceID))
            {
                return hierarchyTextures[instanceID];
            }

            return AssetPreview.GetMiniThumbnail(hierarchyObject);
        }
    }
}
