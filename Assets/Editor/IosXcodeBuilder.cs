using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// 导出 iOS Xcode 工程（不含签名）。签名 / Archive 在 Xcode 里选 Team 后完成。
// 用法：
//   Unity -batchmode -quit -projectPath . -buildTarget iOS \
//         -executeMethod IosXcodeBuilder.Build -logFile Logs/ios-build.log
public static class IosXcodeBuilder
{
    private const string BundleId = "com.DefaultCompany.PinWorld";
    private const string OutputDir = "Builds/iOS";
    private const string ResultFile = "Logs/ios-build-result.txt";

    // 桌面平台专用、iOS 上无法编译的托管插件
    private static readonly string[] IosIncompatiblePlugins =
    {
        "Assets/Plugins/Rewired_Windows.dll",
        "Assets/Plugins/com.rlabrecque.steamworks.net.dll"
    };

    public static void Build()
    {
        string root = Directory.GetParent(Application.dataPath).FullName;
        string output = Path.Combine(root, OutputDir);
        string resultPath = Path.Combine(root, ResultFile);
        var sb = new StringBuilder();

        try
        {
            if (Directory.Exists(output)) Directory.Delete(output, true);
            Directory.CreateDirectory(output);

            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, BundleId);
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.iOS.buildNumber = "1";
            PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
            PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneAndiPad;
            PlayerSettings.iOS.targetOSVersionString = "15.0";
            PlayerSettings.iOS.appleEnableAutomaticSigning = false;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.iOS, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetIl2CppCompilerConfiguration(BuildTargetGroup.iOS, Il2CppCompilerConfiguration.Release);

            ExcludeIncompatiblePlugins(sb);

            string[] scenes = EditorBuildSettings.scenes
                .Where(s => s.enabled && !string.IsNullOrEmpty(s.path))
                .Select(s => s.path)
                .ToArray();
            if (scenes.Length == 0)
            {
                Write(sb, "[IosXcodeBuilder] 没有启用的场景");
                Finish(resultPath, sb, 4);
                return;
            }

            Write(sb, "[IosXcodeBuilder] bundleId=" + BundleId);
            Write(sb, "[IosXcodeBuilder] output=" + output);
            Write(sb, "[IosXcodeBuilder] scenes=" + string.Join(", ", scenes));

            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = output,
                target = BuildTarget.iOS,
                options = BuildOptions.None
            });

            var summary = report.summary;
            Write(sb, "[IosXcodeBuilder] result=" + summary.result
                      + " errors=" + summary.totalErrors
                      + " warnings=" + summary.totalWarnings
                      + " size=" + summary.totalSize
                      + " time=" + summary.totalTime);

            if (summary.result != BuildResult.Succeeded)
            {
                foreach (var step in report.steps)
                {
                    foreach (var message in step.messages)
                    {
                        if (message.type == LogType.Error || message.type == LogType.Exception)
                            Write(sb, "  [" + step.name + "] " + message.content);
                    }
                }
                Finish(resultPath, sb, 1);
                return;
            }

            bool ok = Directory.Exists(Path.Combine(output, "Unity-iPhone.xcodeproj"));
            Write(sb, "[IosXcodeBuilder] Unity-iPhone.xcodeproj=" + ok);

            if (ok)
                ConfigureSigning(output, sb);

            Finish(resultPath, sb, ok ? 0 : 2);
        }
        catch (Exception ex)
        {
            Write(sb, "[IosXcodeBuilder] EXCEPTION " + ex);
            Finish(resultPath, sb, 3);
        }
    }

    // 免费个人团队，自动签名到真机。Unity 导出默认写 CODE_SIGN_IDENTITY="iPhone Distribution"，
    // 和自动开发签名冲突，这里统一改成 Apple Development，导出后可直接 xcodebuild build/archive。
    private const string DevelopmentTeam = "8CVMZU8634";

    private static void ConfigureSigning(string output, StringBuilder sb)
    {
#if UNITY_IOS
        try
        {
            string pbxPath = UnityEditor.iOS.Xcode.PBXProject.GetPBXProjectPath(output);
            var proj = new UnityEditor.iOS.Xcode.PBXProject();
            proj.ReadFromFile(pbxPath);

            string[] targets =
            {
                proj.GetUnityMainTargetGuid(),
                proj.GetUnityFrameworkTargetGuid()
            };

            foreach (string target in targets)
            {
                if (string.IsNullOrEmpty(target)) continue;

                proj.SetBuildProperty(target, "CODE_SIGN_STYLE", "Automatic");
                proj.SetBuildProperty(target, "DEVELOPMENT_TEAM", DevelopmentTeam);
                proj.SetBuildProperty(target, "CODE_SIGN_IDENTITY", "Apple Development");
                // Unity 额外写了带 sdk 条件的标识，优先级更高，必须一起改，否则自动签名会冲突
                proj.SetBuildProperty(target, "CODE_SIGN_IDENTITY[sdk=iphoneos*]", "Apple Development");
                proj.SetBuildProperty(target, "PROVISIONING_PROFILE_SPECIFIER", "");
            }

            proj.WriteToFile(pbxPath);
            Write(sb, "[IosXcodeBuilder] signing=Automatic team=" + DevelopmentTeam);
        }
        catch (Exception ex)
        {
            Write(sb, "[IosXcodeBuilder] signing config failed: " + ex.Message);
        }
#endif
    }

    private static void ExcludeIncompatiblePlugins(StringBuilder sb)
    {
        foreach (string path in IosIncompatiblePlugins)
        {
            var importer = AssetImporter.GetAtPath(path) as PluginImporter;
            if (importer == null)
            {
                Write(sb, "[IosXcodeBuilder] plugin not found: " + path);
                continue;
            }
            importer.SetCompatibleWithPlatform(BuildTarget.iOS, false);
            importer.SaveAndReimport();
            Write(sb, "[IosXcodeBuilder] excluded from iOS: " + path);
        }
    }

    private static void Write(StringBuilder sb, string message)
    {
        sb.AppendLine(message);
        Debug.Log(message);
    }

    private static void Finish(string resultPath, StringBuilder sb, int code)
    {
        sb.AppendLine("EXIT " + code);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(resultPath));
            File.WriteAllText(resultPath, sb.ToString());
        }
        catch (Exception ex)
        {
            Debug.LogError("[IosXcodeBuilder] 写结果文件失败: " + ex.Message);
        }
        if (Application.isBatchMode) EditorApplication.Exit(code);
    }
}
