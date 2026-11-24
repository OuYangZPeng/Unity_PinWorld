using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class AndroidApkBuilder
{
    public static void Build()
    {
        var outputDir = Path.GetFullPath("Builds");
        Directory.CreateDirectory(outputDir);
        var apkPath = Path.Combine(outputDir, "PinWorld.apk");
        PatchPluginDllCharacteristics();
        ExcludeAndroidIncompatiblePlugins();

        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.DefaultCompany.PinWorld");
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.X86_64;
        EditorUserBuildSettings.buildAppBundle = false;
        EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
        EditorUserBuildSettings.exportAsGoogleAndroidProject = false;

        var scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled && !string.IsNullOrEmpty(s.path))
            .Select(s => s.path)
            .ToArray();
        if (scenes.Length == 0)
        {
            Debug.LogError("[AndroidApkBuilder] No enabled scenes in Build Settings.");
            EditorApplication.Exit(1);
            return;
        }

        Debug.Log("[AndroidApkBuilder] scenes=" + string.Join(", ", scenes));
        Debug.Log("[AndroidApkBuilder] output=" + apkPath);

        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = apkPath,
            target = BuildTarget.Android,
            options = BuildOptions.Development
        });

        var summary = report.summary;
        Debug.Log("[AndroidApkBuilder] result=" + summary.result +
                  " errors=" + summary.totalErrors +
                  " warnings=" + summary.totalWarnings +
                  " size=" + summary.totalSize +
                  " time=" + summary.totalTime);

        if (summary.result != BuildResult.Succeeded || !File.Exists(apkPath))
        {
            Debug.LogError("[AndroidApkBuilder] Build failed.");
            EditorApplication.Exit(1);
            return;
        }

        File.WriteAllText(Path.Combine(outputDir, "android_build_ok.txt"), apkPath + Environment.NewLine);
        EditorApplication.Exit(0);
    }

    static void PatchPluginDllCharacteristics()
    {
        var dir = Path.Combine(Application.dataPath, "Plugins");
        if (!Directory.Exists(dir)) return;
        foreach (var file in Directory.GetFiles(dir, "*.dll"))
        {
            var bytes = File.ReadAllBytes(file);
            if (bytes.Length < 64 || BitConverter.ToUInt16(bytes, 0) != 0x5A4D) continue;
            var pe = BitConverter.ToInt32(bytes, 0x3C);
            if (pe < 0 || pe + 24 > bytes.Length) continue;
            var charOff = pe + 22;
            var c = BitConverter.ToUInt16(bytes, charOff);
            if ((c & 0x2000) != 0) continue;
            var patched = BitConverter.GetBytes((ushort)(c | 0x2000));
            bytes[charOff] = patched[0];
            bytes[charOff + 1] = patched[1];
            File.WriteAllBytes(file, bytes);
            Debug.Log("[AndroidApkBuilder] patched IMAGE_FILE_DLL " + Path.GetFileName(file));
        }
    }

    static void ExcludeAndroidIncompatiblePlugins()
    {
        var paths = new[]
        {
            "Assets/Plugins/com.rlabrecque.steamworks.net.dll",
            "Assets/Plugins/Rewired_Windows.dll"
        };
        foreach (var path in paths)
        {
            var importer = AssetImporter.GetAtPath(path) as PluginImporter;
            if (importer == null)
            {
                Debug.LogWarning("[AndroidApkBuilder] plugin not found: " + path);
                continue;
            }
            importer.SetCompatibleWithPlatform(BuildTarget.Android, false);
            importer.SaveAndReimport();
            Debug.Log("[AndroidApkBuilder] excluded from Android: " + path);
        }
    }
}
