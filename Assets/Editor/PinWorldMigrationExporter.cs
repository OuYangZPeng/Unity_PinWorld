using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Unity.Collections;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// Serialized geometry plus gameplay metadata evaluated on temporary additive scenes. Never saves scenes.
public static class PinWorldMigrationExporter
{
    private const string ScenePath = "Assets/scenes/Levels/Level1_Room.unity";
    private const string Output = "D:/UE5/Project/PinWorld/Saved/UnityMigration";
    [Serializable] private class Manifest
    {
        public int schemaVersion = 2;
        public string scenePath = ScenePath;
        public string posePolicy = "Serialized edit-mode pose; Foxy skins reconstructed from bindposes using PinWorldLevelPlayable.PrepareFoxySkins algorithm. BakeMesh static fallback only, NOT skeletal animation.";
        public string panelPolicy = "PinWorldLevelPlayable.CollectParts: active descendants; enabled non-particle owned renderers; bounds diagonal >=0.01m; include dontAutoAddToPanel; reset collected members to unplaced; nonzero group IDs merge; ancestor dependencies affect initial order only, not drop eligibility; largest available entry first, stable ties; Fox entry forced first";
        public string doorPolicy = "Door usable when owner has no panel entry or is placed. Closed doors block any entry with an inside member. Toggle IsOpened; cannot close when canClose=false. Ray hits first, otherwise smallest projected renderer bounds.";
        public string foxyPolicy = "Only Things and Fox_Head and body supply panel members; nested Fox renderer sets merge into lead. Only Fox entry visible initially; placing Fox reveals Things; BackPack hidden. Rig motion begins on drag and placement; static export does not implement it.";
        public int panelSlotCount = 3;
        public float panelDepth = 3f, panelSlotFill = 0.62f;
        public Vector3 panelTiltEuler = new Vector3(-25f, 0f, 0f);
        public List<PanelEntry> panelEntries = new List<PanelEntry>();
        public List<DoorRecord> doors = new List<DoorRecord>();
        public string[] dynamicLimitations = { "No skeletal weights, clips or runtime deformation exported", "Foxy curve motions, clip-relative deltas, notebook live skin repair and completion cutscenes require UE implementation", "Geometry is authored scene, not runtime HUD/material/backdrop reconstruction" };
        public string coordinates = "Unity left-handed; metres; +X right,+Y up,+Z forward; quaternion xyzw; world TRS; OBJ local positions, original winding; matrix column-major";
        public List<MeshRecord> meshes = new List<MeshRecord>();
        public List<MaterialRecord> materials = new List<MaterialRecord>();
        public List<ObjectRecord> objects = new List<ObjectRecord>();
        public List<PlaceableRecord> placeables = new List<PlaceableRecord>();
        public List<string> warnings = new List<string>();
    }
    [Serializable] private class PanelEntry
    {
        public string id, leadPlaceableId, name;
        public int order, groupId;
        public float size;
        public List<string> memberPlaceableIds = new List<string>();
        public List<string> dependencyEntryIds = new List<string>();
        public List<string> rendererObjectIds = new List<string>();
    }
    [Serializable] private class DoorRecord
    {
        public string objectId, ownerPlaceableId, ownerEntryId, controllerPath;
        public bool canClose, isOpenedByDefault;
        public string boolParameter = "IsOpened";
        public List<string> insidePlaceableIds = new List<string>();
        public List<string> rendererObjectIds = new List<string>();
        public List<DoorMotion> motions = new List<DoorMotion>();
    }
    [Serializable] private class DoorMotion
    {
        public string command;
        public float sampleRate = 60f;
        public List<string> states = new List<string>();
        public List<string> clips = new List<string>();
        public List<DoorFrame> frames = new List<DoorFrame>();
    }
    [Serializable] private class DoorFrame
    {
        public float time;
        public List<DoorMatrix> renderers = new List<DoorMatrix>();
    }
    [Serializable] private class DoorMatrix
    {
        public string objectId;
        public float[] worldDelta;
    }
    [Serializable] private class MeshRecord { public string id, path; public int vertexCount, subMeshCount; }
    [Serializable] private class MaterialRecord
    {
        public string id, name; public Color color;
        public string mainTexturePath = "";
        public Vector2 textureScale = Vector2.one, textureOffset;
    }
    [Serializable] private class ObjectRecord
    {
        public string id, name, parentId, meshId = "", placeableId = "";
        public Vector3 position, scale; public Quaternion rotation;
        public float[] worldMatrix;
        public bool active, rendererEnabled;
        public string geometryMode = "none", sourceMeshId = "";
        public string hierarchyPath;
        public Vector3 localPosition, localScale; public Quaternion localRotation;
        public string[] materialIds = new string[0];
    }
    [Serializable] private class PlaceableRecord
    {
        public string id, objectId, parentPlaceableId, name;
        public int groupId;
        public bool isPlaced, dontAutoAddToPanel, isLevelRoot, eligibleForPanel;
        public float scaleInPanel;
        public Vector3 targetPosition, targetScale; public Quaternion targetRotation;
        public List<string> objectIds = new List<string>();
    }

    public static void DiagnoseRoomGeometry()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        try
        {
            foreach (var root in scene.GetRootGameObjects())
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                if (!r.name.Contains("Plant5_11") && !r.name.Contains("AppleBranch2")) continue;
                Debug.Log("GEOMETRY_SOURCE " + r.name + " bounds=" + r.bounds + " scale=" + r.transform.lossyScale);
                var skin = r as SkinnedMeshRenderer;
                if (skin == null) continue;
                foreach (bool scale in new[] { false, true })
                {
                    var mesh = new Mesh();
                    skin.BakeMesh(mesh, scale);
                    var bounds = new Bounds(r.transform.TransformPoint(mesh.vertices[0]), Vector3.zero);
                    foreach (var v in mesh.vertices) bounds.Encapsulate(r.transform.TransformPoint(v));
                    Debug.Log("GEOMETRY_BAKE " + r.name + " useScale=" + scale + " local=" + mesh.bounds + " world=" + bounds + " first=" + mesh.vertices[0]);
                    UnityEngine.Object.DestroyImmediate(mesh);
                }
            }
        }
        finally { EditorSceneManager.CloseScene(scene, true); }
    }

    [MenuItem("Tools/PinWorld Migration/Export Room Static Slice")]
    public static void ExportRoom() { ExportLevel(ScenePath, Output); }

    [MenuItem("Tools/PinWorld Migration/Export Both Levels")]
    public static void ExportAll()
    {
        ExportRoom();
        ExportLevel("Assets/scenes/Levels/Level2_Foxy.unity", Path.Combine(Output, "Foxy"));
    }

    private static void ExportLevel(string scenePath, string output)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Export requires edit mode.");
        for (int i = 0; i < SceneManager.sceneCount; i++)
            if (SceneManager.GetSceneAt(i).isDirty)
                throw new InvalidOperationException("Dirty scene detected. Export stopped without saving.");
        // Refuse open source scenes: pose reconstruction is confined to a temporary additive load.
        if (SceneManager.GetSceneByPath(scenePath).isLoaded)
            throw new InvalidOperationException("Source scene already open; export from batch session instead.");
        var previousActive = SceneManager.GetActiveScene();
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
        try
        {
            Directory.CreateDirectory(output);
            Directory.CreateDirectory(Path.Combine(output, "meshes"));
            Directory.CreateDirectory(Path.Combine(output, "textures"));
            var manifest = new Manifest { scenePath = scenePath };
            bool foxy = scenePath.Contains("Level2_Foxy");
            var transforms = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToArray();
            var ids = transforms.ToDictionary(t => t, t => GlobalObjectId.GetGlobalObjectIdSlow(t.gameObject).ToString());
            var parts = transforms.Select(t => t.GetComponent<ObjectPart>()).Where(p => p != null).ToArray();
            var placeables = new Dictionary<ObjectPart, PlaceableRecord>();
            var levelRoot = transforms.FirstOrDefault(t => t.name == (foxy ? "Objects" : "ObjectsRoot") && t.parent != null && t.parent.name == "PlacementController");
            if (levelRoot == null) throw new InvalidOperationException("Missing gameplay root");
            if (foxy) PrepareSkins(levelRoot);
            var foxRoot = foxy ? levelRoot.Find("Fox_Head and body") : null;
            var orderedParts = (foxy ? levelRoot.Find("Things").GetComponentsInChildren<ObjectPart>().Concat(foxRoot.GetComponentsInChildren<ObjectPart>()) : levelRoot.GetComponentsInChildren<ObjectPart>()).Where(p => p.transform != levelRoot).ToArray();
            var partSet = new HashSet<ObjectPart>(orderedParts);
            if (levelRoot != null && levelRoot.GetComponent<ObjectPart>() != null) partSet.Add(levelRoot.GetComponent<ObjectPart>());
            foreach (var p in parts)
            {
                var parent = Owner(p.transform.parent);
                var owned = p.GetComponentsInChildren<Renderer>().Where(r => r.enabled && !(r is ParticleSystemRenderer) && OwnerInSet(r.transform, partSet) == p).ToArray();
                var bounds = owned.Length == 0 ? new Bounds() : owned[0].bounds;
                foreach (var r in owned.Skip(1)) bounds.Encapsulate(r.bounds);
                var record = new PlaceableRecord {
                    id = ids[p.transform] + ":ObjectPart", objectId = ids[p.transform], name = p.name,
                    parentPlaceableId = parent == null ? "" : ids[parent.transform] + ":ObjectPart",
                    groupId = p.m_groupID, isPlaced = p.m_isPlaced, dontAutoAddToPanel = p.m_dontAutoAddToPanel,
                    isLevelRoot = p.transform == levelRoot,
                    eligibleForPanel = partSet.Contains(p) && p.transform != levelRoot && owned.Length > 0 && bounds.size.magnitude >= 0.01f,
                    scaleInPanel = p.m_scaleInPanel, targetPosition = p.transform.position,
                    targetRotation = p.transform.rotation, targetScale = p.transform.lossyScale
                };
                placeables.Add(p, record); manifest.placeables.Add(record);
            }
            ExportGameplay(orderedParts, partSet, foxRoot, ids, placeables, manifest, transforms);
            var meshIds = new Dictionary<Mesh, string>();
            var materialIds = new Dictionary<Material, string>();
            foreach (var t in transforms)
            {
                var owner = Owner(t);
                var record = new ObjectRecord {
                    id = ids[t], name = t.name, parentId = t.parent == null ? "" : ids[t.parent],
                    position = t.position, rotation = t.rotation, scale = t.lossyScale,
                    active = t.gameObject.activeInHierarchy, worldMatrix = Matrix(t.localToWorldMatrix),
                    hierarchyPath = HierarchyPath(t), localPosition = t.localPosition, localRotation = t.localRotation, localScale = t.localScale,
                    placeableId = owner == null ? "" : placeables[owner].id
                };
                if (owner != null) placeables[owner].objectIds.Add(record.id);
                var skin = t.GetComponent<SkinnedMeshRenderer>();
                // Panel ownership includes SpriteRenderer (e.g. ZoomIconStencil/Square).
                // Export its authored triangulation, not a fabricated bounds quad.
                var spriteRenderer = t.GetComponent<SpriteRenderer>();
                bool panelSprite = spriteRenderer != null && spriteRenderer.sprite != null
                    && manifest.panelEntries.Any(e => e.rendererObjectIds.Contains(record.id));
                Renderer renderer = skin != null ? (Renderer)skin : panelSprite ? (Renderer)spriteRenderer : t.GetComponent<MeshRenderer>();
                var filter = t.GetComponent<MeshFilter>();
                Mesh mesh = skin != null ? skin.sharedMesh : filter != null ? filter.sharedMesh : null;
                Mesh baked = null;
                if (panelSprite)
                {
                    if (spriteRenderer.drawMode != SpriteDrawMode.Simple)
                        throw new InvalidOperationException("Unsupported panel sprite draw mode: " + record.hierarchyPath);
                    var sprite = spriteRenderer.sprite;
                    mesh = baked = new Mesh();
                    mesh.vertices = sprite.vertices.Select(v => new Vector3(v.x * (spriteRenderer.flipX ? -1 : 1), v.y * (spriteRenderer.flipY ? -1 : 1), 0)).ToArray();
                    mesh.uv = sprite.uv;
                    var triangles = sprite.triangles.Select(v => (int)v).ToArray();
                    if (spriteRenderer.flipX != spriteRenderer.flipY)
                        for (int n = 0; n < triangles.Length; n += 3) { int swap = triangles[n]; triangles[n] = triangles[n + 1]; triangles[n + 1] = swap; }
                    mesh.triangles = triangles;
                    mesh.RecalculateNormals(); mesh.RecalculateBounds();
                }
                if (renderer != null && mesh != null)
                {
                    record.rendererEnabled = renderer.enabled;
                    record.sourceMeshId = panelSprite ? AssetId(spriteRenderer.sprite) : AssetId(mesh);
                    record.geometryMode = panelSprite ? "spriteTriangles" : skin == null ? "static" : "bakedSkinStaticFallback";
                    if (skin != null)
                    {
                        baked = new Mesh();
                        // Include renderer scale compensation in the baked local vertices.
                        // With imported 100x rigs, false produces metre-sized vertices that
                        // localToWorldMatrix scales a second time (Plant5: 1.93m -> 193m).
                        try { skin.BakeMesh(baked, true); }
                        catch { UnityEngine.Object.DestroyImmediate(baked); throw; }
                        mesh = baked;
                    }
                    string id;
                    if (!meshIds.TryGetValue(mesh, out id))
                    {
                        id = panelSprite ? "sprite_" + ids[t].Replace(':', '_') : skin == null ? AssetId(mesh) : "baked_" + ids[t].Replace(':', '_');
                        string path = "meshes/" + id + ".obj";
                        int vertexCount = mesh.vertexCount, subMeshCount = mesh.subMeshCount;
                        try { ExportMesh(mesh, Path.Combine(output, path), manifest.warnings); }
                        finally { if (baked != null) UnityEngine.Object.DestroyImmediate(baked); }
                        meshIds.Add(mesh, id);
                        manifest.meshes.Add(new MeshRecord { id = id, path = path, vertexCount = vertexCount, subMeshCount = subMeshCount });
                    }
                    record.meshId = id;
                    record.materialIds = renderer.sharedMaterials.Select(m => {
                        if (m == null) return "";
                        string materialId;
                        if (!panelSprite && materialIds.TryGetValue(m, out materialId)) return materialId;
                        materialId = panelSprite ? AssetId(m) + "_" + record.id.Replace(':', '_') : AssetId(m);
                        if (!panelSprite) materialIds.Add(m, materialId);
                        var mr = new MaterialRecord { id = materialId, name = m.name,
                            color = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : m.HasProperty("_Color") ? m.GetColor("_Color") : Color.white };
                        string prop = m.HasProperty("_BaseMap") ? "_BaseMap" : m.HasProperty("_MainTex") ? "_MainTex" : null;
                        if (panelSprite) mr.color *= spriteRenderer.color;
                        if (prop != null || panelSprite)
                        {
                            mr.textureScale = panelSprite ? Vector2.one : m.GetTextureScale(prop); mr.textureOffset = panelSprite ? Vector2.zero : m.GetTextureOffset(prop);
                            var tex = panelSprite ? spriteRenderer.sprite.texture : m.GetTexture(prop);
                            if (tex != null)
                            {
                                string source = AssetDatabase.GetAssetPath(tex), ext = Path.GetExtension(source).ToLowerInvariant();
                                if (new[] { ".png", ".jpg", ".jpeg", ".tga", ".bmp", ".exr", ".hdr" }.Contains(ext) && File.Exists(source))
                                {
                                    mr.mainTexturePath = "textures/" + AssetId(tex) + ext;
                                    File.Copy(source, Path.Combine(output, mr.mainTexturePath), true);
                                }
                                else manifest.warnings.Add("Texture not copied (unsupported source): " + source);
                            }
                        }
                        manifest.materials.Add(mr); return materialId;
                    }).ToArray();
                }
                if (skin != null && skin.sharedMesh == null) manifest.warnings.Add("Skin has no mesh: " + record.id);
                manifest.objects.Add(record);
            }
            ExportDoorMotion(manifest, transforms, ids);
            Validate(manifest, output);
            // Commit manifest last: interrupted exports never advertise incomplete new records.
            string json = JsonUtility.ToJson(manifest, true);
            string temporary = Path.Combine(output, "manifest.json.tmp"), destination = Path.Combine(output, "manifest.json");
            File.WriteAllText(temporary, json, new UTF8Encoding(false));
            if (File.Exists(destination)) File.Replace(temporary, destination, null);
            else File.Move(temporary, destination);
            Debug.Log("[PinWorld Migration] Exported " + manifest.objects.Count + " objects, " + manifest.meshes.Count + " meshes, " + manifest.materials.Count + " materials, " + manifest.placeables.Count + " ObjectParts to " + destination);
        }
        finally { EditorSceneManager.CloseScene(scene, true); if (previousActive.IsValid() && previousActive.isLoaded) SceneManager.SetActiveScene(previousActive); }
    }

    private static string HierarchyPath(Transform t) { return t.parent == null ? t.name : HierarchyPath(t.parent) + "/" + t.name; }

    private static void PrepareSkins(Transform root)
    {
        // Same bind reconstruction as PinWorldLevelPlayable:507-564, on temporary scene objects only.
        var worlds = new Dictionary<Transform, Matrix4x4>();
        foreach (var skin in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            if (skin.sharedMesh == null) continue;
            var binds = skin.sharedMesh.bindposes; var bones = skin.bones;
            if (binds.Length != bones.Length) throw new InvalidOperationException("Invalid Foxy bind poses");
            for (int n = 0; n < bones.Length; n++)
                if (bones[n] != null && !worlds.ContainsKey(bones[n])) worlds.Add(bones[n], skin.transform.localToWorldMatrix * binds[n].inverse);
            skin.updateWhenOffscreen = true; skin.enabled = true;
        }
        foreach (var pair in worlds.OrderBy(p => HierarchyPath(p.Key).Count(c => c == '/')))
        {
            var bone = pair.Key; Matrix4x4 parent;
            if (bone.parent == null) parent = Matrix4x4.identity;
            else if (!worlds.TryGetValue(bone.parent, out parent)) parent = bone.parent.localToWorldMatrix;
            var local = parent.inverse * pair.Value;
            Vector3 x = local.GetColumn(0), y = local.GetColumn(1), z = local.GetColumn(2);
            var scale = new Vector3(x.magnitude, y.magnitude, z.magnitude);
            if (Vector3.Dot(Vector3.Cross(x, y), z) < 0) scale.x = -scale.x;
            bone.localPosition = local.GetColumn(3);
            bone.localRotation = Quaternion.LookRotation(z / scale.z, y / scale.y); bone.localScale = scale;
        }
    }

    private static void ExportGameplay(ObjectPart[] all, HashSet<ObjectPart> set, Transform foxRoot,
        Dictionary<Transform, string> ids, Dictionary<ObjectPart, PlaceableRecord> parts, Manifest manifest, Transform[] transforms)
    {
        var renderers = all.Where(p => parts[p].eligibleForPanel).ToDictionary(p => p,
            p => p.GetComponentsInChildren<Renderer>().Where(r => r.enabled && !(r is ParticleSystemRenderer) && OwnerInSet(r.transform, set) == p).ToList());
        if (foxRoot != null)
        {
            var fox = all.Where(p => p.transform.IsChildOf(foxRoot) && renderers.ContainsKey(p)).ToArray();
            foreach (var p in fox.Skip(1)) { renderers[fox[0]].AddRange(renderers[p]); renderers.Remove(p); }
        }
        var entryOf = new Dictionary<ObjectPart, PanelEntry>();
        foreach (var p in all)
        {
            if (!renderers.ContainsKey(p)) continue;
            var e = p.m_groupID == 0 ? null : manifest.panelEntries.FirstOrDefault(x => x.groupId == p.m_groupID);
            if (e == null)
            {
                e = new PanelEntry { id = parts[p].id + ":entry", leadPlaceableId = parts[p].id, name = p.name, groupId = p.m_groupID };
                manifest.panelEntries.Add(e);
            }
            var rs = renderers[p]; var bounds = rs[0].bounds;
            foreach (var r in rs.Skip(1)) bounds.Encapsulate(r.bounds);
            e.size = Mathf.Max(e.size, bounds.size.magnitude);
            e.memberPlaceableIds.Add(parts[p].id);
            e.rendererObjectIds.AddRange(rs.Select(r => ids[r.transform]));
            entryOf.Add(p, e);
        }
        foreach (var pair in entryOf)
            for (var t = pair.Key.transform.parent; t != null; t = t.parent)
            {
                var p = t.GetComponent<ObjectPart>(); PanelEntry dependency;
                if (p != null && entryOf.TryGetValue(p, out dependency) && dependency != pair.Value && !pair.Value.dependencyEntryIds.Contains(dependency.id)) pair.Value.dependencyEntryIds.Add(dependency.id);
            }
        var pending = manifest.panelEntries.ToList(); var sorted = new List<PanelEntry>();
        while (pending.Count > 0)
        {
            var pick = pending.Where(e => e.dependencyEntryIds.All(d => sorted.Any(s => s.id == d))).OrderByDescending(e => e.size).FirstOrDefault() ?? pending[0];
            pending.Remove(pick); sorted.Add(pick);
        }
        if (foxRoot != null)
        {
            var fox = entryOf.First(p => p.Key.transform.IsChildOf(foxRoot)).Value;
            sorted.Remove(fox); sorted.Insert(0, fox);
        }
        for (int n = 0; n < sorted.Count; n++) sorted[n].order = n;
        manifest.panelEntries = sorted;
        foreach (var mb in transforms.SelectMany(t => t.GetComponents<MonoBehaviour>()).Where(m => m != null && m.GetType().Name == "DoorObjectAnimator"))
        {
            var animator = mb.GetComponent<Animator>();
            if (animator == null || animator.runtimeAnimatorController == null || !animator.parameters.Any(p => p.name == "IsOpened" && p.type == AnimatorControllerParameterType.Bool)) continue;
            const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
            var type = mb.GetType();
            var record = new DoorRecord { objectId = ids[mb.transform], canClose = (bool)(type.GetField("_canClose", flags)?.GetValue(mb) ?? true), isOpenedByDefault = (bool)(type.GetField("_isOpenedByDefault", flags)?.GetValue(mb) ?? false), controllerPath = AssetDatabase.GetAssetPath(animator.runtimeAnimatorController), ownerPlaceableId = "", ownerEntryId = "" };
            var list = type.GetField("_insideObjectParts", flags)?.GetValue(mb);
            var objects = list?.GetType().GetField("_objects", flags)?.GetValue(list) as List<GameObject> ?? new List<GameObject>();
            var inside = new HashSet<ObjectPart>(objects.Where(g => g != null).SelectMany(g => g.GetComponentsInChildren<ObjectPart>(true)));
            record.insidePlaceableIds = inside.Select(p => parts[p].id).ToList();
            record.rendererObjectIds = mb.GetComponentsInChildren<Renderer>(true).Where(r => !(r is ParticleSystemRenderer) && !objects.Any(g => g != null && r.transform.IsChildOf(g.transform))).Select(r => ids[r.transform]).ToList();
            for (var t = mb.transform; t != null; t = t.parent)
            {
                var p = t.GetComponent<ObjectPart>();
                if (p == null || inside.Contains(p)) continue;
                record.ownerPlaceableId = parts[p].id;
                if (entryOf.ContainsKey(p)) record.ownerEntryId = entryOf[p].id;
                break;
            }
            manifest.doors.Add(record);
        }
        Debug.Log("[PinWorld Migration] Panel entries=" + sorted.Count + " eligible members=" + parts.Values.Count(p => p.eligibleForPanel) + " doors=" + manifest.doors.Count);
    }

    private static void ExportDoorMotion(Manifest manifest, Transform[] transforms, Dictionary<Transform, string> ids)
    {
        // All objects belong to the temporary additive scene. Never evaluate the user's scene.
        // Preserve serialized mesh baseline: delta(t) = world(t) * inverse(world(serialized)).
        var positions = transforms.Select(t => t.localPosition).ToArray();
        var rotations = transforms.Select(t => t.localRotation).ToArray();
        var scales = transforms.Select(t => t.localScale).ToArray();
        var baseline = transforms.ToDictionary(t => ids[t], t => t.localToWorldMatrix.inverse);
        Action restore = () => { for (int i = 0; i < transforms.Length; i++) { transforms[i].localPosition = positions[i]; transforms[i].localRotation = rotations[i]; transforms[i].localScale = scales[i]; } };
        try
        {
            foreach (var door in manifest.doors)
            {
                var root = transforms.First(t => ids[t] == door.objectId);
                var animator = root.GetComponent<Animator>();
                var controller = animator.runtimeAnimatorController as UnityEditor.Animations.AnimatorController;
                if (controller == null || controller.layers.Length == 0)
                    throw new InvalidOperationException("Unsupported door controller: " + door.controllerPath);
                var affected = root.GetComponentsInChildren<Renderer>(true).Where(r => !(r is ParticleSystemRenderer)).Select(r => r.transform).Distinct().ToArray();
                animator.fireEvents = false;
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                animator.Rebind();
                animator.SetBool("IsOpened", false);
                animator.Update(0f);
                // Capture actual controller transitions, including blend durations, first-open and close rules.
                foreach (string command in new[] { "closed", "firstOpen", "close", "open" })
                {
                    if (command == "close" && !door.canClose) break;
                    var motion = new DoorMotion { command = command };
                    animator.SetBool("IsOpened", command == "firstOpen" || command == "open");
                    int stableFrames = 0, previousState = 0;
                    for (int frame = 0; frame <= 1800; frame++)
                    {
                        if (frame > 0) animator.Update(1f / motion.sampleRate);
                        var state = animator.GetCurrentAnimatorStateInfo(0);
                        string stateName = controller.layers[0].stateMachine.states.Select(s => s.state).Where(s => Animator.StringToHash("Base Layer." + s.name) == state.fullPathHash).Select(s => s.name).FirstOrDefault() ?? state.fullPathHash.ToString();
                        if (!motion.states.Contains(stateName)) motion.states.Add(stateName);
                        foreach (var clip in animator.GetCurrentAnimatorClipInfo(0).Concat(animator.GetNextAnimatorClipInfo(0)))
                        {
                            string path = AssetDatabase.GetAssetPath(clip.clip);
                            if (!motion.clips.Contains(path)) motion.clips.Add(path);
                        }
                        var sample = new DoorFrame { time = frame / motion.sampleRate };
                        foreach (var t in affected) sample.renderers.Add(new DoorMatrix { objectId = ids[t], worldDelta = Matrix(t.localToWorldMatrix * baseline[ids[t]]) });
                        motion.frames.Add(sample);
                        stableFrames = !animator.IsInTransition(0) && state.fullPathHash == previousState && state.normalizedTime >= 1f ? stableFrames + 1 : 0;
                        previousState = state.fullPathHash;
                        if (stableFrames >= 2) break;
                        if (frame == 1800) throw new InvalidOperationException("Door controller did not settle: " + door.controllerPath + " / " + command);
                    }
                    door.motions.Add(motion);
                    Debug.Log("[PinWorld Migration] Door motion " + root.name + " " + command + " frames=" + motion.frames.Count + " clips=" + string.Join(",", motion.clips));
                }
                animator.enabled = false;
                restore();
            }
        }
        finally { restore(); }
    }

    private static void Validate(Manifest m, string output)
    {
        var objects = new HashSet<string>(m.objects.Select(x => x.id));
        var parts = new HashSet<string>(m.placeables.Select(x => x.id));
        var meshes = new HashSet<string>(m.meshes.Select(x => x.id));
        var materials = new HashSet<string>(m.materials.Select(x => x.id));
        var entries = new HashSet<string>(m.panelEntries.Select(x => x.id));
        if (objects.Count != m.objects.Count || parts.Count != m.placeables.Count || meshes.Count != m.meshes.Count || materials.Count != m.materials.Count || entries.Count != m.panelEntries.Count) throw new InvalidOperationException("Duplicate export IDs");
        Action<string, HashSet<string>> reference = (id, set) => { if (!string.IsNullOrEmpty(id) && !set.Contains(id)) throw new InvalidOperationException("Unresolved reference: " + id); };
        foreach (var o in m.objects)
        {
            reference(o.parentId, objects); reference(o.meshId, meshes); reference(o.placeableId, parts);
            foreach (var id in o.materialIds) reference(id, materials);
        }
        foreach (var p in m.placeables)
        {
            reference(p.objectId, objects); reference(p.parentPlaceableId, parts);
            foreach (var id in p.objectIds) reference(id, objects);
        }
        foreach (var e in m.panelEntries)
        {
            reference(e.leadPlaceableId, parts);
            foreach (var id in e.memberPlaceableIds) reference(id, parts);
            foreach (var id in e.dependencyEntryIds) reference(id, entries);
            foreach (var id in e.rendererObjectIds) reference(id, objects);
        }
        foreach (var d in m.doors)
        {
            reference(d.objectId, objects); reference(d.ownerPlaceableId, parts); reference(d.ownerEntryId, entries);
            foreach (var id in d.insidePlaceableIds) reference(id, parts);
            foreach (var id in d.rendererObjectIds) reference(id, objects);
        }
        foreach (var path in m.meshes.Select(x => x.path).Concat(m.materials.Select(x => x.mainTexturePath).Where(x => !string.IsNullOrEmpty(x))))
            if (!File.Exists(Path.Combine(output, path))) throw new FileNotFoundException("Export resource missing", path);
        Debug.Log("[PinWorld Migration] Reference validation passed: " + m.scenePath);
    }

    private static ObjectPart Owner(Transform t) { for (; t != null; t = t.parent) { var p = t.GetComponent<ObjectPart>(); if (p != null) return p; } return null; }
    private static ObjectPart OwnerInSet(Transform t, HashSet<ObjectPart> set) { for (; t != null; t = t.parent) { var p = t.GetComponent<ObjectPart>(); if (p != null && set.Contains(p)) return p; } return null; }
    private static string AssetId(UnityEngine.Object asset)
    {
        string guid; long localId;
        if (!AssetDatabase.TryGetGUIDAndLocalFileIdentifier(asset, out guid, out localId) || string.IsNullOrEmpty(guid))
            throw new InvalidOperationException("Asset has no stable GUID/local ID: " + asset.name);
        return guid + "_" + localId.ToString(CultureInfo.InvariantCulture);
    }
    private static float[] Matrix(Matrix4x4 m) { var values = new float[16]; for (int i = 0; i < 16; i++) values[i] = m[i]; return values; }
    private static string F(float f) { return f.ToString("R", CultureInfo.InvariantCulture); }
    private static void ExportMesh(Mesh mesh, string path, List<string> warnings)
    {
        // Editor API bypasses the runtime Read/Write restriction without altering the source asset.
        using (var dataArray = MeshUtility.AcquireReadOnlyMeshData(mesh))
        {
            var data = dataArray[0]; int count = data.vertexCount;
            using (var vertices = new NativeArray<Vector3>(count, Allocator.Temp))
            using (var normals = new NativeArray<Vector3>(count, Allocator.Temp))
            using (var uvs = new NativeArray<Vector2>(count, Allocator.Temp))
            using (var writer = new StreamWriter(path, false, new UTF8Encoding(false)))
            {
                data.GetVertices(vertices);
                bool hasNormals = data.HasVertexAttribute(VertexAttribute.Normal), hasUV = data.HasVertexAttribute(VertexAttribute.TexCoord0);
                if (hasNormals) data.GetNormals(normals);
                if (hasUV) data.GetUVs(0, uvs);
                writer.WriteLine("# Unity local metres, +Y up, +Z forward; original triangle winding. No axis conversion.");
                for (int i = 0; i < count; i++) writer.WriteLine("v " + F(vertices[i].x) + " " + F(vertices[i].y) + " " + F(vertices[i].z));
                if (hasUV) for (int i = 0; i < count; i++) writer.WriteLine("vt " + F(uvs[i].x) + " " + F(uvs[i].y));
                if (hasNormals) for (int i = 0; i < count; i++) writer.WriteLine("vn " + F(normals[i].x) + " " + F(normals[i].y) + " " + F(normals[i].z));
                for (int s = 0; s < data.subMeshCount; s++)
                {
                    var sub = data.GetSubMesh(s);
                    writer.WriteLine("g submesh_" + s); writer.WriteLine("usemtl slot_" + s);
                    if (sub.topology != MeshTopology.Triangles) { warnings.Add("Skipped non-triangle submesh: " + mesh.name + ":" + s); continue; }
                    using (var indices = new NativeArray<int>(sub.indexCount, Allocator.Temp))
                    {
                        data.GetIndices(indices, s, true);
                        for (int i = 0; i < indices.Length; i += 3)
                        {
                            writer.Write("f");
                            for (int k = 0; k < 3; k++)
                            {
                                string v = (indices[i + k] + 1).ToString(CultureInfo.InvariantCulture);
                                writer.Write(" " + v + (hasUV ? "/" + v : hasNormals ? "/" : "") + (hasNormals ? "/" + v : ""));
                            }
                            writer.WriteLine();
                        }
                    }
                }
            }
        }
    }
}
