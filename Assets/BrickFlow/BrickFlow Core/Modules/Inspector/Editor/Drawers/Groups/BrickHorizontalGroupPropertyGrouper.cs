using UnityEditor;

namespace BrickFlow
{
    [BrickPropertyGrouper(typeof(BrickHorizontalGroupAttribute))]
    public class BrickHorizontalGroupPropertyGrouper : BrickPropertyGrouper
    {
        public override void BeginGroup(BrickCustomInspector editor, string groupID, string label)
        {
            EditorGUILayout.BeginHorizontal();
        }

        public override void EndGroup()
        {
            EditorGUILayout.EndHorizontal();
        }
    }
}
