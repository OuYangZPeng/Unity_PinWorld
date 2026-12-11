using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace PinWorld.Demo.EditorTools
{
    /// <summary>
    /// demo 场景构建器（partial）：菜单入口 + 通用几何/相机/灯光工具。
    /// 具体关卡见 PinWorldDemoSceneBuilder.Fuji / .Santorini / .Giza / .Hub。
    /// </summary>
    public static partial class PinWorldDemoSceneBuilder
    {
        public const string FujiScenePath = "Assets/scenes/Demo_ColorChain_Graybox.unity";
        public const string SantoriniScenePath = "Assets/scenes/Demo_Santorini_Shutter.unity";
        public const string GizaScenePath = "Assets/scenes/Demo_Giza_Light.unity";
        public const string HubScenePath = "Assets/scenes/Demo_Hub_Earth.unity";

        /// <summary>兼容旧引用。</summary>
        public const string ScenePath = FujiScenePath;

        static readonly string[] AllScenePaths =
        {
            HubScenePath, FujiScenePath, SantoriniScenePath, GizaScenePath,
        };

        [MenuItem("Tools/PinWorld Demo/Build All Demo Scenes", priority = 0)]
        public static void BuildAllDemoScenes()
        {
            BuildFujiScene();
            BuildSantoriniScene();
            BuildGizaScene();
            BuildEarthHubScene();
            AddAllScenesToBuildSettings();
            Debug.Log("[PinWorld Demo] 四个场景已重建：富士山 / 圣托里尼 / 吉萨 / 地球 hub");
        }

        [MenuItem("Tools/PinWorld Demo/Build Fuji Scene", priority = 20)]
        public static void BuildFujiMenuItem() { BuildFujiScene(); }

        [MenuItem("Tools/PinWorld Demo/Build Santorini Scene", priority = 21)]
        public static void BuildSantoriniMenuItem() { BuildSantoriniScene(); }

        [MenuItem("Tools/PinWorld Demo/Build Giza Scene", priority = 22)]
        public static void BuildGizaMenuItem() { BuildGizaScene(); }

        [MenuItem("Tools/PinWorld Demo/Build Earth Hub Scene", priority = 23)]
        public static void BuildHubMenuItem() { BuildEarthHubScene(); }

        [MenuItem("Tools/PinWorld Demo/Play Demo From Hub", priority = 40)]
        public static void PlayDemoFromHub()
        {
            if (EditorApplication.isPlaying) EditorApplication.isPlaying = false;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(HubScenePath);
            EditorApplication.isPlaying = true;
        }

        [MenuItem("Tools/PinWorld Demo/Add Demo Scenes To Build Settings", priority = 60)]
        public static void AddAllScenesToBuildSettings()
        {
            for (int i = 0; i < AllScenePaths.Length; i++) AddToBuildSettings(AllScenePaths[i]);
            AssetDatabase.SaveAssets();
            Debug.Log("[PinWorld Demo] BuildSettings 场景数 = " + EditorBuildSettings.scenes.Length);
        }

        [MenuItem("Tools/PinWorld Demo/Set Game View 16:9", priority = 61)]
        public static void SetGameView16x9()
        {
            try
            {
                Type gameViewType = Type.GetType("UnityEditor.GameView,UnityEditor");
                Type sizesType = Type.GetType("UnityEditor.GameViewSizes,UnityEditor");
                Type sizeType = Type.GetType("UnityEditor.GameViewSize,UnityEditor");
                if (gameViewType == null || sizesType == null || sizeType == null) return;

                Type singletonType = typeof(ScriptableSingleton<>).MakeGenericType(sizesType);
                object instance = singletonType.GetProperty("instance", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                    .GetValue(null);
                object group = sizesType.GetProperty("currentGroup", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                    .GetValue(instance);

                var ctor = sizeType.GetConstructor(new[] { typeof(int), typeof(int), typeof(int), typeof(string) });
                object size = ctor.Invoke(new object[] { 0, 1600, 900, "PinWorld 16:9" });
                group.GetType().GetMethod("AddCustomSize", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                    .Invoke(group, new[] { size });

                int count = (int)group.GetType().GetProperty("totalCount", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                    .GetValue(group);

                EditorWindow window = EditorWindow.GetWindow(gameViewType);
                gameViewType.GetMethod("SizeSelectionCallback", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                    .Invoke(window, new object[] { count - 1, null });
                window.Repaint();
                Debug.Log("[PinWorld Demo] Game 视图已切到 1600x900（16:9）");
            }
            catch (Exception e)
            {
                Debug.LogWarning("[PinWorld Demo] 自动设置 Game 视图失败，请手动选择 16:9：" + e.Message);
            }
        }

        // ---------- 通用工具 ----------

        static bool BeginScene()
        {
            var active = EditorSceneManager.GetActiveScene();
            if (active.isDirty)
            {
                Debug.LogError("[PinWorld Demo] 当前场景有未保存修改，请先保存再构建（避免丢改动）。");
                return false;
            }
            return true;
        }

        static void SaveScene(UnityEngine.SceneManagement.Scene scene, string path, string label)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            if (EditorSceneManager.SaveScene(scene, path)) Debug.Log("[PinWorld Demo] " + label + " 已生成：" + path);
            else Debug.LogError("[PinWorld Demo] " + label + " 保存失败：" + path);
        }

        static Camera CreateCamera(Transform root, Vector3 pos, Vector3 lookAt)
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            go.transform.SetParent(root, false);
            go.transform.position = pos;
            go.transform.LookAt(lookAt);

            var cam = go.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.80f, 0.82f, 0.85f);
            cam.fieldOfView = 46f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 220f;
            go.AddComponent<AudioListener>();

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.46f, 0.47f, 0.50f);
            RenderSettings.fog = false;
            return cam;
        }

        static Light CreateLight(Transform root)
        {
            var go = new GameObject("Directional Light");
            go.transform.SetParent(root, false);
            go.transform.rotation = Quaternion.Euler(50f, -34f, 0f);

            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.05f;
            light.color = new Color(0.94f, 0.95f, 1f);
            light.shadows = LightShadows.Soft;
            return light;
        }

        static Renderer CreateGround(Transform root, float size, float zCenter)
        {
            var ground = Box(root, "Ground", new Vector3(0f, -0.25f, zCenter), new Vector3(size, 0.5f, size));
            return ground.GetComponent<Renderer>();
        }

        static Transform Box(Transform parent, string name, Vector3 pos, Vector3 scale)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            return go.transform;
        }

        static Transform Cyl(Transform parent, string name, Vector3 pos, Vector3 scale)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            return go.transform;
        }

        static Transform Sphere(Transform parent, string name, Vector3 pos, Vector3 scale)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            return go.transform;
        }

        static Transform Empty(Transform parent, string name, Vector3 pos)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            return go.transform;
        }

        static void AddToBuildSettings(string path)
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            for (int i = 0; i < scenes.Count; i++)
                if (scenes[i].path == path) return;

            scenes.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
