#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Fills the Android keystore passwords automatically, at editor start and before every build,
// so a Unity restart no longer clears them. Passwords are never stored in source or git.
//
// Source order:
//   1. Environment variables ANDROID_KEYSTORE_PASS and ANDROID_KEYALIAS_PASS
//   2. UserSettings/keystore.local  (git-ignored; line 1 = keystore password,
//      optional line 2 = key alias password, defaults to line 1)
[InitializeOnLoad]
public class AutoApplyKeystore : IPreprocessBuildWithReport
{
    const string LocalFile = "UserSettings/keystore.local";

    public int callbackOrder => -10000;

    static AutoApplyKeystore()
    {
        EditorApplication.delayCall += () => Apply(false);
    }

    public void OnPreprocessBuild(BuildReport report)
    {
        if (report.summary.platform == BuildTarget.Android) Apply(true);
    }

    [MenuItem("Tools/Android/Apply Saved Keystore Passwords")]
    static void ApplyMenu() { Apply(true); }

    static void Apply(bool log)
    {
        if (!PlayerSettings.Android.useCustomKeystore) return;

        string ks = Environment.GetEnvironmentVariable("ANDROID_KEYSTORE_PASS");
        string al = Environment.GetEnvironmentVariable("ANDROID_KEYALIAS_PASS");

        if (string.IsNullOrEmpty(ks) && File.Exists(LocalFile))
        {
            var lines = File.ReadAllLines(LocalFile);
            if (lines.Length > 0) ks = lines[0].Trim();
            if (lines.Length > 1) al = lines[1].Trim();
        }
        if (string.IsNullOrEmpty(ks)) { if (log) Debug.LogWarning("[AutoApplyKeystore] No keystore password found (env var or " + LocalFile + ")."); return; }
        if (string.IsNullOrEmpty(al)) al = ks;

        // Always rewrite (also re-sets the alias name) so a stale or cleared value can never reach the build.
        PlayerSettings.Android.keystorePass = ks;
        PlayerSettings.Android.keyaliasName = "beadsort";
        PlayerSettings.Android.keyaliasPass = al;
        AssetDatabase.SaveAssets();
        if (log) Debug.Log("[AutoApplyKeystore] Keystore passwords applied.");
    }
}
#endif
