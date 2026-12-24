using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
#if UNITY_IOS
using UnityEditor.iOS.Xcode;
#endif
using UnityEngine;

namespace PinWorld.EditorTools
{
    /// <summary>
    /// iOS 26+ 强制要求 UIScene 生命周期。用 iOS 26 SDK 链接、却仍使用旧式 window 生命周期的 app，
    /// UIKit 会在创建 scene 时直接 trap：
    ///   EXC_BREAKPOINT / UIApplicationEvaluateRuntimeIssueForNoSceneLifecycleAdoption
    /// Unity 2022.3 的 iOS 模板没有声明 UIApplicationSceneManifest，因此导出后在这里补上声明，
    /// 并把 scene 交给 Unity 的 UnityAppController（其内部已有 initWithWindowScene: 分支）。
    /// 全部改动都是幂等的，重复导出不会叠加。
    /// </summary>
    public class IosSceneLifecyclePostProcess : IPostprocessBuildWithReport
    {
        public int callbackOrder => 1000;

        const string SceneManifestKey = "UIApplicationSceneManifest";
        const string DelegateClassName = "UnitySceneDelegate";

        public void OnPostprocessBuild(BuildReport report)
        {
#if UNITY_IOS
            if (report.summary.platform != BuildTarget.iOS)
                return;

            string projRoot = report.summary.outputPath;
            PatchInfoPlist(projRoot);
            PatchControllerHeader(projRoot);
            PatchControllerImpl(projRoot);
            PatchMain(projRoot);
            Debug.Log("[IosSceneLifecycle] UIScene lifecycle support patched into " + projRoot);
#endif
        }

        // ---------------------------------------------------------------- Info.plist
#if UNITY_IOS
        static void PatchInfoPlist(string projRoot)
        {
            string path = Path.Combine(projRoot, "Info.plist");
            if (!File.Exists(path))
                return;

            var plist = new PlistDocument();
            plist.ReadFromFile(path);

            PlistElementDict manifest = plist.root.values.TryGetValue(SceneManifestKey, out var existing)
                ? existing as PlistElementDict
                : plist.root.CreateDict(SceneManifestKey);
            if (manifest == null)
                manifest = plist.root.CreateDict(SceneManifestKey);

            manifest.SetBoolean("UIApplicationSupportsMultipleScenes", false);

            PlistElementDict configurations = manifest.values.TryGetValue("UISceneConfigurations", out var cfg)
                ? cfg as PlistElementDict
                : manifest.CreateDict("UISceneConfigurations");
            if (configurations == null)
                configurations = manifest.CreateDict("UISceneConfigurations");

            PlistElementArray roles = configurations.values.TryGetValue("UIWindowSceneSessionRoleApplication", out var r)
                ? r as PlistElementArray
                : configurations.CreateArray("UIWindowSceneSessionRoleApplication");
            if (roles == null)
                roles = configurations.CreateArray("UIWindowSceneSessionRoleApplication");

            PlistElementDict role = roles.values.Count > 0 ? roles.values[0] as PlistElementDict : null;
            if (role == null)
            {
                roles.values.Clear();
                role = roles.AddDict();
            }

            role.SetString("UISceneConfigurationName", "Default");
            role.SetString("UISceneDelegateClassName", DelegateClassName);

            plist.WriteToFile(path);
        }
#endif

        // ------------------------------------------------- UnityAppController.h
        static void PatchControllerHeader(string projRoot)
        {
            string path = Path.Combine(projRoot, "Classes", "UnityAppController.h");
            PatchFile(path, text =>
            {
                const string ivarAnchor = "    id<RenderPluginDelegate>    _renderDelegate;";
                if (!text.Contains("_startupWindowScene"))
                {
                    text = ReplaceOnce(text, ivarAnchor,
                        ivarAnchor + "\n\n    // iOS 26+ UIScene lifecycle: window scene handed over by UnitySceneDelegate\n" +
                        "    id                          _startupWindowScene;");
                }

                const string propertyAnchor = "@property (retain, nonatomic) UIWindow* window;";
                if (!text.Contains("id startupWindowScene;"))
                {
                    text = ReplaceOnce(text, propertyAnchor,
                        propertyAnchor + "\n\n// iOS 26+ UIScene lifecycle: scene provided by UnitySceneDelegate, used when\n" +
                        "// connectedScenes is still empty while Unity bootstraps\n" +
                        "@property (retain, nonatomic) id startupWindowScene;");
                }

                return text;
            });
        }

        // ----------------------------------------------- UnityAppController.mm
        static void PatchControllerImpl(string projRoot)
        {
            string path = Path.Combine(projRoot, "Classes", "UnityAppController.mm");
            PatchFile(path, text =>
            {
                const string windowAnchor =
                    "_window = [[UIWindow alloc] initWithWindowScene: [self pickStartupWindowScene: application.connectedScenes]];";
                if (!text.Contains("_startupWindowScene"))
                {
                    text = ReplaceOnce(text, windowAnchor,
                        "{\n" +
                        "        UIWindowScene* windowScene = [self pickStartupWindowScene: application.connectedScenes];\n" +
                        "        if (windowScene == nil)\n" +
                        "            windowScene = (UIWindowScene*)_startupWindowScene;\n" +
                        "        _window = [[UIWindow alloc] initWithWindowScene: windowScene];\n" +
                        "    }");
                }

                const string deferAnchor =
                    "    [self initUnityWithApplication: application];\n    return YES;";
                if (!text.Contains("deferring Unity init until UIScene connects"))
                {
                    text = ReplaceOnce(text, deferAnchor,
                        "#if !PLATFORM_VISIONOS\n" +
                        "    // iOS 26+ requires UIScene lifecycle. When a scene manifest is declared the UIScene is not\n" +
                        "    // connected yet at this point, so Unity has to be initialized from UnitySceneDelegate,\n" +
                        "    // otherwise the UIWindow is created without a window scene and never becomes visible.\n" +
                        "    if (@available(iOS 13, tvOS 13, *))\n" +
                        "    {\n" +
                        "        if ([NSBundle.mainBundle.infoDictionary objectForKey: @\"UIApplicationSceneManifest\"] != nil\n" +
                        "            && [self pickStartupWindowScene: application.connectedScenes] == nil)\n" +
                        "        {\n" +
                        "            ::printf(\"-> deferring Unity init until UIScene connects\\n\");\n" +
                        "            return YES;\n" +
                        "        }\n" +
                        "    }\n" +
                        "#endif\n\n" +
                        deferAnchor);
                }

                return text;
            });
        }

        // ------------------------------------------------------ Classes/main.mm
        static void PatchMain(string projRoot)
        {
            string path = Path.Combine(projRoot, "Classes", "main.mm");
            PatchFile(path, text =>
            {
                if (text.Contains("UnitySceneDelegate"))
                    return text;

                text += "\n" +
@"// ---------------------------------------------------------------------------
// iOS 26+ UIScene lifecycle support (added by IosSceneLifecyclePostProcess)
// UIKit no longer accepts a legacy window-only lifecycle: Info.plist must declare
// UIApplicationSceneManifest and the scene has to be handed to Unity, otherwise
// the app is trapped at launch or renders into an orphaned window.
// ---------------------------------------------------------------------------
#import ""UnityAppController.h""

API_AVAILABLE(ios(13.0))
@interface UnitySceneDelegate : UIResponder<UIWindowSceneDelegate>
@end

@implementation UnitySceneDelegate

- (void)scene:(UIScene*)scene willConnectToSession:(UISceneSession*)session options:(UISceneConnectionOptions*)connectionOptions
{
    UIApplication*         app     = [UIApplication sharedApplication];
    UnityAppController*    appCtrl = (UnityAppController*)[app delegate];
    if (![appCtrl isKindOfClass: [UnityAppController class]])
        return;

    if ([scene isKindOfClass: [UIWindowScene class]])
        [appCtrl setStartupWindowScene: scene];

    SEL initSel = NSSelectorFromString(@""initUnityWithApplication:"");
    if ([appCtrl respondsToSelector: initSel])
        [appCtrl performSelector: initSel withObject: app];
}

@end
";
                return text;
            });
        }

        // ------------------------------------------------------------- helpers
        static void PatchFile(string path, System.Func<string, string> patch)
        {
            if (!File.Exists(path))
            {
                Debug.LogWarning("[IosSceneLifecycle] missing file: " + path);
                return;
            }

            string original = File.ReadAllText(path).Replace("\r\n", "\n");
            string patched = patch(original);
            if (patched != original)
                File.WriteAllText(path, patched);
        }

        static string ReplaceOnce(string text, string oldValue, string newValue)
        {
            int index = text.IndexOf(oldValue, System.StringComparison.Ordinal);
            if (index < 0)
            {
                Debug.LogWarning("[IosSceneLifecycle] anchor not found, patch skipped: " +
                                 oldValue.Substring(0, System.Math.Min(60, oldValue.Length)));
                return text;
            }

            return text.Substring(0, index) + newValue + text.Substring(index + oldValue.Length);
        }
    }
}
