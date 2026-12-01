using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace BrickFlow.List
{
    public abstract class BrickAbstractField
    {
        public abstract void Draw(SerializedProperty elementProperty, Rect rect, BrickCustomListStyle style);

        public abstract float GetHeight(SerializedProperty elementProperty, BrickCustomListStyle style);
    }

    public class BrickPropertyField : BrickAbstractField
    {
        protected string propertyName;
        private GUIContent customGUIContent;
        private bool useCustomGUIContent;
        public BrickPropertyField(string propertyName)
        {
            this.propertyName = propertyName;
            this.useCustomGUIContent = false;
        }

        public BrickPropertyField(string propertyName, GUIContent customGUIContent)
        {
            this.propertyName = propertyName;
            this.customGUIContent = customGUIContent;
            this.useCustomGUIContent = true;
        }

        public override void Draw(SerializedProperty elementProperty, Rect rect, BrickCustomListStyle style)
        {
            if (useCustomGUIContent)
            {
                EditorGUI.PropertyField(rect, elementProperty.FindPropertyRelative(propertyName), customGUIContent);
            }
            else
            {
                EditorGUI.PropertyField(rect, elementProperty.FindPropertyRelative(propertyName));
            }

        }

        public override float GetHeight(SerializedProperty elementProperty, BrickCustomListStyle style)
        {
            if (useCustomGUIContent)
            {
                return EditorGUI.GetPropertyHeight(elementProperty.FindPropertyRelative(propertyName), customGUIContent);
            }
            else
            {
                return EditorGUI.GetPropertyHeight(elementProperty.FindPropertyRelative(propertyName));
            }
        }
    }

    public class BrickCustomField : BrickAbstractField
    {
        public delegate void DrawCallbackDelegate(SerializedProperty elementProperty, Rect rect, BrickCustomListStyle style);
        public delegate float GetHeightCallbackDelegate(SerializedProperty elementProperty, BrickCustomListStyle style);
        public DrawCallbackDelegate drawCallbackDelegate;
        public GetHeightCallbackDelegate getHeightCallbackDelegate;

        public BrickCustomField(DrawCallbackDelegate drawCallbackDelegate, GetHeightCallbackDelegate getHeightCallbackDelegate)
        {
            this.drawCallbackDelegate = drawCallbackDelegate;
            this.getHeightCallbackDelegate = getHeightCallbackDelegate;
        }

        public override void Draw(SerializedProperty elementProperty, Rect rect, BrickCustomListStyle style)
        {
            drawCallbackDelegate?.Invoke(elementProperty, rect, style);
        }

        public override float GetHeight(SerializedProperty elementProperty, BrickCustomListStyle style)
        {
            return getHeightCallbackDelegate.Invoke(elementProperty, style);
        }
    }

    public class BrickSpace : BrickAbstractField
    {
        float height;

        public BrickSpace()
        {
            height = 8;
        }

        public BrickSpace(float height)
        {
            this.height = height;
        }

        public override void Draw(SerializedProperty elementProperty, Rect rect, BrickCustomListStyle style)
        {
        }

        public override float GetHeight(SerializedProperty elementProperty, BrickCustomListStyle style)
        {
            return height;
        }
    }

    public class BrickSeparator : BrickAbstractField
    {
        private Color color;

        public BrickSeparator()
        {
            color = new Color(0.2f, 0.2f, 0.2f, 1);
        }

        public BrickSeparator(Color color)
        {
            this.color = color;
        }

        public override void Draw(SerializedProperty elementProperty, Rect rect, BrickCustomListStyle style)
        {
            EditorGUI.DrawRect(rect, color);
        }

        public override float GetHeight(SerializedProperty elementProperty, BrickCustomListStyle style)
        {
            return 2;
        }
    }
}
