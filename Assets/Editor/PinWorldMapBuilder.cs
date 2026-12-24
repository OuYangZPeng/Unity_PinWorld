using System;
using System.Collections.Generic;
using UI.Map;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[InitializeOnLoad]
public static class PinWorldMapBuilder
{
    private const string Source = "Assets/scenes/Map.unity";

    static PinWorldMapBuilder()
    {
        EditorSceneManager.sceneSaved += scene =>
        {
            if (scene.path == Source) EditorApplication.delayCall += Rebuild;
        };
    }

    [MenuItem("Tools/PinWorld/Rebuild Runtime Map")]
    public static void Rebuild()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (SceneManager.GetSceneByPath(PinWorldMapLayout.ScenePath).isLoaded)
            throw new InvalidOperationException("Close the generated runtime map before rebuilding it.");

        var original = SceneManager.GetActiveScene();
        var source = SceneManager.GetSceneByPath(Source);
        bool opened = !source.isLoaded;
        if (opened)
        {
            bool empty = SceneManager.sceneCount == 1 && string.IsNullOrEmpty(original.path) && !original.isDirty;
            source = EditorSceneManager.OpenScene(Source, empty ? OpenSceneMode.Single : OpenSceneMode.Additive);
        }
        Scene output = default;
        try
        {
            var roots = source.GetRootGameObjects();
            var camera = Array.Find(roots, r => r.name == "MainCamera").transform;
            var clouds = Array.Find(roots, r => r.name == "CloudsUI").transform;
            var buttons = camera.Find("CanvasRoot/CanvasUI3d_MapView/LevelButtons");
            var markers = new List<PinWorldMapLayout.Marker>();
            foreach (var view in buttons.GetComponentsInChildren<MapButtonView>(true))
            {
                var level = view.m_gameLevelInfo;
                if (level == null || markers.Exists(m => m.level == level)) continue;
                var rect = (RectTransform)view.transform;
                markers.Add(new PinWorldMapLayout.Marker
                {
                    level = level,
                    anchor = (rect.anchorMin + rect.anchorMax) * 0.5f,
                    back = SpriteAt(rect, "Content/ToPlayBack"),
                    hover = SpriteAt(rect, "Content/ToPlayUp"),
                    glow = SpriteAt(rect, "Content/Hover/Graphic"),
                    icon = SpriteAt(rect, "Content/Icon")
                });
            }
            var background = SpriteAt(camera, "CanvasRoot/Mask/ColoredMap");
            if (background == null || markers.Count == 0) throw new InvalidOperationException("Incomplete map layout in " + Source);

            if (!AssetDatabase.IsValidFolder("Assets/scenes/Runtime")) AssetDatabase.CreateFolder("Assets/scenes", "Runtime");
            output = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.SetActiveScene(output);
            var layout = new GameObject("Map Layout").AddComponent<PinWorldMapLayout>();
            layout.map = background;
            layout.clouds = SpriteAt(clouds, "CloudsParent/Clouds");
            layout.reveal = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/PinWorldMapRevealLevel1.png");
            layout.revealShader = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Shader/PinWorld_MapView.shader");
            layout.markers = markers.ToArray();
            if (!EditorSceneManager.SaveScene(output, PinWorldMapLayout.ScenePath))
                throw new InvalidOperationException("Failed to save " + PinWorldMapLayout.ScenePath);
            Debug.Log("[PinWorld Map] Saved runtime layout with " + markers.Count + " markers.");
        }
        finally
        {
            if (original.isLoaded) SceneManager.SetActiveScene(original);
            if (output.isLoaded) EditorSceneManager.CloseScene(output, true);
            if (opened && original.isLoaded) EditorSceneManager.CloseScene(source, true);
        }
    }

    private static Sprite SpriteAt(Transform root, string path)
    {
        var child = root.Find(path);
        return child != null && child.TryGetComponent<Image>(out var image) ? image.sprite : null;
    }
}
