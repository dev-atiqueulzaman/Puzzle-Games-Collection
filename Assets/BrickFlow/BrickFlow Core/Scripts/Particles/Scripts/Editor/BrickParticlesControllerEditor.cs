using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace BrickFlow
{
    [CustomEditor(typeof(BrickParticlesController))]
    public class BrickParticlesControllerEditor : BrickCustomInspector
    {
        private Dictionary<int, BrickParticle> registeredParticles;

        protected override void OnEnable()
        {
            base.OnEnable();

            object boxedRegisteredParticles = BrickReflectionUtils.GetStaticComponent<BrickParticlesController>("registerParticles");
            if(boxedRegisteredParticles != null)
            {
                registeredParticles = (Dictionary<int, BrickParticle>)boxedRegisteredParticles; 
            }
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            if(Application.isPlaying)
            {
                if (registeredParticles != null)
                {
                    int registeredParticlesCount = registeredParticles.Count;
                    if (registeredParticlesCount > 0)
                    {
                        EditorGUILayout.BeginVertical(BrickEditorCustomStyles.box);
                        EditorGUILayout.LabelField(string.Format("Registered particles: {0}", registeredParticlesCount));

                        foreach (BrickParticle registeredParticle in registeredParticles.Values)
                        {
                            EditorGUILayout.BeginHorizontal(BrickEditorCustomStyles.box);

                            EditorGUILayout.LabelField(registeredParticle.ParticleName, GUILayout.Width(80));

                            GUILayout.FlexibleSpace();

                            using (new EditorGUI.DisabledScope(true))
                            {
                                EditorGUILayout.ObjectField(GUIContent.none, registeredParticle.ParticlePrefab, typeof(GameObject), allowSceneObjects: false, GUILayout.Width(80));
                            }

                            EditorGUILayout.EndHorizontal();
                        }

                        EditorGUILayout.EndVertical();
                    }
                }
            }
        }
    }
}
