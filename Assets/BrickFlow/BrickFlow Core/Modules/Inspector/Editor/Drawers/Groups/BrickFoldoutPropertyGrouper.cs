using UnityEditor;

namespace BrickFlow
{
    [BrickPropertyGrouper(typeof(BrickFoldoutAttribute))]
    public class BrickFoldoutPropertyGrouper : BrickPropertyGrouper
    {
        public override void BeginGroup(BrickCustomInspector editor, string groupID, string label)
        {
            BrickEditorFoldoutBool foldoutBool = editor.GetFoldout(groupID);

            foldoutBool.Value = EditorGUILayout.Foldout(foldoutBool.Value, !string.IsNullOrEmpty(label) ? label : groupID, true);

            EditorGUI.indentLevel++;

        }

        public override void EndGroup()
        {
            EditorGUI.indentLevel--;
        }

        public override bool DrawRenderers(BrickCustomInspector editor, string groupID) => editor.GetFoldout(groupID).Value;
    }
}
