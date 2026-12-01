using UnityEditor;
using UnityEngine;

namespace BrickFlow
{
    public sealed class BrickHelpButtonGUIRenderer : BrickGUIRenderer
    {
        private BrickHelpButtonAttribute helpButtonAttribute;

        private GUIContent buttonContent;

        public BrickHelpButtonGUIRenderer(BrickHelpButtonAttribute helpButtonAttribute)
        {
            this.helpButtonAttribute = helpButtonAttribute;

            Order = BrickGUIRenderer.ORDER_HELP_BUTTON;

            buttonContent = new GUIContent(helpButtonAttribute.Name, BrickEditorCustomStyles.GetIcon("icon_link"), helpButtonAttribute.URL);
        }

        public override void OnGUI()
        {
            if (GUILayout.Button(buttonContent, BrickEditorCustomStyles.button, GUILayout.Height(22)))
            {
                Application.OpenURL(helpButtonAttribute.URL);
            }
        }
    }
}