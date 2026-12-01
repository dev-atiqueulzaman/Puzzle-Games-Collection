using UnityEditor;

namespace BrickFlow
{
    public class BrickEditorFoldoutBool
    {
        public string Key { get; private set; }

        private bool value;
        public bool Value
        {
            get => value;
            set
            {
                this.value = value;

                EditorPrefs.SetBool(Key, value);
            }
        }

        public BrickEditorFoldoutBool(string key, bool defaultValue = true)
        {
            Key = key;
            Value = EditorPrefs.GetBool(key, defaultValue);
        }
    }
}