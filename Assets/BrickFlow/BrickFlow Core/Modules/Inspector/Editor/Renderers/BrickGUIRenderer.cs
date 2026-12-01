using UnityEditor;

namespace BrickFlow
{
    public abstract class BrickGUIRenderer
    {
        public const int ORDER_NON_SERIALIZED = -1;
        public const int ORDER_METHOD = 10000;
        public const int ORDER_HELP_BUTTON = 11000;

        public int Order { get; protected set; }
        public bool IsVisible { get; protected set; } = true;

        public BrickTabAttribute BrickTabAttribute { get; protected set; }
        public BrickGroupAttribute BrickGroupAttribute { get; protected set; }

        public abstract void OnGUI();

        public virtual void OnGUIChanged() { }

        protected void DrawInfoBox(string infoText, BrickInfoBoxType infoBoxType)
        {
            switch (infoBoxType)
            {
                case BrickInfoBoxType.Normal:
                    EditorGUILayout.HelpBox(infoText, MessageType.Info);
                    break;

                case BrickInfoBoxType.Warning:
                    EditorGUILayout.HelpBox(infoText, MessageType.Warning);
                    break;

                case BrickInfoBoxType.Error:
                    EditorGUILayout.HelpBox(infoText, MessageType.Error);
                    break;
            }
        }
    }
}