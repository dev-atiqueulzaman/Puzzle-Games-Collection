using System;
using System.Reflection;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BrickFlow
{
    public sealed class BrickSerializedArrayGUIRenderer : BrickSerializedPropertyGUIRenderer
    {
        private bool containsUniqueID;
        private FieldInfo[] uniqueIDFields;

        public BrickSerializedArrayGUIRenderer(BrickCustomInspector editor, SerializedProperty serializedProperty, FieldInfo fieldInfo, object targetObject, List<Type> nestedTypes) : base(editor, serializedProperty, fieldInfo, targetObject, nestedTypes)
        {
            Type elementType = fieldInfo.FieldType.GetElementType();

            if (elementType != null)
            {
                if(elementType.IsSubclassOf(typeof(ScriptableObject)) || elementType.IsSubclassOf(typeof(MonoBehaviour)))
                {
                    containsUniqueID = false;
                }
                else
                {
                    uniqueIDFields = BrickReflectionUtils.GetParentTypes(elementType).SelectMany(x => x.GetFields(BrickReflectionUtils.FLAGS_INSTANCE)).Where(f => Attribute.GetCustomAttribute(f, typeof(BrickUniqueIDAttribute)) != null).ToArray();
                    if (!uniqueIDFields.IsNullOrEmpty())
                    {
                        containsUniqueID = true;
                    }
                }
            }
        }

        public override void OnGUI()
        {
            if(containsUniqueID)
            {
                int tempArraySize = serializedProperty.arraySize;

                base.OnGUI();

                if (serializedProperty.arraySize > tempArraySize)
                {
                    SerializedProperty addedElement = serializedProperty.GetArrayElementAtIndex(serializedProperty.arraySize - 1);

                    foreach (FieldInfo field in uniqueIDFields)
                    {
                        addedElement.FindPropertyRelative(field.Name).stringValue = "";
                    }
                }

                return;
            }

            base.OnGUI();
        }
    }
}