using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// Scoped to this FBX only. Keeps external materials and full-resolution geometry on reimport.
public sealed class EarthModelImporter : AssetPostprocessor
{
    internal const string ModelPath = "Assets/Mesh/Earth/Earth.fbx";
    internal const string PrefabPath = "Assets/GameObject/Earth/Earth.prefab";
    private const string TextureRoot = "Assets/Texture2D/Earth/";
    private const string MaterialRoot = "Assets/Material/Earth/";
    private static bool running;

    private void OnPreprocessModel()
    {
        if (assetPath != ModelPath) return;
        var importer = (ModelImporter)assetImporter;
        importer.importCameras = false;
        importer.importLights = false;
        importer.importAnimation = false;
        importer.meshCompression = ModelImporterMeshCompression.Off;
        importer.indexFormat = ModelImporterIndexFormat.UInt32;
        importer.importNormals = ModelImporterNormals.Import;
        importer.importTangents = ModelImporterTangents.CalculateMikk;
        importer.weldVertices = false;
        importer.optimizeMeshPolygons = false;
        importer.optimizeMeshVertices = false;
        importer.generateSecondaryUV = false;
        importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
    }

    [InitializeOnLoadMethod]
    private static void ScheduleSetup()
    {
        if (File.Exists(ModelPath) && !File.Exists(PrefabPath))
            EditorApplication.delayCall += AutoSetup;
    }

    private static void AutoSetup()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorApplication.delayCall += AutoSetup;
            return;
        }
        if (!File.Exists(PrefabPath)) Setup();
    }

    [MenuItem("Tools/Earth/Configure and Validate Import")]
    public static void Setup()
    {
        if (running) return;
        running = true;
        string reportPath = Path.Combine(Path.GetTempPath(), "PinWorldEarthUnityValidation.txt");
        try
        {
            if (!File.Exists(ModelPath)) throw new FileNotFoundException(ModelPath);
            ConfigureTexture("Earth_BaseColor_8K.png", false, true);
            ConfigureTexture("Earth_TerrainNormal_8K.png", true, false);
            ConfigureTexture("earth_elevation_4k.jpg", false, false);
            ConfigureTexture("earth_normal_8k.png", true, false);
            ConfigureTexture("earth_specular_8k.tif", false, false);
            var earth = MakeMaterial("Earth_InkWash", Color.white, 0.07f);
            earth.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture2D>(TextureRoot + "Earth_BaseColor_8K.png"));
            earth.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(TextureRoot + "Earth_TerrainNormal_8K.png"));
            earth.SetFloat("_BumpScale", 1f);
            earth.EnableKeyword("_NORMALMAP");
            EditorUtility.SetDirty(earth);
            // Blender values are linear. Store Unity's material color in sRGB.
            var river = MakeMaterial("River_Ink", new Color(0.025f, 0.13f, 0.135f, 1f).gamma, 0.12f);
            var importer = AssetImporter.GetAtPath(ModelPath) as ModelImporter;
            if (importer == null) throw new InvalidOperationException("FBX importer unavailable");
            importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), "Ink wash - real geographic relief on warm rice paper"), earth);
            importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), "River ink - desaturated dark teal"), river);
            importer.SaveAndReimport();
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            if (model == null) throw new InvalidOperationException("FBX import failed");
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(model);
            try
            {
                instance.name = "Earth";
                var filters = instance.GetComponentsInChildren<MeshFilter>(true);
                if (filters.Length != 119) throw new InvalidOperationException("Expected 119 meshes, got " + filters.Length);
                if (instance.GetComponentsInChildren<Camera>(true).Length != 0 || instance.GetComponentsInChildren<Light>(true).Length != 0)
                    throw new InvalidOperationException("Unexpected camera/light");
                long vertices = 0, triangles = 0;
                var report = new StringBuilder("PASS Earth import\nUnity=" + Application.unityVersion + "\nProject=" + Path.GetFullPath(".") + "\n");
                foreach (var filter in filters)
                {
                    var mesh = filter.sharedMesh;
                    if (mesh == null || mesh.vertexCount == 0) throw new InvalidOperationException("Empty mesh: " + filter.name);
                    vertices += mesh.vertexCount;
                    long count = 0;
                    for (int i = 0; i < mesh.subMeshCount; i++) count += (long)mesh.GetIndexCount(i) / 3;
                    triangles += count;
                    var renderer = filter.GetComponent<MeshRenderer>();
                    var expected = filter.name.StartsWith("Earth -", StringComparison.Ordinal) ? earth : river;
                    if (renderer == null || renderer.sharedMaterials.Length == 0 || renderer.sharedMaterials.Any(m => m != expected))
                        throw new InvalidOperationException("Material remap failed: " + filter.name);
                    report.AppendLine(filter.name + " vertices=" + mesh.vertexCount + " triangles=" + count + " material=" + expected.name);
                }
                var globe = filters.Single(f => f.name.StartsWith("Earth -", StringComparison.Ordinal));
                if (globe.sharedMesh.vertexCount < 2336041) throw new InvalidOperationException("Earth vertex loss");
                foreach (string file in new[] { "Earth_BaseColor_8K.png", "Earth_TerrainNormal_8K.png" })
                {
                    var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(TextureRoot + file);
                    if (texture == null || texture.width != 8192 || texture.height != 4096)
                        throw new InvalidOperationException("Texture resolution mismatch: " + file);
                    report.AppendLine(file + "=" + texture.width + "x" + texture.height);
                }
                bool success;
                var prefab = PrefabUtility.SaveAsPrefabAsset(instance, PrefabPath, out success);
                if (!success || prefab == null) throw new InvalidOperationException("Prefab save failed");
                AssetDatabase.SaveAssets();
                report.AppendLine("Meshes=" + filters.Length + " Rivers=118 Vertices=" + vertices + " Triangles=" + triangles);
                report.AppendLine("Materials=2; Missing references=0; Cameras=0; Lights=0; Prefab=" + PrefabPath);
                File.WriteAllText(reportPath, report.ToString());
                Debug.Log("[EarthImport] PASS. Report: " + reportPath);
            }
            finally { UnityEngine.Object.DestroyImmediate(instance); }
        }
        catch (Exception ex)
        {
            File.WriteAllText(reportPath, "FAIL\n" + ex);
            Debug.LogException(ex);
        }
        finally { running = false; }
    }

    private static void ConfigureTexture(string file, bool normal, bool srgb)
    {
        string path = TextureRoot + file;
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) throw new InvalidOperationException("Missing texture: " + path);
        importer.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
        importer.sRGBTexture = srgb;
        importer.convertToNormalmap = false;
        importer.maxTextureSize = 8192;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = true;
        importer.wrapModeU = TextureWrapMode.Repeat;
        importer.wrapModeV = TextureWrapMode.Clamp;
        importer.SaveAndReimport();
    }

    private static Material MakeMaterial(string name, Color color, float smoothness)
    {
        string path = MaterialRoot + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        var shader = Shader.Find("Standard (Specular setup)");
        if (shader == null) throw new InvalidOperationException("Built-in Standard shader unavailable");
        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        material.shader = shader;
        material.color = color;
        material.SetColor("_SpecColor", new Color(0.01f, 0.01f, 0.01f, 1f));
        material.SetFloat("_Glossiness", smoothness);
        EditorUtility.SetDirty(material);
        return material;
    }
}
