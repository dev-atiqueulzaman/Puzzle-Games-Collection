using UnityEngine;

namespace BrickFlow
{
    public abstract class BrickInitModule : ScriptableObject
    {
        public abstract string ModuleName { get; }

        public abstract void CreateComponent();
    }
}