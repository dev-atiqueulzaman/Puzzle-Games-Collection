#pragma warning disable 0649

using UnityEngine;

namespace BrickFlow
{
    public class BrickProjectInitSettings : ScriptableObject
    {
        [SerializeField] BrickInitModule[] modules;
        public BrickInitModule[] Modules => modules;

        public void Init(BrickInitializer initializer)
        {
            for (int i = 0; i < modules.Length; i++)
            {
                if(modules[i] != null)
                {
                    modules[i].CreateComponent();
                }
            }
        }

        public T GetModule<T>() where T : BrickInitModule
        {
            foreach (var module in modules)
            {
                if (module != null && module is T)
                {
                    return (T)module;
                }
            }

            return null;
        }
    }
}