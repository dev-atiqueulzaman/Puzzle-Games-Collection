#if UNITY_EDITOR
using System.IO;
using UnityEditor.Android;

// The Android Resolver writes a file:/// URL for the Firebase local maven repo into settingsTemplate.gradle
// without URL-encoding it, so Gradle fails ("Cannot convert URI ... to a file") when the project path has spaces.
// The resolver regenerates that block, so patch the generated settings.gradle after every export instead.
public class FixGradleSpacesInPath : IPostGenerateGradleAndroidProject
{
    public int callbackOrder => 1000;

    public void OnPostGenerateGradleAndroidProject(string path)
    {
        string root = Directory.GetParent(path)?.FullName;
        if (root == null) return;
        string settings = Path.Combine(root, "settings.gradle");
        if (!File.Exists(settings)) return;

        string text = File.ReadAllText(settings);
        const string marker = ".replace(\"\\\\\", \"/\")";
        if (text.Contains(marker + ".replace(\" \", \"%20\")")) return;
        if (!text.Contains(marker)) return;
        File.WriteAllText(settings, text.Replace(marker, marker + ".replace(\" \", \"%20\")"));
    }
}
#endif
