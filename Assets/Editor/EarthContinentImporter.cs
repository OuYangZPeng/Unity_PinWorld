using System;
using UnityEditor;
using UnityEngine.Rendering;

// Only generated continent models. Never changes Earth.fbx or scene objects.
// Geometry: original earth_ink.blend surface clipped by Natural Earth 1:10m
// admin_0_map_units (public domain), not longitude/latitude rectangles.
// https://github.com/nvkelso/natural-earth-vector/blob/master/geojson/ne_10m_admin_0_map_units.geojson
// Original geographic UV, displacement and transform retained.
	// Shared realistic Earth material: NASA Blue Marble albedo + terrain normals.
// Europe/Asia: approximate Urals / Ural River / Caucasus / Turkish Straits split.
// New Guinea belongs to Oceania; river curve geometry is not included.
public sealed class EarthContinentImporter : AssetPostprocessor
{
    internal const string ModelRoot = "Assets/Mesh/Earth/Continents/";
    private static readonly string[] Names =
        { "Asia", "Europe", "Africa", "NorthAmerica", "SouthAmerica", "Oceania", "Antarctica" };

    private void OnPreprocessModel()
    {
        if (!Array.Exists(Names, name => assetPath == ModelRoot + name + ".fbx")) return;
        var importer = (ModelImporter)assetImporter;
        importer.importCameras = false;
        importer.importLights = false;
        importer.importAnimation = false;
        importer.globalScale = 1f;
        importer.meshCompression = ModelImporterMeshCompression.Off;
        importer.indexFormat = ModelImporterIndexFormat.UInt32;
        importer.importNormals = ModelImporterNormals.Import;
        importer.importTangents = ModelImporterTangents.CalculateMikk;
        importer.weldVertices = false;
        importer.optimizeMeshPolygons = false;
        importer.optimizeMeshVertices = false;
        importer.generateSecondaryUV = false;
        importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
        var material = AssetDatabase.LoadAssetAtPath<UnityEngine.Material>("Assets/Material/Earth/Earth_Realistic.mat");
        if (material != null)
            importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(UnityEngine.Material),
                "Ink wash - real geographic relief on warm rice paper"), material);
    }
}
