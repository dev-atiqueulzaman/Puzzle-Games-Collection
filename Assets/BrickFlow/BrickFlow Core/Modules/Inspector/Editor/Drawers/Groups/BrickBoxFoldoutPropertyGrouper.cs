namespace BrickFlow
{
    [BrickPropertyGrouper(typeof(BrickBoxFoldoutAttribute))]
    public class BrickBoxFoldoutPropertyGrouper : BrickPropertyGrouper
    {
        public override void BeginGroup(BrickCustomInspector editor, string groupID, string label)
        {
            BrickEditorFoldoutBool foldoutBool = editor.GetFoldout(groupID);

            foldoutBool.Value = BrickEditorGUILayoutCustom.BeginExpandBoxGroup(!string.IsNullOrEmpty(label) ? label : groupID, foldoutBool.Value);
        }

        public override void EndGroup()
        {
            BrickEditorGUILayoutCustom.EndBoxGroup();
        }

        public override bool DrawRenderers(BrickCustomInspector editor, string groupID) => editor.GetFoldout(groupID).Value;
    }
}
