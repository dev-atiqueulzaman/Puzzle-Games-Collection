using UnityEditor;
using UnityEngine;

namespace BrickFlow
{
    public class BrickLabelWidthScope : GUI.Scope
    {
        private readonly float defaultWidth;

        public BrickLabelWidthScope(float width)
        {
            defaultWidth = EditorGUIUtility.labelWidth;

            EditorGUIUtility.labelWidth = width;
        }

        protected override void CloseScope()
        {
            EditorGUIUtility.labelWidth = defaultWidth;
        }
    }
}