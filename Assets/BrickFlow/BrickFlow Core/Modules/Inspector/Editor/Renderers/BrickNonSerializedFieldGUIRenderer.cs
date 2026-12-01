using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BrickFlow
{
    public sealed class BrickNonSerializedFieldGUIRenderer : BrickGUIRenderer
    {
        private FieldInfo fieldInfo;
        private GUIContent labelContent;
        private object target;

        private BrickInfoBoxAttribute infoBoxAttribute;

        public BrickNonSerializedFieldGUIRenderer(FieldInfo fieldInfo, Object target)
        {
            this.fieldInfo = fieldInfo;
            this.target = target;

            BrickTabAttribute = (BrickTabAttribute)Attribute.GetCustomAttribute(fieldInfo, typeof(BrickTabAttribute));
            BrickGroupAttribute = (BrickGroupAttribute)Attribute.GetCustomAttribute(fieldInfo, typeof(BrickGroupAttribute));

            BrickOrderAttribute orderAttribute = (BrickOrderAttribute)Attribute.GetCustomAttribute(fieldInfo, typeof(BrickOrderAttribute));
            if (orderAttribute != null)
            {
                Order = orderAttribute.Order;
            }
            else
            {
                Order = BrickGUIRenderer.ORDER_NON_SERIALIZED;
            }

            string label = fieldInfo.Name;

            BrickLabelAttribute labelAttribute = (BrickLabelAttribute)Attribute.GetCustomAttribute(fieldInfo, typeof(BrickLabelAttribute));
            if (labelAttribute != null)
            {
                label = labelAttribute.Label;
            }

            labelContent = new GUIContent(label);

            infoBoxAttribute = BrickPropertyUtility.GetAttribute<BrickInfoBoxAttribute>(fieldInfo);
        }

        public override void OnGUI()
        {
            object value = fieldInfo.GetValue(target);

            if (value == null)
            {
                string warning = "Unsuported field type";

                EditorGUILayout.HelpBox(warning, MessageType.Warning);

                Debug.LogWarning(warning);

                return;
            }

            bool propertyStatus = false;

            BrickLabelWidthAttribute labelWidthAttribute = BrickPropertyUtility.GetAttribute<BrickLabelWidthAttribute>(fieldInfo);
            if (labelWidthAttribute != null)
            {
                using (new BrickLabelWidthScope(labelWidthAttribute.Width))
                {
                    if (infoBoxAttribute != null)
                    {
                        DrawInfoBox(infoBoxAttribute.Text, infoBoxAttribute.Type);
                    }

                    propertyStatus = BrickEditorGUILayoutCustom.DrawLayoutField(value, labelContent);
                }
            }
            else
            {
                if (infoBoxAttribute != null)
                {
                    DrawInfoBox(infoBoxAttribute.Text, infoBoxAttribute.Type);
                }

                propertyStatus = BrickEditorGUILayoutCustom.DrawLayoutField(value, labelContent);
            }

            if(!propertyStatus)
            {
                string warning = "Unsuported field type";

                EditorGUILayout.HelpBox(warning, MessageType.Warning);

                Debug.LogWarning(warning);
            }
        }
    }
}