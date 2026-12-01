using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BrickFlow
{
    public sealed class BrickPropertyGUIRenderer : BrickGUIRenderer
    {
        private PropertyInfo propertyInfo;
        private GUIContent labelContent;
        private object target;

        public BrickPropertyGUIRenderer(PropertyInfo propertyInfo, Object target)
        {
            this.propertyInfo = propertyInfo;
            this.target = target;

            BrickTabAttribute = (BrickTabAttribute)Attribute.GetCustomAttribute(propertyInfo, typeof(BrickTabAttribute));
            BrickGroupAttribute = (BrickGroupAttribute)Attribute.GetCustomAttribute(propertyInfo, typeof(BrickGroupAttribute));

            BrickOrderAttribute orderAttribute = (BrickOrderAttribute)Attribute.GetCustomAttribute(propertyInfo, typeof(BrickOrderAttribute));
            if (orderAttribute != null)
            {
                Order = orderAttribute.Order;
            }
            else
            {
                Order = BrickGUIRenderer.ORDER_NON_SERIALIZED;
            }

            string label = propertyInfo.Name;

            BrickLabelAttribute labelAttribute = (BrickLabelAttribute)Attribute.GetCustomAttribute(propertyInfo, typeof(BrickLabelAttribute));
            if (labelAttribute != null)
            {
                label = labelAttribute.Label;
            }

            labelContent = new GUIContent(label);
        }

        public override void OnGUI()
        {
            object value = propertyInfo.GetValue(target);

            if (value == null)
            {
                string warning = "Unsuported property type";

                EditorGUILayout.HelpBox(warning, MessageType.Warning);

                Debug.LogWarning(warning);
            }

            bool propertyStatus = false;

            BrickLabelWidthAttribute labelWidthAttribute = BrickPropertyUtility.GetAttribute<BrickLabelWidthAttribute>(propertyInfo);
            if (labelWidthAttribute != null)
            {
                using (new BrickLabelWidthScope(labelWidthAttribute.Width))
                {
                    propertyStatus = BrickEditorGUILayoutCustom.DrawLayoutField(value, labelContent);
                }
            }
            else
            {
                propertyStatus = BrickEditorGUILayoutCustom.DrawLayoutField(value, labelContent);
            }

            if (!propertyStatus)
            {
                string warning = "Unsuported property type";

                EditorGUILayout.HelpBox(warning, MessageType.Warning);

                Debug.LogWarning(warning);
            }
        }
    }
}