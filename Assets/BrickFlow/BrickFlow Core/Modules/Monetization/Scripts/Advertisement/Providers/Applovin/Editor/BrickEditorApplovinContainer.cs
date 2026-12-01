using UnityEngine;
using UnityEditor;

namespace BrickFlow
{
    public class BrickEditorApplovinContainer : BrickEditorAdsContainer
    {
        public BrickEditorApplovinContainer(string containerName, string propertyName) : base(containerName, propertyName)
        {
        }

        protected override void SpecialButtons()
        {
            GUILayout.Space(8);

            EditorGUILayout.HelpBox("Tested with Applovin v8.1.0", MessageType.Info);
        }
    }
}