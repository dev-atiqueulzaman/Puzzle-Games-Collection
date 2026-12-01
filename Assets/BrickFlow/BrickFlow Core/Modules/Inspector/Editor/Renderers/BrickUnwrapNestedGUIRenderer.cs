using System;
using System.Collections.Generic;
using System.Reflection;

namespace BrickFlow
{
    public sealed class BrickUnwrapNestedGUIRenderer : BrickGUIRenderer
    {
        private BrickGUIRenderer[] renderers;

        private FieldInfo fieldInfo;
        private object targetObject;
        private BrickCustomInspector editor;

        private BrickPropertyCondition propertyCondition;

        private List<Type> nestedTypes;

        public BrickUnwrapNestedGUIRenderer(BrickCustomInspector editor, FieldInfo fieldInfo, BrickGUIRenderer[] renderers, object targetObject, List<Type> nestedTypes)
        {
            this.editor = editor;
            this.targetObject = targetObject;
            this.fieldInfo = fieldInfo;
            this.nestedTypes = nestedTypes;
            this.renderers = renderers;

            BrickTabAttribute = (BrickTabAttribute)Attribute.GetCustomAttribute(fieldInfo, typeof(BrickTabAttribute));
            BrickGroupAttribute = (BrickGroupAttribute)Attribute.GetCustomAttribute(fieldInfo, typeof(BrickGroupAttribute));

            // Check if visible
            BrickConditionAttribute showIfAttribute = BrickPropertyUtility.GetAttribute<BrickConditionAttribute>(fieldInfo);

            if (showIfAttribute != null)
            {
                propertyCondition = BrickCustomAttributesDatabase.GetConditionAttribute(showIfAttribute.GetType());

                UpdateVisabilityState();
            }
            else
            {
                IsVisible = renderers.IsAnyObjectVisible();
            }
        }

        public override void OnGUI()
        {
            if (!IsVisible) return;

            foreach (BrickGUIRenderer renderer in renderers)
            {
                renderer.OnGUI();
            }
        }

        public override void OnGUIChanged()
        {
            foreach (BrickGUIRenderer renderer in renderers)
            {
                renderer.OnGUIChanged();
            }

            UpdateVisabilityState();
        }

        private void UpdateVisabilityState()
        {
            if (propertyCondition != null)
            {
                // Check if visible
                if (propertyCondition.CanBeDrawn(editor, fieldInfo, targetObject, nestedTypes))
                {
                    IsVisible = renderers.IsAnyObjectVisible();
                }
                else
                {
                    IsVisible = false;
                }
            }
            else
            {
                IsVisible = renderers.IsAnyObjectVisible();
            }
        }
    }
}