#pragma warning disable 0649

using System.IO;
using System.IO.Compression;
using System.Text;
using UnityEngine;

namespace BrickFlow
{
    [CreateAssetMenu(menuName = "Data/Level/Level Data", fileName = "Level Data")]
    public class BrickLevelData : ScriptableObject
    {
        [SerializeField, BrickLevelEditorSetting] Vector2Int size = new Vector2Int(8, 8);
        public Vector2Int Size => size;

        [SerializeField, BrickLevelEditorSetting] BrickLevelElementData[] levelElements;
        public BrickLevelElementData[] LevelElements => levelElements;

        [SerializeField] float duration = 115;
        public float Duration => duration;
       
        [SerializeField] BrickLevelType type;
        public BrickLevelType Type => type;

        [SerializeField] string specialNote;
        public string SpecialNote => specialNote;

        [SerializeField] bool useInRandomizer = true;
        public bool UseInRandomizer => useInRandomizer;

        public void ApplyDurationOverride(int duration)
        {
            this.duration = duration;
        }

        public string GetCompressedLevelString()
        {
            string json = JsonUtility.ToJson(this);

            byte[] jsonBytes = Encoding.UTF8.GetBytes(json);

            using (MemoryStream output = new MemoryStream())
            {
                using (GZipStream gzip = new GZipStream(output, CompressionMode.Compress))
                {
                    gzip.Write(jsonBytes, 0, jsonBytes.Length);
                }

                byte[] result = output.ToArray();

                return System.Convert.ToBase64String(result);
            }
        }

        public BrickLevelData DecompressLevel(string compressedLevelString)
        {
            byte[] compressedBytes = System.Convert.FromBase64String(compressedLevelString);
            using (MemoryStream input = new MemoryStream(compressedBytes))
            {
                using (GZipStream gzip = new GZipStream(input, CompressionMode.Decompress))
                {
                    using (StreamReader reader = new StreamReader(gzip, Encoding.UTF8))
                    {
                        string json = reader.ReadToEnd();
                        JsonUtility.FromJsonOverwrite(json, this);
                        return this;
                    }
                }
            }
        }

        [BrickButton]
        public void Validate()
        {
            foreach (BrickLevelElementData element in levelElements)
            {
                element.OnValidate();
            }

            BrickRuntimeEditorUtils.SetDirty(this);
        }
    }
}