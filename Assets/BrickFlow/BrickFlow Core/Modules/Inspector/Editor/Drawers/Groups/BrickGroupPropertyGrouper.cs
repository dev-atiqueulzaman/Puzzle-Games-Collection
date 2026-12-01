using UnityEditor;

namespace BrickFlow
{
    [BrickPropertyGrouper(typeof(BrickGroupAttribute))]
    public class BrickGroupPropertyGrouper : BrickPropertyGrouper
    {
        public override void BeginGroup(BrickCustomInspector editor, string groupID, string label)
        {
            EditorGUILayout.BeginVertical();
        }

        public override void EndGroup()
        {
            EditorGUILayout.EndVertical();
        }
    }
}
