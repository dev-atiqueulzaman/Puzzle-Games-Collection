using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    public sealed class BrickGroupGUIRenderer : BrickGUIRenderer
    {
        private List<BrickGUIRenderer> renderers;
        private BrickPropertyGrouper propertyGrouper;
        private BrickGroupAttribute groupAttribute;
        private BrickCustomInspector editor;

        public string GroupID => groupAttribute.ID;
        public string ParentPath { get; private set; }

        public BrickGroupGUIRenderer(BrickCustomInspector editor, BrickGroupAttribute groupAttribute, List<BrickGUIRenderer> renderers)
        {
            this.editor = editor;
            this.renderers = renderers;
            this.groupAttribute = groupAttribute;

            ParentPath = BrickPropertyUtility.GetSubstringBeforeLastSlash(groupAttribute.ID);

            propertyGrouper = BrickCustomAttributesDatabase.GetGroupAttribute(groupAttribute.GetType());

            Order = groupAttribute.Order;

            IsVisible = renderers.IsAnyObjectVisible();

            if (groupAttribute.GetType() == typeof(BrickBoxFoldoutAttribute))
            {
                BrickBoxFoldoutAttribute foldoutAttribute = (BrickBoxFoldoutAttribute)groupAttribute;

                // Override default state
                editor.GetFoldout(groupAttribute.ID, foldoutAttribute.DefaultState);
            }
        }

        public void AddRenderer(BrickGUIRenderer renderer)
        {
            renderers.Add(renderer);
        }

        public override void OnGUI()
        {
            if (!IsVisible) return;

            propertyGrouper.BeginGroup(editor, groupAttribute.ID, groupAttribute.Label);

            if (propertyGrouper.DrawRenderers(editor, groupAttribute.ID))
            {
                foreach (BrickGUIRenderer renderer in renderers)
                {
                    renderer.OnGUI();
                }
            }

            propertyGrouper.EndGroup();
        }

        public override void OnGUIChanged()
        {
            foreach (BrickGUIRenderer renderer in renderers)
            {
                renderer.OnGUIChanged();
            }

            IsVisible = renderers.IsAnyObjectVisible();
        }
    }
}