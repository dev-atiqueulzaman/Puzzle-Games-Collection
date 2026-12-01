using UnityEditor;
using UnityEngine;

namespace BrickFlow
{
    [CustomPropertyDrawer(typeof(BrickOnOffAttribute))]
    public class BrickOnOffPropertyDrawer : PropertyDrawer
    {
        private static readonly string[] TOOLBAR_OPTIONS = { "On", "Off" };

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            if (property.propertyType == SerializedPropertyType.Boolean)
            {
                EditorGUI.PrefixLabel(position, label);

                BrickOnOffAttribute onOffAttribute = (BrickOnOffAttribute)attribute;
                if(onOffAttribute.IsWide)
                {
                    property.boolValue = GUI.Toolbar(new Rect(position.x + EditorGUIUtility.labelWidth, position.y, position.width - EditorGUIUtility.labelWidth, position.height), property.boolValue ? 0 : 1, TOOLBAR_OPTIONS) == 0;
                }
                else
                {
                    property.boolValue = GUI.Toolbar(new Rect(position.x + EditorGUIUtility.labelWidth, position.y, 70, position.height), property.boolValue ? 0 : 1, TOOLBAR_OPTIONS) == 0;
                }
            }
            else
            {
                string warning = "[BrickToggleAttribute] can be used only on bool fields";

                EditorGUI.HelpBox(position, warning, MessageType.Warning);

                Debug.LogWarning(warning);
            }

            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUIUtility.singleLineHeight;
        }
    }
}
