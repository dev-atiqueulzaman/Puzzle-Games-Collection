using UnityEngine;
using UnityEditor;

namespace BrickFlow
{
    [CustomEditor(typeof(BrickAdsSettings))]
    public class BrickAdsSettingsEditor : BrickCustomInspector
    {
        private readonly BrickEditorAdsContainer[] adsContainers = new BrickEditorAdsContainer[]
        {
            new BrickEditorDummyContainer("Dummy", "dummyContainer"),
            new BrickEditorAdMobContainer("AdMob", "adMobContainer"),
            new BrickEditorUnityAdsContainer("Unity Ads Legacy", "unityAdsContainer"),
            new BrickEditorLevelPlayContainer("LevelPlay", "levelPlayContainer"),
            new BrickEditorApplovinContainer("AppLovin", "applovinContainer"),
        };

        protected override void OnEnable()
        {
            base.OnEnable();

            for (int i = 0; i < adsContainers.Length; i++)
            {
                adsContainers[i].Init(serializedObject);
            }

            serializedObject.ApplyModifiedProperties();
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            serializedObject.Update();

            GUILayout.Space(8);

            for (int i = 0; i < adsContainers.Length; i++)
            {
                adsContainers[i].DrawContainer();
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}