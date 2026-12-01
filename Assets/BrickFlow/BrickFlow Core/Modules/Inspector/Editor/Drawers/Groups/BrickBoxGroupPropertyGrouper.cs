using UnityEngine;

namespace BrickFlow
{
    [BrickPropertyGrouper(typeof(BrickBoxGroupAttribute))]
    public class BrickBoxGroupPropertyGrouper : BrickPropertyGrouper
    {
        public override void BeginGroup(BrickCustomInspector editor, string groupID, string label)
        {
            BrickEditorGUILayoutCustom.BeginBoxGroup(label);
        }

        public override void EndGroup()
        {
            BrickEditorGUILayoutCustom.EndBoxGroup();
        }
    }
}
