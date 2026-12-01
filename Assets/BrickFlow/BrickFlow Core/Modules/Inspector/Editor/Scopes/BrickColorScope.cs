using UnityEngine;

namespace BrickFlow
{
    public class BrickColorScope : GUI.Scope
    {
        private readonly Color defaultColor;

        public BrickColorScope(Color newColor)
        {
            defaultColor = GUI.color;

            GUI.color = newColor;
        }

        protected override void CloseScope()
        {
            GUI.color = defaultColor;
        }
    }
}