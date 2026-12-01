using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

namespace BrickFlow
{
    public class BrickSerializedPropertyGUIRenderer : BrickGUIRenderer
    {
        private FieldInfo fieldInfo;
        private object targetObject;

        protected SerializedProperty serializedProperty;
        private GUIContent labelContent;

        private BrickCustomInspector editor;

        private BrickPropertyCondition propertyCondition;

        private List<Type> nestedTypes;

        private BrickInfoBoxAttribute infoBoxAttribute;

        public BrickSerializedPropertyGUIRenderer(BrickCustomInspector editor, SerializedProperty serializedProperty, FieldInfo fieldInfo, object targetObject, List<Type> nestedTypes)
        {
            this.editor = editor;
            this.serializedProperty = serializedProperty;
            this.targetObject = targetObject;
            this.fieldInfo = fieldInfo;
            this.nestedTypes = nestedTypes;

            BrickTabAttribute = BrickPropertyUtility.GetAttribute<BrickTabAttribute>(fieldInfo);
            BrickGroupAttribute = BrickPropertyUtility.GetAttribute<BrickGroupAttribute>(fieldInfo);

            BrickOrderAttribute orderAttribute = BrickPropertyUtility.GetAttribute<BrickOrderAttribute>(fieldInfo);
            if (orderAttribute != null)
            {
                Order = orderAttribute.Order;
            }

            string label = serializedProperty.displayName;

            BrickLabelAttribute labelAttribute = BrickPropertyUtility.GetAttribute<BrickLabelAttribute>(fieldInfo);
            if (labelAttribute != null)
            {
                label = labelAttribute.Label;
            }

            labelContent = new GUIContent(label);

            // Check if visible
            BrickConditionAttribute showIfAttribute = BrickPropertyUtility.GetAttribute<BrickConditionAttribute>(fieldInfo);

            if (showIfAttribute != null)
            {
                propertyCondition = BrickCustomAttributesDatabase.GetConditionAttribute(showIfAttribute.GetType());

                UpdateVisabilityState();
            }

            infoBoxAttribute = BrickPropertyUtility.GetAttribute<BrickInfoBoxAttribute>(fieldInfo);
        }

        public bool IsEnabled()
        {
            BrickReadOnlyAttribute readOnlyAttribute = BrickPropertyUtility.GetAttribute<BrickReadOnlyAttribute>(fieldInfo);
            if (readOnlyAttribute != null)
            {
                return false;
            }

            BrickDisableIfAttribute disableIfAttribute = BrickPropertyUtility.GetAttribute<BrickDisableIfAttribute>(fieldInfo);
            if(disableIfAttribute != null)
            {
                string methodName = disableIfAttribute.ConditionName;
                if(!string.IsNullOrEmpty(methodName))
                {
                    foreach(Type type in nestedTypes)
                    {
                        FieldInfo conditionField = type.GetField(methodName, BrickReflectionUtils.FLAGS_INSTANCE);
                        if (conditionField != null && conditionField.FieldType == BrickPropertyUtility.TYPE_BOOL)
                        {
                            return !(bool)conditionField.GetValue(targetObject);
                        }

                        PropertyInfo propertyInfo = type.GetProperty(methodName, BrickReflectionUtils.FLAGS_INSTANCE);
                        if (propertyInfo != null && propertyInfo.PropertyType == BrickPropertyUtility.TYPE_BOOL)
                        {
                            return !(bool)propertyInfo.GetValue(targetObject);
                        }

                        MethodInfo conditionMethod = type.GetMethod(methodName, BrickReflectionUtils.FLAGS_INSTANCE);
                        if (conditionMethod != null && conditionMethod.ReturnType == BrickPropertyUtility.TYPE_BOOL && conditionMethod.GetParameters().Length == 0)
                        {
                            return !(bool)conditionMethod.Invoke(targetObject, null);
                        }
                    }
                }
            }

            BrickEnableIfAttribute enableIfAttribute = BrickPropertyUtility.GetAttribute<BrickEnableIfAttribute>(fieldInfo);
            if (enableIfAttribute != null)
            {
                string methodName = enableIfAttribute.ConditionName;
                if (!string.IsNullOrEmpty(methodName))
                {
                    foreach (Type type in nestedTypes)
                    {
                        FieldInfo conditionField = type.GetField(methodName, BrickReflectionUtils.FLAGS_INSTANCE);
                        if (conditionField != null && conditionField.FieldType == BrickPropertyUtility.TYPE_BOOL)
                        {
                            return (bool)conditionField.GetValue(targetObject);
                        }

                        PropertyInfo propertyInfo = type.GetProperty(methodName, BrickReflectionUtils.FLAGS_INSTANCE);
                        if (propertyInfo != null && propertyInfo.PropertyType == BrickPropertyUtility.TYPE_BOOL)
                        {
                            return (bool)propertyInfo.GetValue(targetObject);
                        }

                        MethodInfo conditionMethod = type.GetMethod(methodName, BrickReflectionUtils.FLAGS_INSTANCE);
                        if (conditionMethod != null && conditionMethod.ReturnType == BrickPropertyUtility.TYPE_BOOL && conditionMethod.GetParameters().Length == 0)
                        {
                            return (bool)conditionMethod.Invoke(targetObject, null);
                        }
                    }
                }
            }

            return true;
        }

        public override void OnGUIChanged()
        {
            UpdateVisabilityState();
        }

        private void UpdateVisabilityState()
        {
            if(propertyCondition != null)
            {
                // Check if visible
                IsVisible = propertyCondition.CanBeDrawn(editor, fieldInfo, targetObject, nestedTypes);
            }
        }

        public override void OnGUI()
        {
            if (!IsVisible) return;

            BrickIndentAttribute indentAttribute = BrickPropertyUtility.GetAttribute<BrickIndentAttribute>(fieldInfo);

            EditorGUILayout.BeginHorizontal();

            if (indentAttribute != null)
                GUILayout.Space(indentAttribute.Space);

            EditorGUILayout.BeginVertical();

            // Check if enabled and draw
            EditorGUI.BeginChangeCheck();
            bool enabled = IsEnabled();

            using (new EditorGUI.DisabledScope(disabled: !enabled))
            {
                BrickLabelWidthAttribute labelWidthAttribute = BrickPropertyUtility.GetAttribute<BrickLabelWidthAttribute>(fieldInfo);
                if (labelWidthAttribute != null)
                {
                    using (new BrickLabelWidthScope(labelWidthAttribute.Width))
                    {
                        if(infoBoxAttribute != null)
                        {
                            DrawInfoBox(infoBoxAttribute.Text, infoBoxAttribute.Type);
                        }

                        EditorGUILayout.PropertyField(serializedProperty, labelContent, true);
                    }
                }
                else
                {
                    if (infoBoxAttribute != null)
                    {
                        DrawInfoBox(infoBoxAttribute.Text, infoBoxAttribute.Type);
                    }

                    EditorGUILayout.PropertyField(serializedProperty, labelContent, true);
                }
            }

            // Call OnValueChanged callbacks
            if (EditorGUI.EndChangeCheck())
            {
                BrickOnValueChangedAttribute onValueChangedAttribute = BrickPropertyUtility.GetAttribute<BrickOnValueChangedAttribute>(fieldInfo);
                if (onValueChangedAttribute != null)
                {
                    MethodInfo callbackMethod = targetObject.GetType().GetMethod(onValueChangedAttribute.CallbackName, BrickReflectionUtils.FLAGS_INSTANCE);
                    if (editor.targets.Length > 1)
                    {
                        if (callbackMethod != null && callbackMethod.ReturnType == typeof(void) && callbackMethod.GetParameters().Length == 0)
                        {
                            serializedProperty.serializedObject.ApplyModifiedProperties();

                            if(targetObject.GetType() == editor.target.GetType())
                            {
                                foreach (UnityEngine.Object target in editor.targets)
                                {
                                    callbackMethod.Invoke(target, null);
                                }
                            }
                            else
                            {
                                Debug.LogWarning("OnValueChange callback doesn't work with multiple nested scripts!");
                            }
                        }
                        else
                        {
                            Debug.LogWarning(string.Format("OnValueChange callback can't be performed. Method {0} is missing or has a different structure (void return type and no parameters)", onValueChangedAttribute.CallbackName));
                        }
                    }
                    else
                    {
                        if (callbackMethod != null && callbackMethod.ReturnType == typeof(void) && callbackMethod.GetParameters().Length == 0)
                        {
                            serializedProperty.serializedObject.ApplyModifiedProperties();

                            callbackMethod.Invoke(targetObject, null);
                        }
                        else
                        {
                            Debug.LogWarning(string.Format("OnValueChange callback can't be performed. Method {0} is missing or has a different structure (void return type and no parameters)", onValueChangedAttribute.CallbackName));
                        }
                    }
                }
            }

            EditorGUILayout.EndVertical();

            BrickInlineButtonAttribute inlineButtonAttribute = BrickPropertyUtility.GetAttribute<BrickInlineButtonAttribute>(fieldInfo);
            if (inlineButtonAttribute != null)
            {
                GUIStyle buttonStyle = BrickEditorCustomStyles.buttonMini;
                GUIContent buttonContent = new GUIContent(inlineButtonAttribute.Title);
                float buttonWidth = buttonStyle.CalcSize(buttonContent).x;

                if (GUILayout.Button(buttonContent, buttonStyle, GUILayout.Width(buttonWidth)))
                {
                    MethodInfo conditionMethod = targetObject.GetType().GetMethod(inlineButtonAttribute.MethodName, BrickReflectionUtils.FLAGS_INSTANCE);
                    if (editor.targets.Length > 1)
                    {
                        if (conditionMethod != null && conditionMethod.GetParameters().Length == 0)
                        {
                            serializedProperty.serializedObject.ApplyModifiedProperties();

                            if (targetObject.GetType() == editor.target.GetType())
                            {
                                foreach (UnityEngine.Object target in editor.targets)
                                {
                                    conditionMethod.Invoke(target, null);
                                }
                            }
                            else
                            {
                                Debug.LogWarning("InlineButton callback doesn't work with multiple nested scripts!");
                            }
                        }
                        else
                        {
                            Debug.LogWarning(string.Format("InlineButton callback can't be performed. Method {0} is missing or has a different structure (void return type and no parameters)", inlineButtonAttribute.MethodName));
                        }
                    }
                    else
                    {
                        if (conditionMethod != null && conditionMethod.GetParameters().Length == 0)
                        {
                            serializedProperty.serializedObject.ApplyModifiedProperties();

                            conditionMethod.Invoke(targetObject, null);
                        }
                        else
                        {
                            Debug.LogWarning(string.Format("InlineButton callback can't be performed. Method {0} is missing or has a different structure (void return type and no parameters)", inlineButtonAttribute.MethodName));
                        }
                    }
                }
            }

            EditorGUILayout.EndHorizontal();
        }
    }
}