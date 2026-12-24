using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Gameplay.Objects;
using Utils;

// Reconstructed placement loop using the loaded scene's meshes, materials and ObjectPart data.
// Room and Foxy retain their scene-specific presentation.
public sealed class PinWorldLevelPlayable : MonoBehaviour
{
    private sealed class Member
    {
        public ObjectPart part;
        public Vector3 center;
        public float size;
        public readonly List<KeyValuePair<Renderer, Material[]>> renderers = new List<KeyValuePair<Renderer, Material[]>>();
    }

    private sealed class Entry
    {
        public readonly List<Member> members = new List<Member>();
        public Member lead { get { return members[0]; } }
        public string name;
        public float size;
        public float panelScale;
        public Transform holder;  // panel/drag visual: a clone of the lead piece's meshes and real materials
        public Vector3 fitCenter; // visual center in holder space
        public float fitSize;     // max camera-space extent at holder scale 1
        public bool placed;
        public bool returning;
        public GameObject ghost;
    }

    private static readonly Quaternion PanelTilt = Quaternion.Euler(-25f, 0f, 0f); // show top faces of flat pieces
    private const float SlotFill = 0.62f;
    private const float WhiteModelTint = 0.97f;
    private readonly Dictionary<Material, Material> whiteMaterials = new Dictionary<Material, Material>();

    private const int SlotCount = 3; // ObjectsPanel._itemsCountPerPage
    private const int DragLayer = 8; // "DragObject" in TagManager; rendered only by the panel camera.
    private const float PanelDepth = 3f;
    private const string MenuScene = "Assets/scenes/Chest.unity";
    private const string PanelRectPath = "Main Camera/Camera4DragObject/BackCanvas/ScrollViewPanel/PanelLine/BackSquare";
    private const string ProgressFillPath = "Canvas/SafeArea/LevelCompletionView/ProgressBack/ProgressFill";
    private const string HintText = "把右侧面板中的物品拖到房间里对应的位置    拖动空白处旋转视角，滚轮缩放";

    // Objects the stubbed view/effect scripts would normally hide on Awake/Start.
    private static readonly string[] HiddenOverlays =
    {
        "SettingsScreenCanvas", "LevelCompletedCanvas", "AlreadyCompletedCanvas", "DemoGameOverCanvas", "FadeLevelEnterCanvas",
        "Cutscene_LevelCompleted/Canvas", "NestingLevelCompleted/Content", "PhotoModeView/PhotoModeCanvas",
        "LevelCommon/HintTutorial", "LevelCommon/NestingBackTutorial", "TutorialZoomInOut",
        "HUDCanvas/PauseMenu", "LevelCommon/Main Camera/Camera4DragObject/TakeObjectView",
        "LevelCommon/Main Camera/Camera4DragObject/TakeMonkView",
        "LevelCommon/GamepadMousePointerRoot",
        "LevelCommon/Canvas/SafeArea/ZoomOutButton", "LevelCommon/Canvas/SafeArea/BackFromNestingButton",
        "LevelCommon/Canvas/SafeArea/DisabledPanIcon",
        // Path-driven line effects: their PathCreator drivers are missing, so they render as static white strokes.
        "Lines", "PlacementController/ObjectsRoot/Lines",
    };

    public static PinWorldLevelPlayable Instance { get; private set; }

    private readonly List<Entry> entries = new List<Entry>();
    private readonly List<Entry> queue = new List<Entry>();
    private readonly List<CompoundObjectsEventsHandler> blendUnlockHandlers = new List<CompoundObjectsEventsHandler>();
    private Camera cam;
    private Camera panelCam;
    private Quaternion panelOrientation;
    private readonly List<Vector3> previewVertices = new List<Vector3>();
    private RectTransform panelRect;
    private Image progressFill;
    private Material ghostMaterial;
    private Material hintMaterial;
    private Entry dragging;
    private Vector3 dragScaleGoal;
    private int scroll;
    private bool ready;
    private bool completed;
    private bool showComplete;
    private bool paused;
    private float startTime;
    private float finishTime;
    private float toastUntil;
    private string toast;
    private string lastEvent = "none";

    private Vector3 pivot;
    private Vector3 baseOffset;
    private Vector3 baseRight;
    private float yaw, pitch, zoom = 1f;
    private bool orbiting;
    private bool orbitMoved;
    private Vector2 orbitPress;
    private Vector2 lastMouse;
    private Vector3? completedCameraPos;
    private bool IsRoom { get; set; }
    private bool IsFoxy { get; set; }
    private bool IsVillage { get; set; }
    private bool IsLegacyPuzzle { get { return IsRoom || IsFoxy; } }
    private bool IsStars { get; set; }
    private bool noPuzzle;
    private Gameplay.Scenes.Chest.LakeStarsSceneController starsFinale;
#if UNITY_EDITOR
    public static Gameplay.Scenes.Chest.LakeStarsSceneController StarsFinale => Instance != null ? Instance.starsFinale : null;
#endif
    private ObjectFocusCamera levelFocus;
    private bool photoMode, takingPhoto, leaving;
    private float photoFlashUntil;
    private readonly List<GameObject> photoHidden = new List<GameObject>();
    private readonly List<Mesh> bakedMeshes = new List<Mesh>();

    public static void Attach(Scene level)
    {
        if (!level.IsValid() || !level.isLoaded || Instance != null ||
            !level.path.StartsWith("Assets/scenes/Levels/", StringComparison.Ordinal) ||
            !level.GetRootGameObjects().Any(g => g.GetComponent<ObjectPlacementController>() != null)) return;
        var go = new GameObject("PinWorld Level Playable (reconstructed)");
        SceneManager.MoveGameObjectToScene(go, level);
        go.AddComponent<PinWorldLevelPlayable>();
    }

    // ---------------- level intro (after the chapter card) ----------------
    // Original: the room is first seen from close above the table and pulls back to the level view (~3s) while
    // the narrator line appears in a cream bubble at the bottom (Replique of the first level).
    private const string IntroLine = "故事要从一个夏天说起，\n那时我刚刚小学毕业。";
    private bool intro;
    private float subtitleStart = -100f, subtitleEnd = -100f;
    private Texture2D bubbleTex;

    public static bool IsReady { get { return Instance != null && Instance.ready; } }
    public static bool AcceptsPlacementInput => IsReady && !Instance.intro && !Instance.noPuzzle && Instance.panelCam != null;

    public static void PlayIntro(float seconds)
    {
        if (Instance != null && Instance.IsLegacyPuzzle) Instance.StartCoroutine(Instance.IntroRoutine(seconds));
    }

    // Camera pose for the first frame of the intro, so it can be set before the card starts dissolving.
    public static void PrimeIntro()
    {
        if (Instance == null || !Instance.ready || !Instance.IsLegacyPuzzle) return;
        Instance.intro = true;
        Instance.SetIntroPose(0f);
    }

    private void SetIntroPose(float s)
    {
        var startOffset = IsFoxy ? baseOffset * 0.82f : Quaternion.AngleAxis(24f, baseRight) * baseOffset * 0.30f;
        var offset = Vector3.Slerp(startOffset, baseOffset, s);
        var look = pivot + Vector3.down * (IsFoxy ? 0f : Mathf.Lerp(1.2f, 0f, s));
        var pos = pivot + offset;
        cam.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(look - pos));
    }

    private IEnumerator IntroRoutine(float seconds)
    {
        while (!ready) yield return null;
        intro = true;
        subtitleStart = IsFoxy ? -100f : Time.unscaledTime + 1.0f;
        subtitleEnd = IsFoxy ? -100f : subtitleStart + 6.5f;
        for (float t = 0f; t < 1f; t += PinWorldFader.Step(seconds))
        {
            float s = t * t * (3f - 2f * t);
            SetIntroPose(s);
            yield return null;
        }
        yaw = 0f; pitch = 0f; zoom = 1f;
        ApplyOrbit();
        intro = false;
        startTime = Time.unscaledTime;
    }

    private void DrawSubtitle(float W, float H)
    {
        float now = Time.unscaledTime;
        if (now < subtitleStart || now > subtitleEnd + 0.5f) return;
        float a = Mathf.Clamp01((now - subtitleStart) / 0.4f) * Mathf.Clamp01((subtitleEnd + 0.5f - now) / 0.5f);
        if (bubbleTex == null) bubbleTex = MakeBubble(128, 64);
        var style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(H * 0.019f), wordWrap = false };
        var size = style.CalcSize(new GUIContent(IntroLine));
        var box = new Rect(W * 0.5f - size.x * 0.5f - H * 0.035f, H * 0.895f, size.x + H * 0.07f, H * 0.13f);
        GUI.color = new Color(1f, 1f, 1f, a);
        GUI.DrawTexture(box, bubbleTex);
        style.normal.textColor = new Color(0.36f, 0.25f, 0.19f, a);
        GUI.Label(new Rect(box.x, H * 0.905f, box.width, H * 0.08f), IntroLine, style);
        GUI.color = Color.white;
    }

    // Cream rounded box with a soft speckled rim (SubtitlesBackground look).
    private static Texture2D MakeBubble(int w, int h)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        var fill = new Color(0.99f, 0.93f, 0.79f);
        var rnd = new System.Random(7);
        float r = h * 0.45f;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float dx = Mathf.Max(0f, Mathf.Abs(x + 0.5f - w * 0.5f) - (w * 0.5f - r));
                float dy = Mathf.Max(0f, Mathf.Abs(y + 0.5f - h * 0.5f) - (h * 0.5f - r));
                float d = Mathf.Sqrt(dx * dx + dy * dy) / r;
                float edge = Mathf.Clamp01((1f - d) / 0.12f);
                if (d > 0.82f && rnd.NextDouble() < 0.35) edge *= 0.55f;
                tex.SetPixel(x, y, new Color(fill.r, fill.g, fill.b, edge * 0.97f));
            }
        tex.Apply();
        return tex;
    }

    private void Awake()
    {
        Instance = this;
        string sceneName = gameObject.scene.name;
        IsRoom = sceneName == "Level1_Room";
        IsFoxy = sceneName == "Level2_Foxy";
        IsVillage = sceneName == "Level3_Village";
        IsStars = sceneName == "Level13_LastScene_Stars";
        PrepareFoxySkins(); // reconstruct bind pose; scene transforms may already have been evaluated
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        Time.timeScale = 1f;
        if (ghostMaterial != null) Destroy(ghostMaterial);
        if (hintMaterial != null) Destroy(hintMaterial);
        foreach (var w in whiteMaterials.Values) if (w != null) Destroy(w);
        foreach (var m in builtinMaterials.Values) if (m != null) Destroy(m);
        if (bubbleTex != null) Destroy(bubbleTex);
        if (foxySky != null)
        {
            if (RenderSettings.skybox == foxySky) RenderSettings.skybox = previousSky;
            Destroy(foxySky);
        }
        foreach (var material in foxyViewMaterials) if (material != null) Destroy(material);
        foreach (var mesh in bakedMeshes) if (mesh != null) Destroy(mesh);
    }

    private IEnumerator Start()
    {
        yield return null; // let scene Awake/Start (stubs + FadeLevelEnter) run first
        PrepareView();
        var renderers = FindObjectsOfType<Renderer>(true);
        FixIncompatibleShaders(renderers);
        if (cam != null && !IsStars)
        {
            if (IsLegacyPuzzle) SetupPanel();
            LateUpdate(); // restore converted Foxy bones before measuring and baking panel pieces
            CollectParts(renderers);
            noPuzzle = entries.Count == 0;
            if (!noPuzzle)
            {
                if (!IsLegacyPuzzle) SetupPanel();
                SetupFoxyAnimations();
                RepairFoxyNotebookRendering();
                SetupDoors();
                LayoutPanel();
                UpdateProgress();
            }
        }
        else noPuzzle = true;
        if (noPuzzle)
        {
            SetGameplayUIVisible(false);
            if (!IsStars) Debug.LogWarning("[PinWorld Playable] No usable assembly data in " + gameObject.scene.name);
        }
        WireButtons();
        startTime = Time.unscaledTime;
        ready = true;
        if (IsStars && cam != null)
        {
            starsFinale = FindObjectsOfType<Gameplay.Scenes.Chest.LakeStarsSceneController>()
                .FirstOrDefault(controller => controller.gameObject.scene == gameObject.scene && controller.FinaleReady);
            if (starsFinale != null) StartCoroutine(starsFinale.PlayFinale(cam, CompleteStars));
            else Debug.LogWarning("[PinWorld Stars] Finale data is missing or unsupported.");
        }
        Debug.Log("[PinWorld Playable] Ready. " + Status());
    }

    private void CompleteStars()
    {
        if (leaving) return;
        completed = showComplete = true;
        PinWorldEntryFlow.MarkLevelCompleted(gameObject.scene.name);
        Debug.Log("[PinWorld Stars] Thanks screen shown. Finale complete.");
    }

    // ---------------- setup ----------------
    private void PrepareView()
    {
        if (!IsRoom)
            foreach (var director in FindObjectsOfType<UnityEngine.Playables.PlayableDirector>(true)
                         .Where(d => d.gameObject.scene == gameObject.scene))
            {
                // Later exports bind the shared Foxy start timeline to scene objects. The original scene
                // controllers that coordinate it with placement are stubs; keep the serialized puzzle pose.
                if (!IsFoxy && director.name != "_T_LevelStart") continue;
                director.Stop();
                director.enabled = false;
            }
        cam = FindObjectsOfType<Camera>().FirstOrDefault(c => c.isActiveAndEnabled && c.CompareTag("MainCamera") && c.gameObject.scene == gameObject.scene);
        if (cam == null)
        {
            Debug.LogWarning("[PinWorld Playable] Missing scene camera in " + gameObject.scene.name);
            return;
        }
        // TutorialScreenFade is a camera-attached mask mesh with a dummy opaque shader; it would cover the view.
        var fade = cam.transform.Find("TutorialScreenFade");
        if (fade != null) fade.gameObject.SetActive(false);
        var focuses = FindObjectsOfType<ObjectFocusCamera>(true).Where(f => f.gameObject.scene == gameObject.scene).ToArray();
        levelFocus = focuses.FirstOrDefault(f => f.name == (IsStars ? "CameraUpPos" : "LevelFocusCamera"));
        if (levelFocus == null && !IsLegacyPuzzle) levelFocus = focuses.FirstOrDefault(f => f.name == "LevelFocusPoint");
        pivot = cam.transform.position + cam.transform.forward * 20f;
        if (levelFocus != null)
        {
            var look = levelFocus.transform.TransformPoint(levelFocus.m_pointOffset);
            var pos = FocusPosition(levelFocus);
            if ((look - pos).sqrMagnitude > 0.001f &&
                (!IsRoom || Vector3.Angle(cam.transform.forward, look - cam.transform.position) > 3f))
                cam.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(look - pos));
            if ((look - cam.transform.position).sqrMagnitude > 0.001f) pivot = look;
        }
        if (IsFoxy) PrepareFoxyRendering();
        baseOffset = cam.transform.position - pivot;
        levelViewPivot = pivot;
        levelViewOffset = baseOffset;
        baseRight = cam.transform.right;

        var controller = FindObjectsOfType<Gameplay.Scenes.Chest.Level1SceneController>(true)
            .FirstOrDefault(m => m.gameObject.scene == gameObject.scene);
        if (controller != null)
        {
            var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
            var useField = controller.GetType().GetField("_overrideCameraPosOnComplete", flags);
            var posField = controller.GetType().GetField("_overrideCompletedLevelCameraPos", flags);
            if (posField != null && (useField == null || (bool)useField.GetValue(controller))) completedCameraPos = (Vector3)posField.GetValue(controller);
        }

        var hidden = new List<string>();
        foreach (var path in HiddenOverlays)
        {
            var t = FindInLoadedScenes(path);
            if (t != null && t.gameObject.activeSelf) { t.gameObject.SetActive(false); hidden.Add(path); }
        }
        Debug.Log("[PinWorld Playable] Hidden stub overlays: " + string.Join(", ", hidden));
    }

    private static Vector3 FocusPosition(ObjectFocusCamera focus)
    {
        return focus.m_defaultCameraPosObject != null ? focus.m_defaultCameraPosObject.position :
            focus.transform.TransformPoint(focus.m_defaultCameraPosOffset);
    }

    private Material foxySky, previousSky;
    private readonly List<Material> foxyViewMaterials = new List<Material>();

    private void PrepareFoxyRendering()
    {
        // Keep the authored circular wooden base and cloud mesh. The exported sky colours are the
        // muted bake palette; the missing colour-volume/day-night drivers never apply the gameplay palette.
        previousSky = RenderSettings.skybox;
        var gradient = Shader.Find("Skybox Gradient");
        if (gradient != null)
        {
            foxySky = previousSky != null ? new Material(previousSky) : new Material(gradient);
            foxySky.shader = gradient;
            foxySky.name = "Foxy gameplay sky (runtime)";
            foxySky.SetColor("_Top", new Color(0.43f, 0.53f, 0.72f));
            foxySky.SetColor("_Bottom", new Color(0.76f, 0.53f, 0.65f));
            foxySky.SetFloat("_Screenspace", 1f);
            foxySky.EnableKeyword("_SCREENSPACE_ON");
            foxySky.SetFloat("_UsePower", 0f);
            foxySky.DisableKeyword("_USE_POWER");
            RenderSettings.skybox = foxySky;
            cam.clearFlags = CameraClearFlags.Skybox;
        }
        // Remaining URP/caustics exports have unbound matrix globals in built-in rendering.
        // Convert only those materials, preserving authored colour/texture; never alter assets.
        var lit = Shader.Find("Custom/CustomLit");
        var replacements = new Dictionary<Material, Material>();
        foreach (var renderer in gameObject.scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Renderer>(true)))
        {
            var materials = renderer.sharedMaterials;
            bool changed = false;
            for (int n = 0; n < materials.Length; n++)
            {
                var source = materials[n];
                if (source == null || source.shader == null || lit == null) continue;
                string shader = source.shader.name;
                if (shader != "Universal Render Pipeline/Lit" && shader != "Custom/WaterCausticsPlane" && shader != "Unlit/BottleWater") continue;
                Material replacement;
                if (!replacements.TryGetValue(source, out replacement))
                {
                    replacement = new Material(lit) { name = source.name + " (Foxy built-in)" };
                    replacement.SetColor("_Color", source.HasProperty("_BaseColor") ? source.GetColor("_BaseColor") :
                        source.HasProperty("_Color") ? source.GetColor("_Color") : Color.white);
                    string textureProperty = source.HasProperty("_BaseMap") ? "_BaseMap" : "_MainTex";
                    if (source.HasProperty(textureProperty))
                    {
                        replacement.SetTexture("_MainTex", source.GetTexture(textureProperty));
                        replacement.SetTextureScale("_MainTex", source.GetTextureScale(textureProperty));
                        replacement.SetTextureOffset("_MainTex", source.GetTextureOffset(textureProperty));
                    }
                    replacements.Add(source, replacement);
                    foxyViewMaterials.Add(replacement);
                }
                materials[n] = replacement;
                changed = true;
            }
            if (changed) renderer.sharedMaterials = materials;
        }
        // Match the reference framing before testing background geometry against the view.
        var offset = cam.transform.position - pivot;
        pivot += Vector3.up * 0.8f;
        cam.transform.SetPositionAndRotation(pivot + offset * 1.45f, Quaternion.LookRotation(-offset));
        var clouds = FindLevelTransform("PlacementController/Objects/Fox_lines");
        var cloudRenderer = clouds == null ? null : clouds.GetComponent<Renderer>();
        if (cloudRenderer != null && cloudRenderer.sharedMaterial != null)
        {
            var material = new Material(cloudRenderer.sharedMaterial) { name = "Foxy pink cloud lines (runtime)" };
            if (material.HasProperty("_Color")) material.SetColor("_Color", new Color(1f, 0.66f, 0.73f));
            cloudRenderer.sharedMaterial = material;
            foxyViewMaterials.Add(material);
            var filter = clouds.GetComponent<MeshFilter>();
            if (filter != null && filter.sharedMesh != null && filter.sharedMesh.isReadable)
            {
                var mesh = filter.sharedMesh;
                var vertices = mesh.vertices;
                var triangles = mesh.triangles;
                var links = Enumerable.Range(0, vertices.Length).ToArray();
                System.Func<int, int> component = null;
                component = n => links[n] == n ? n : links[n] = component(links[n]);
                for (int n = 0; n < triangles.Length; n += 3)
                {
                    int a = component(triangles[n]);
                    links[component(triangles[n + 1])] = a;
                    links[component(triangles[n + 2])] = a;
                }
                var bounds = new Dictionary<int, Bounds>();
                for (int n = 0; n < vertices.Length; n++)
                {
                    int c = component(n);
                    var point = clouds.TransformPoint(vertices[n]);
                    Bounds b;
                    if (!bounds.TryGetValue(c, out b)) b = new Bounds(point, Vector3.zero);
                    b.Encapsulate(point);
                    bounds[c] = b;
                }
                var kept = new List<int>();
                for (int n = 0; n < triangles.Length; n += 3)
                {
                    var b = bounds[component(triangles[n])];
                    var size = b.size;
                    // The mesh wraps the whole level. Foreground strokes intersect the puzzle camera
                    // and become huge ribbons; retain the distant backdrop, not the near-side shell.
                    float depth = Vector3.Dot(b.center - cam.transform.position, cam.transform.forward);
                    float puzzleDepth = Vector3.Dot(pivot - cam.transform.position, cam.transform.forward);
                    if (Mathf.Max(size.x, size.y, size.z) > 8f || depth < puzzleDepth * 0.8f) continue;
                    kept.Add(triangles[n]); kept.Add(triangles[n + 1]); kept.Add(triangles[n + 2]);
                }
                var copy = Instantiate(mesh);
                copy.triangles = kept.ToArray();
                copy.RecalculateBounds();
                // Static-batched renderers retain their combined vertex/index buffer even after
                // MeshFilter.sharedMesh changes. Render the filtered mesh outside that batch.
                var backdrop = new GameObject("Foxy filtered backdrop");
                backdrop.transform.SetParent(clouds, false);
                backdrop.AddComponent<MeshFilter>().sharedMesh = copy;
                var backdropRenderer = backdrop.AddComponent<MeshRenderer>();
                backdropRenderer.sharedMaterial = material;
                backdropRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                backdropRenderer.receiveShadows = false;
                cloudRenderer.enabled = false;
                bakedMeshes.Add(copy);
            }
        }
    }

    private static Transform FindInLoadedScenes(string path)
    {
        var split = path.Split(new[] { '/' }, 2);
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            var sc = SceneManager.GetSceneAt(i);
            if (!sc.isLoaded) continue;
            var root = sc.GetRootGameObjects().FirstOrDefault(g => g.name == split[0]);
            var t = root == null ? null : split.Length == 1 ? root.transform : root.transform.Find(split[1]);
            if (t != null) return t;
        }
        return null;
    }

    private Transform FindLevelTransform(string path)
    {
        var split = path.Split(new[] { '/' }, 2);
        var root = gameObject.scene.GetRootGameObjects().FirstOrDefault(g => g.name == split[0]);
        return root == null ? null : split.Length == 1 ? root.transform : root.transform.Find(split[1]);
    }

    // Level2 has two animation layers: manual *_SAnimation wrappers launch objects upwards at the end;
    // child SimpleAnimations and Animator Action clips animate the floating props themselves. Do not play
    // the launch/cutscene layer during the puzzle. Reuse the child's serialized curves and real rig clips.
    private sealed class FoxMotion
    {
        public Transform target;
        public Gameplay.Animations.SimpleAnimation data;
        public Vector3 position, scale;
        public Quaternion rotation;
        public float phase, duration;
        public float started = -1f;
    }

    private Entry foxEntry;
    private Transform foxThings;
    private bool FoxRevealed { get { return !IsFoxy || (foxEntry != null && foxEntry.placed); } }
    private readonly List<FoxMotion> foxMotions = new List<FoxMotion>();
    private float foxAnimationTime;

    private static float CurveDuration(AnimationCurve curve)
    {
        return curve != null && curve.length > 0 ? curve.keys[curve.length - 1].time : 0f;
    }

    private sealed class FoxSkinPose
    {
        public Transform target;
        public Vector3 position, scale;
        public Quaternion rotation;
    }

    private readonly List<FoxSkinPose> foxSkinPoses = new List<FoxSkinPose>();
    private SkinnedMeshRenderer notebookSkin;
    private Mesh notebookMesh;
    private MeshRenderer notebookView;

    private void RepairFoxyNotebookRendering()
    {
        if (!IsFoxy) return;
        notebookSkin = FindLevelTransform("PlacementController/Objects/Things/Notebook_SAnimation/Notebook")
            .GetComponentsInChildren<SkinnedMeshRenderer>(true).FirstOrDefault(s => s.name == "Notebook_Mesh");
        if (notebookSkin == null) return;
        // This exported skin has a 0.01 renderer scale but unit-scale bones. Render CPU
        // deformation in bone space, avoiding the native skin's extra 100x root scale.
        // Keep sampling the original clip and weights every frame; never freeze or hide the item.
        var view = new GameObject("Notebook animated skin view");
        view.transform.SetParent(notebookSkin.transform.parent, false);
        view.layer = notebookSkin.gameObject.layer;
        notebookMesh = new Mesh { name = "Notebook live deformation" };
        bakedMeshes.Add(notebookMesh);
        view.AddComponent<MeshFilter>().sharedMesh = notebookMesh;
        notebookView = view.AddComponent<MeshRenderer>();
        notebookView.sharedMaterials = notebookSkin.sharedMaterials;
        notebookSkin.forceRenderingOff = true;
        UpdateNotebookRendering();
    }

    private void UpdateNotebookRendering()
    {
        if (notebookView == null) return;
        notebookSkin.BakeMesh(notebookMesh);
        notebookView.transform.SetPositionAndRotation(notebookSkin.transform.position, notebookSkin.transform.rotation);
        notebookView.transform.localScale = Vector3.one;
        notebookView.sharedMaterials = notebookSkin.sharedMaterials;
        notebookView.enabled = notebookSkin.enabled;
    }

    private static int TransformDepth(Transform target)
    {
        int depth = 0;
        for (; target != null; target = target.parent) depth++;
        return depth;
    }

    private void PrepareFoxySkins()
    {
        if (!IsFoxy) return;
        var root = FindLevelTransform("PlacementController/Objects");
        if (root == null) return;
        // Disable every pose writer before reading renderer matrices. Awake can run after a
        // timeline/Animator evaluation, so capturing current bone translations is not a rest pose.
        foreach (var director in FindObjectsOfType<UnityEngine.Playables.PlayableDirector>(true)
                     .Where(d => d.gameObject.scene == gameObject.scene))
        {
            director.Stop();
            director.enabled = false;
        }
        foreach (var animator in root.GetComponentsInChildren<Animator>(true)) animator.enabled = false;
        foreach (var builder in root.GetComponentsInChildren<UnityEngine.Animations.Rigging.RigBuilder>(true))
        {
            builder.enabled = false;
            builder.Clear();
        }
        var worlds = new Dictionary<Transform, Matrix4x4>();
        int skins = 0;
        foreach (var skin in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            if (skin.sharedMesh == null) continue;
            var binds = skin.sharedMesh.bindposes;
            var bones = skin.bones;
            if (binds.Length != bones.Length)
                throw new InvalidOperationException("Invalid Foxy bind poses: " + Path(skin.transform));
            var rendererWorld = skin.transform.localToWorldMatrix;
            for (int n = 0; n < bones.Length; n++)
                if (bones[n] != null && !worlds.ContainsKey(bones[n]))
                    worlds.Add(bones[n], rendererWorld * binds[n].inverse);
            skin.updateWhenOffscreen = true;
            skins++;
        }
        foxSkinPoses.Clear();
        foreach (var pair in worlds.OrderBy(p => TransformDepth(p.Key)))
        {
            var bone = pair.Key;
            Matrix4x4 parentWorld;
            if (bone.parent == null) parentWorld = Matrix4x4.identity;
            else if (!worlds.TryGetValue(bone.parent, out parentWorld)) parentWorld = bone.parent.localToWorldMatrix;
            var local = parentWorld.inverse * pair.Value;
            Vector3 x = local.GetColumn(0), y = local.GetColumn(1), z = local.GetColumn(2);
            var scale = new Vector3(x.magnitude, y.magnitude, z.magnitude);
            // A mirrored import root must not silently become positive scale.
            if (Vector3.Dot(Vector3.Cross(x, y), z) < 0f) scale.x = -scale.x;
            var pose = new FoxSkinPose { target = bone, position = local.GetColumn(3),
                rotation = Quaternion.LookRotation(z / scale.z, y / scale.y), scale = scale };
            foxSkinPoses.Add(pose);
            bone.localPosition = pose.position;
            bone.localRotation = pose.rotation;
            bone.localScale = pose.scale;
        }
        // Keep the original skin, bones and weights. A static MeshFilter copy discards all deformation.
        foreach (var skin in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            if (skin.sharedMesh != null) skin.enabled = true;
        Debug.Log("[PinWorld Playable] Foxy bind pose reconstructed: skins=" + skins + " bones=" + foxSkinPoses.Count);
    }

    private sealed class FoxRig
    {
        public Animator animator;
        public AnimationClip clip;
        public FoxSkinPose[] rest, reference;
        public float started = -1f;
    }

    private readonly List<FoxRig> foxRigs = new List<FoxRig>();

    private static FoxSkinPose CaptureFoxPose(Transform t)
    {
        return new FoxSkinPose { target = t, position = t.localPosition, rotation = t.localRotation, scale = t.localScale };
    }

    private static void RestoreFoxPose(FoxSkinPose pose)
    {
        pose.target.localPosition = pose.position;
        pose.target.localRotation = pose.rotation;
        pose.target.localScale = pose.scale;
    }

    private void LateUpdate()
    {
        if (!IsFoxy) return;
        foreach (var pose in foxSkinPoses) if (pose.target != null) RestoreFoxPose(pose);
        foreach (var rig in foxRigs)
        {
            foreach (var pose in rig.rest) RestoreFoxPose(pose);
            if (rig.started < 0f) continue;
            float elapsed = Mathf.Max(0f, foxAnimationTime - rig.started);
            float time = (rig.clip.isLooping || rig.animator.transform.IsChildOf(foxEntry.lead.part.transform))
                ? Mathf.Repeat(elapsed, rig.clip.length) : Mathf.Min(elapsed, rig.clip.length);
            rig.clip.SampleAnimation(rig.animator.gameObject, time);
            // Exported clips use authoring-space transforms, while the scene skin uses reconstructed
            // bind matrices. Apply only the authored delta; absolute clip poses collapse these skins.
            for (int n = 0; n < rig.rest.Length; n++)
            {
                var rest = rig.rest[n];
                var reference = rig.reference[n];
                var t = rest.target;
                t.localPosition = rest.position + (t.localPosition - reference.position);
                t.localRotation = rest.rotation * Quaternion.Inverse(reference.rotation) * t.localRotation;
                t.localScale = Vector3.Scale(rest.scale, Div(t.localScale, reference.scale));
            }
        }
        UpdateFoxyDragMeshes();
        UpdateNotebookRendering();
    }

    private void StartFoxyRig(Entry entry, bool reset)
    {
        foreach (var motion in foxMotions.Where(x => x.data != null))
            if (entry.members.Any(m => motion.target.IsChildOf(m.part.transform) || m.part.transform.IsChildOf(motion.target)))
            {
                motion.started = reset ? -1f : foxAnimationTime;
                if (reset)
                {
                    motion.target.localPosition = motion.position;
                    motion.target.localRotation = motion.rotation;
                    motion.target.localScale = motion.scale;
                }
            }
        foreach (var rig in foxRigs)
            if (entry.members.Any(m => rig.animator.transform.IsChildOf(m.part.transform) || m.part.transform.IsChildOf(rig.animator.transform)))
                rig.started = reset ? -1f : foxAnimationTime;
    }

    private sealed class FoxDragPose
    {
        public Transform source, copy;
        public Matrix4x4 panelFromWorld;
    }
    private readonly List<FoxDragPose> foxDragPoses = new List<FoxDragPose>();
    private readonly Dictionary<MeshFilter, SkinnedMeshRenderer> foxDragSkins = new Dictionary<MeshFilter, SkinnedMeshRenderer>();

    private void UpdateFoxyDragMeshes()
    {
        foreach (var pose in foxDragPoses)
        {
            if (pose.copy == null || pose.source == null || !pose.copy.gameObject.activeInHierarchy) continue;
            var matrix = pose.panelFromWorld * pose.source.localToWorldMatrix;
            pose.copy.localPosition = matrix.GetColumn(3);
            pose.copy.localRotation = matrix.rotation;
        }
        foreach (var pair in foxDragSkins)
        {
            if (pair.Key == null || pair.Value == null || !pair.Key.gameObject.activeInHierarchy) continue;
            pair.Value.BakeMesh(pair.Key.sharedMesh, true);
        }
    }

    private void SetupFoxyAnimations()
    {
        if (!IsFoxy) return;
        var things = FindLevelTransform("PlacementController/Objects/Things");
        int index = 0;
        foreach (Transform wrapper in things)
        {
            foxMotions.Add(new FoxMotion { target = wrapper, position = wrapper.localPosition,
                rotation = wrapper.localRotation, scale = wrapper.localScale, phase = index++ * 0.71f, duration = 4f });
        }
        foreach (var data in things.GetComponentsInChildren<Gameplay.Animations.SimpleAnimation>(true))
        {
            if (data.m_autoPlayMode != Gameplay.Animations.SimpleAnimation.AutoPlayMode.OnPlace &&
                data.m_autoPlayMode != Gameplay.Animations.SimpleAnimation.AutoPlayMode.AfterPlace &&
                !(data.m_autoPlayMode == Gameplay.Animations.SimpleAnimation.AutoPlayMode.Manual && data.transform.parent != things && data.GetComponentInParent<ObjectPart>() != null)) continue;
            float duration = Mathf.Max(CurveDuration(data.m_positionCurve), CurveDuration(data.m_rotationCurve), CurveDuration(data.m_scaleCurve));
            foxMotions.Add(new FoxMotion { target = data.transform, data = data, position = data.transform.localPosition,
                rotation = data.transform.localRotation, scale = data.transform.localScale,
                duration = Mathf.Max(0.1f, duration), phase = index++ * 0.17f });
        }
        var root = FindLevelTransform("PlacementController/Objects");
        foreach (var animator in root.GetComponentsInChildren<Animator>(true))
        {
            if (animator.runtimeAnimatorController == null) continue;
            var clip = animator.runtimeAnimatorController.animationClips
                .Where(c => c.length > 0f && c.name.IndexOf("FirstFrame", StringComparison.OrdinalIgnoreCase) < 0)
                .OrderByDescending(c => c.length).FirstOrDefault();
            if (clip == null) continue;
            var transforms = animator.GetComponentsInChildren<Transform>(true);
            var rest = transforms.Select(CaptureFoxPose).ToArray();
            clip.SampleAnimation(animator.gameObject, 0f);
            var reference = transforms.Select(CaptureFoxPose).ToArray();
            foreach (var pose in rest) RestoreFoxPose(pose);
            foxRigs.Add(new FoxRig { animator = animator, clip = clip, rest = rest, reference = reference });
        }
        Debug.Log("[PinWorld Playable] Foxy animations: curves=" + foxMotions.Count + " original rigs=" + foxRigs.Count);
    }

    private static float CurveValue(AnimationCurve curve, float time)
    {
        return curve != null && curve.length > 0 ? curve.Evaluate(time) : Mathf.Sin(time * Mathf.PI * 2f) * 0.5f;
    }

    private void AnimateFoxy()
    {
        if (!IsFoxy || paused || leaving) return;
        foxAnimationTime += Time.deltaTime;
        if (!FoxRevealed) return;
        foreach (var motion in foxMotions)
        {
            var t = motion.target;
            if (t == null) continue;
            var data = motion.data;
            if (data == null)
            {
                bool fox = t.name == "Fox_Head and body";
                t.localPosition = motion.position + Vector3.up * ((fox ? 0.012f : 0.045f) * Mathf.Sin(foxAnimationTime * 1.3f + motion.phase));
                if (fox) t.localRotation = motion.rotation * Quaternion.Euler(0f, 12f * Mathf.Sin(foxAnimationTime * 2f), 9f * Mathf.Sin(foxAnimationTime * 2.7f));
                continue;
            }
            if (motion.started < 0f) continue;
            float elapsed = (foxAnimationTime - motion.started) * Mathf.Max(0.01f, data.m_curveSpeed);
            float time = data.m_loop == Gameplay.Animations.SimpleAnimation.LoopMode.None
                ? Mathf.Min(elapsed, motion.duration) : Mathf.Repeat(elapsed, motion.duration);
            float p = CurveValue(data.m_positionCurve, time);
            float r = CurveValue(data.m_separatedCurves ? data.m_rotationCurve : data.m_positionCurve, time);
            float s = CurveValue(data.m_separatedCurves ? data.m_scaleCurve : data.m_positionCurve, time);
            // All current Level2 child motions use OffsetLocal. Handle Local too; other spaces retain the
            // original pose rather than interpreting end-of-level global launch offsets as idle movement.
            bool offset = data.m_space == Gameplay.Animations.SimpleAnimation.Space.OffsetLocal;
            if (!offset && data.m_space != Gameplay.Animations.SimpleAnimation.Space.Local) continue;
            if (data.m_animatePosition)
                t.localPosition = (offset ? motion.position : Vector3.zero) + Vector3.LerpUnclamped(data.m_startPosition, data.m_endPosition, p);
            if (data.m_animateRotation)
                t.localRotation = (offset ? motion.rotation : Quaternion.identity) * Quaternion.Euler(Vector3.LerpUnclamped(data.m_startRotation, data.m_endRotation, r));
            if (data.m_animateScale)
                t.localScale = offset ? Vector3.Scale(motion.scale, Vector3.one + data.m_endScale * s) : Vector3.LerpUnclamped(data.m_startScale, data.m_endScale, s);
        }
        // Hint geometry must follow the animated target, not the initial frozen pose.
        foreach (var e in entries.Where(e => e.ghost != null))
        {
            int child = 0;
            foreach (var m in e.members)
            foreach (var kv in m.renderers)
            {
                var src = kv.Key as MeshRenderer;
                var mf = src == null ? null : src.GetComponent<MeshFilter>();
                if (mf == null || mf.sharedMesh == null) continue;
                if (child >= e.ghost.transform.childCount) break;
                var hint = e.ghost.transform.GetChild(child++);
                hint.SetPositionAndRotation(src.transform.position, src.transform.rotation);
                hint.localScale = src.transform.lossyScale;
            }
        }
    }

    // The room was exported from a URP project but this build renders with the Built-in pipeline, so every
    // "Universal Render Pipeline/*" material falls back to the magenta error shader (the carpet was the most
    // visible one). Convert those to Standard, keeping texture + tint, so pieces and their panel copies show
    // their real pattern instead of a blank/magenta slot.
    private readonly Dictionary<Material, Material> builtinMaterials = new Dictionary<Material, Material>();

    private void FixIncompatibleShaders(Renderer[] renderers)
    {
        int converted = 0;
        foreach (var r in renderers)
        {
            if (r == null || r.gameObject.scene != gameObject.scene) continue;
            if (r is ParticleSystemRenderer || r is SpriteRenderer) continue;
            var blend = r.GetComponent<BlendToWhiteTexture>();
            var mats = blend != null ? (Material[])blend.GetColoredMaterials().Clone() : r.sharedMaterials;
            bool dirty = false;
            for (int i = 0; i < mats.Length; i++)
            {
                var builtin = ToBuiltin(mats[i]);
                if (builtin == null) continue;
                mats[i] = builtin;
                dirty = true;
            }
            if (dirty)
            {
                if (blend != null) blend.UseColoredMaterials(mats);
                else r.sharedMaterials = mats;
                converted++;
            }
        }
        if (converted > 0) Debug.Log("[PinWorld Playable] URP materials converted to Built-in: " + converted + " renderers.");
    }

    private Material ToBuiltin(Material src)
    {
        if (src == null || src.shader == null) return null;
        if (!src.shader.name.StartsWith("Universal Render Pipeline")) return null;
        Material converted;
        if (builtinMaterials.TryGetValue(src, out converted)) return converted;
        // PinWorld: convert to Custom/CustomLit (the room's own shader) instead of Standard. Standard relies on
        // scene ambient/skybox which is black in the built-in pipeline, so every converted URP piece rendered
        // near-black. CustomLit carries its own soft key light (>= 0.65) and reads _MainTex/_Color, matching the
        // rest of the room.
        var shader = Shader.Find("Custom/CustomLit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return null;
        converted = new Material(shader) { name = src.name + " (built-in)" };
        Texture tex = src.HasProperty("_BaseMap") ? src.GetTexture("_BaseMap") : null;
        if (tex == null && src.HasProperty("_MainTex")) tex = src.GetTexture("_MainTex");
        if (tex != null && converted.HasProperty("_MainTex")) converted.SetTexture("_MainTex", tex);
        var tint = src.HasProperty("_BaseColor") ? src.GetColor("_BaseColor")
                 : src.HasProperty("_Color") ? src.GetColor("_Color") : Color.white;
        if (converted.HasProperty("_Color")) converted.SetColor("_Color", tint);
        builtinMaterials[src] = converted;
        return converted;
    }

    private void SetupPanel()
    {
        var go = new GameObject("PinWorld Panel Camera");
        go.transform.SetParent(cam.transform, false);
        panelCam = go.AddComponent<Camera>();
        panelCam.CopyFrom(cam);
        panelCam.clearFlags = CameraClearFlags.Depth;
        panelCam.cullingMask = 1 << DragLayer;
        panelCam.depth = cam.depth + 1;
        panelCam.nearClipPlane = 0.05f;
        panelCam.farClipPlane = 40f;
        cam.cullingMask &= ~(1 << DragLayer);

        var levelCommon = FindInLoadedScenes("LevelCommon");
        panelRect = (levelCommon == null ? null : levelCommon.Find(PanelRectPath)) as RectTransform;
        if (IsFoxy && panelRect != null)
        {
            // LiquidImageWave exports have no working mesh update in built-in rendering.
            // Use the authored static outline, not its stale wave mesh or gamepad slot decorations.
            var line = panelRect.parent;
            foreach (var path in new[] { "BackLineSquare", "Corners", "Panel/ScrollPanel/Selection0", "Panel/ScrollPanel/Selection1", "Panel/ScrollPanel/Selection2" })
            {
                var decoration = line.Find(path);
                if (decoration != null) decoration.gameObject.SetActive(false);
            }
            var outline = line.GetComponent<Image>();
            if (outline != null) { outline.enabled = true; outline.color = Color.white; outline.raycastTarget = false; }
            var background = panelRect.GetComponent<Image>();
            if (background != null) background.color = new Color(0.78f, 0.56f, 0.61f, 0.25f);
        }
        var fill = levelCommon == null ? null : levelCommon.Find(ProgressFillPath);
        progressFill = fill == null ? null : fill.GetComponent<Image>();

        var shader = Shader.Find("Sprites/Default");
        if (shader != null)
        {
            ghostMaterial = new Material(shader) { color = new Color(1f, 0.96f, 0.86f, 0.4f) };
            hintMaterial = new Material(shader) { color = new Color(1f, 0.85f, 0.35f, 0.5f) };
        }
    }

    private static ObjectPart OwnerPart(Transform t, HashSet<ObjectPart> set)
    {
        for (; t != null; t = t.parent)
        {
            var p = t.GetComponent<ObjectPart>();
            if (p != null && set.Contains(p)) return p;
        }
        return null;
    }

    private static IEnumerable<ObjectPart> AncestorParts(ObjectPart p)
    {
        for (var t = p.transform.parent; t != null; t = t.parent)
        {
            var a = t.GetComponent<ObjectPart>();
            if (a != null) yield return a;
        }
    }

    private static bool CanCopyMesh(Renderer renderer)
    {
        if (renderer is SkinnedMeshRenderer skin) return skin.sharedMesh != null;
        if (!(renderer is MeshRenderer)) return false;
        var filter = renderer.GetComponent<MeshFilter>();
        return filter != null && filter.sharedMesh != null;
    }

    private static readonly System.Reflection.FieldInfo AutoplaceClonesField = typeof(ObjectPart).GetField(
        "_autoplaceClones", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

    private void CollectParts(Renderer[] renderers)
    {
        panelOrientation = cam.transform.rotation;
        var placement = FindLevelTransform("PlacementController");
        var root = IsFoxy ? placement?.Find("Objects") : placement?.Find("ObjectsRoot") ?? placement?.Find("Objects");
        var things = IsFoxy && root != null ? root.Find("Things") : null;
        var foxRoot = IsFoxy && root != null ? root.Find("Fox_Head and body") : null;
        if (IsFoxy && (things == null || foxRoot == null)) return;
        foxThings = things;
        IEnumerable<ObjectPart> source = IsFoxy ? things.GetComponentsInChildren<ObjectPart>().Concat(foxRoot.GetComponentsInChildren<ObjectPart>()) : root != null
            ? root.GetComponentsInChildren<ObjectPart>()
            : IsRoom ? FindObjectsOfType<ObjectPart>().Where(p => p.gameObject.scene == gameObject.scene) : Enumerable.Empty<ObjectPart>();
        if (IsFoxy && root != null)
            foreach (var p in root.GetComponentsInChildren<ObjectPart>())
                if (!p.transform.IsChildOf(things) && !p.transform.IsChildOf(foxRoot)) p.m_isPlaced = true;
        // m_dontAutoAddToPanel parts are unlocked mid-level by stubbed CompoundObjectsEventsHandler/ObjectPartAddToPanel;
        // without that chain they go straight into the panel queue so they still start as white models.
        var all = source.Where(p => root == null || p.transform != root).ToList(); // depth-first: parents before children
        var set = new HashSet<ObjectPart>(all);
        if (root != null)
        {
            var rootPart = root.GetComponent<ObjectPart>();
            if (rootPart != null) set.Add(rootPart); // ObjectsRoot owns only level-wide decoration; it stays in place
        }

        var members = new Dictionary<ObjectPart, Member>();
        foreach (var p in all)
        {
            // SpriteRenderer-only parts are NestingObject interact points (Point_*/Zoom_Box with the
            // NestingObjectZoomIconStencil "ObjectLockedIcon"), not assemblable meshes: they used to take a
            // panel slot with an empty clone because BuildPanelClone only rebuilds Mesh/SkinnedMesh renderers.
            var own = p.GetComponentsInChildren<Renderer>()
                .Where(r => r.enabled && OwnerPart(r.transform, set) == p && (IsLegacyPuzzle
                    ? !(r is ParticleSystemRenderer) && !(r is SpriteRenderer)
                    : CanCopyMesh(r) && (cam.cullingMask & (1 << r.gameObject.layer)) != 0)).ToList();
            if ((!IsLegacyPuzzle && (!p.enabled || p.m_isPlaced)) || own.Count == 0) continue;
            var b = own[0].bounds;
            foreach (var r in own.Skip(1)) b.Encapsulate(r.bounds);
            if (b.size.magnitude < 0.01f) continue;
            var t = p.transform;
            var m = new Member { part = p, center = b.center, size = b.size.magnitude };
            foreach (var r in own)
            {
                var blend = r.GetComponent<BlendToWhiteTexture>();
                m.renderers.Add(new KeyValuePair<Renderer, Material[]>(r,
                    blend != null ? blend.GetColoredMaterials() : r.sharedMaterials));
            }
            members[p] = m;
        }

        if (IsFoxy)
        {
            // Fox is one draggable item, including every mesh owned by its nested ObjectParts.
            var foxMembers = all.Where(p => p.transform.IsChildOf(foxRoot) && members.ContainsKey(p)).ToList();
            if (foxMembers.Count == 0) return;
            var lead = members[foxMembers[0]];
            foreach (var p in foxMembers.Skip(1))
            {
                lead.renderers.AddRange(members[p].renderers);
                members.Remove(p);
            }
            var bounds = lead.renderers[0].Key.bounds;
            foreach (var kv in lead.renderers) bounds.Encapsulate(kv.Key.bounds);
            lead.center = bounds.center;
            lead.size = bounds.size.magnitude;
        }

        // A shared group ID alone does not imply autoplace (notably the Lake variants).
        var byGroup = new Dictionary<int, Entry>();
        foreach (var p in all)
        {
            Member m;
            if (!members.TryGetValue(p, out m)) continue;
            bool group = p.m_groupID != 0 && (IsLegacyPuzzle || Equals(AutoplaceClonesField?.GetValue(p), true));
            Entry e;
            if (group && byGroup.TryGetValue(p.m_groupID, out e)) { e.members.Add(m); continue; }
            e = new Entry();
            e.members.Add(m);
            entries.Add(e);
            if (group) byGroup[p.m_groupID] = e;
        }
        foreach (var e in entries)
        {
            e.size = e.members.Max(x => x.size);
            e.name = e.lead.part.name + (e.members.Count > 1 ? " x" + e.members.Count : "");
        }

        // Order: larger structural pieces first, but never before the pieces they are attached to.
        var entryOf = new Dictionary<ObjectPart, Entry>();
        foreach (var e in entries) foreach (var m in e.members) entryOf[m.part] = e;
        var deps = entries.ToDictionary(e => e, e => new HashSet<Entry>(e.members
            .SelectMany(m => AncestorParts(m.part)).Where(entryOf.ContainsKey).Select(a => entryOf[a]).Where(x => x != e)));
        var pending = entries.ToList();
        var done = new HashSet<Entry>();
        while (pending.Count > 0)
        {
            Entry pick = null;
            foreach (var e in pending)
                if ((pick == null || e.size > pick.size) && deps[e].IsSubsetOf(done)) pick = e;
            if (pick == null) pick = pending[0];
            pending.Remove(pick);
            done.Add(pick);
            queue.Add(pick);
        }

        // Original design: unplaced pieces stay in the room as grey "white models" (ObjectPart.m_replaceMaterial,
        // DefaultOutlinedObject) and a real-colour copy is shown in the panel. Placing restores the real materials.
        foreach (var m in members.Values)
        {
            foreach (var kv in m.renderers)
                kv.Key.sharedMaterials = kv.Value.Select(WhiteModel).ToArray();
            m.part.m_isPlaced = false;
        }
        if (IsRoom) WhitenDecor(root, set);
        foreach (var part in set)
            if (part.m_isPlaced && CompoundObjectsEventsHandler.HasBlendTarget(part.m_onPlacedAtStartEvent))
                part.m_onPlacedAtStartEvent.Invoke();
        blendUnlockHandlers.Clear();
        foreach (var sceneRoot in gameObject.scene.GetRootGameObjects())
            foreach (var handler in sceneRoot.GetComponentsInChildren<CompoundObjectsEventsHandler>())
                if (handler.InitializeBlendUnlock()) blendUnlockHandlers.Add(handler);
        foreach (var r in renderers)
            if (r != null && r.gameObject.scene == gameObject.scene)
                collectSnapshot[r] = (r.enabled, r.gameObject.activeInHierarchy);
        if (IsFoxy)
        {
            foxEntry = entries.Single(e => e.lead.part.transform.IsChildOf(foxRoot));
            queue.Remove(foxEntry);
            queue.Insert(0, foxEntry);
            // Foxy needs the original bind pose before its source hierarchy is hidden.
            foreach (var e in entries) BuildPanelClone(e);
        }
        // Collect and measure before hiding: inactive renderers must not lose their bounds/ownership.
        if (foxThings != null)
        {
            foxThings.gameObject.SetActive(false);
            var backpack = root.Find("BackPack");
            if (backpack != null) backpack.gameObject.SetActive(false); // belongs to a later cutscene, not this puzzle
        }
        Debug.Log("[PinWorld Playable] Collected " + members.Count + " pieces in " + entries.Count + " panel items (" +
                  (all.Count - members.Count) + " without visible meshes skipped, " +
                  all.Count(x => x.m_dontAutoAddToPanel) + " dontAutoAddToPanel included).");
    }

    // Level-wide decoration (owned only by ObjectsRoot) also starts as white model in the original start screen;
    // only the room frame (ceiling plank, floor base, left window planks), the painted triangles, glass and
    // unlit helper lines keep their colours. Everything is restored on completion (cf. NewFloor/.../WhiteToColorAnim).
    private static readonly string[] DecorKeepColor = { "S_Celling", "S_RoomFloor", "Point_Left Window", "Triangular", "Glass", "Garden", "CollectableMonk" };
    private readonly List<KeyValuePair<Renderer, Material[]>> decorRenderers = new List<KeyValuePair<Renderer, Material[]>>();

    private void WhitenDecor(Transform root, HashSet<ObjectPart> set)
    {
        decorRenderers.Clear();
        if (root == null) return;
        var rootPart = root.GetComponent<ObjectPart>();
        foreach (var r in root.GetComponentsInChildren<Renderer>())
        {
            if (!r.enabled || r is ParticleSystemRenderer || OwnerPart(r.transform, set) != rootPart) continue;
            var path = Path(r.transform);
            if (DecorKeepColor.Any(path.Contains)) continue;
            var mats = r.sharedMaterials;
            if (!mats.Any(m => m != null && m.shader != null && m.shader.name == "Custom/CustomLit")) continue;
            decorRenderers.Add(new KeyValuePair<Renderer, Material[]>(r, mats));
            r.sharedMaterials = mats.Select(m => m != null && m.shader != null && m.shader.name == "Custom/CustomLit" ? WhiteModel(m) : m).ToArray();
        }
        Debug.Log("[PinWorld Playable] Decoration white-modelled: " + decorRenderers.Count + " renderers.");
    }

    private void RestoreDecor()
    {
        foreach (var kv in decorRenderers)
            if (kv.Key != null) kv.Key.sharedMaterials = kv.Value;
    }

    // Grey version of a material that keeps its texture/shading cues (the exported DefaultOutlinedObject relies on an
    // outline shader that cannot run here, so tint the piece's own material instead).
    private Material WhiteModel(Material src)
    {
        if (src == null) return null;
        Material w;
        if (whiteMaterials.TryGetValue(src, out w)) return w;
        w = new Material(src) { name = src.name + " (white model)" };
        if (w.HasProperty("_MainTex")) w.SetTexture("_MainTex", null);
        if (w.HasProperty("_BaseMap")) w.SetTexture("_BaseMap", null);
        var grey = new Color(WhiteModelTint, WhiteModelTint * 0.92f, WhiteModelTint * 0.82f, 1f);
        if (w.HasProperty("_Color")) w.SetColor("_Color", grey);
        if (w.HasProperty("_BaseColor")) w.SetColor("_BaseColor", grey);
        whiteMaterials[src] = w;
        return w;
    }

    // Panel/drag visual: copy of the lead piece's own meshes with its real materials, on the panel-only layer.
    private void BuildPanelClone(Entry e)
    {
        var lead = e.lead;
        var h = new GameObject("PinWorld Panel Item " + e.name).transform;
        SceneManager.MoveGameObjectToScene(h.gameObject, gameObject.scene);
        h.SetPositionAndRotation(lead.center, panelOrientation);
        var pts = new List<Vector3>();
        foreach (var kv in lead.renderers)
        {
            var r = kv.Key;
            Mesh mesh = null;
            var mf = r.GetComponent<MeshFilter>();
            bool skinned = r is SkinnedMeshRenderer;
            if (r is MeshRenderer && mf != null) mesh = mf.sharedMesh;
            else if (skinned)
            {
                mesh = new Mesh();
                ((SkinnedMeshRenderer)r).BakeMesh(mesh, true);
                bakedMeshes.Add(mesh);
            }
            if (mesh == null) continue;
            var g = new GameObject(r.name);
            g.layer = DragLayer;
            g.transform.SetParent(h, false);
            g.transform.SetPositionAndRotation(r.transform.position, r.transform.rotation);
            // Baked skinned meshes already contain the renderer's scale; static meshes take the transform's scale.
            g.transform.localScale = Div(skinned ? Vector3.one : r.transform.lossyScale, h.lossyScale);
            var filter = g.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            if (IsFoxy && skinned) foxDragSkins[filter] = (SkinnedMeshRenderer)r;
            var mr = g.AddComponent<MeshRenderer>();
            mr.sharedMaterials = kv.Value;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            // Safety net: the copy must occupy the same world box as the piece in the room (bone/import scale
            // differences on exported skinned meshes otherwise make the copy up to ~100x too large).
            var live = r.bounds;
            var copy = WorldBox(g.transform, mesh.bounds);
            if (live.size.magnitude > 1e-4f && copy.size.magnitude > 1e-4f)
            {
                float k = live.size.magnitude / copy.size.magnitude;
                if (k < 0.8f || k > 1.25f)
                {
                    g.transform.localScale *= k;
                    copy = WorldBox(g.transform, mesh.bounds);
                    scaleFixes++;
                }
                g.transform.position += live.center - copy.center;
            }
            if (IsFoxy)
                foxDragPoses.Add(new FoxDragPose { source = r.transform, copy = g.transform,
                    panelFromWorld = Matrix4x4.TRS(g.transform.localPosition, g.transform.localRotation, g.transform.localScale) * r.transform.worldToLocalMatrix });
            var toPanel = h.worldToLocalMatrix * g.transform.localToWorldMatrix;
            if (mesh.isReadable)
            {
                mesh.GetVertices(previewVertices);
                int step = Mathf.Max(1, previewVertices.Count / 600);
                for (int i = 0; i < previewVertices.Count; i += step) pts.Add(toPanel.MultiplyPoint3x4(previewVertices[i]));
            }
            else
            {
                var bb = mesh.bounds;
                for (int i = 0; i < 8; i++)
                    pts.Add(toPanel.MultiplyPoint3x4(bb.center + Vector3.Scale(bb.extents,
                        new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1))));
            }
        }
        h.gameObject.SetActive(false);
        e.holder = h;
        MeasureFit(e, pts);
    }

    private static Vector3 Div(Vector3 a, Vector3 b) { return new Vector3(a.x / b.x, a.y / b.y, a.z / b.z); }

    private int scaleFixes;
    private readonly Dictionary<Renderer, (bool enabled, bool active)> collectSnapshot = new Dictionary<Renderer, (bool, bool)>();

    private static Bounds WorldBox(Transform t, Bounds local)
    {
        var b = new Bounds(t.TransformPoint(local.center), Vector3.zero);
        for (int i = 0; i < 8; i++)
            b.Encapsulate(t.TransformPoint(local.center + Vector3.Scale(local.extents,
                new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1))));
        return b;
    }

    // Fit from the actual mesh points as seen in the panel orientation (camera right/up after the tilt).
    private void MeasureFit(Entry e, List<Vector3> localPts)
    {
        if (localPts.Count == 0) { e.fitCenter = Vector3.zero; e.fitSize = Mathf.Max(0.05f, e.size); return; }
        var view = Quaternion.Inverse(PanelTilt); // holder-local -> camera-local when holder.rotation = cam * tilt
        float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue, minZ = float.MaxValue, maxZ = float.MinValue;
        foreach (var p in localPts)
        {
            var v = PanelTilt * p;
            minX = Mathf.Min(minX, v.x); maxX = Mathf.Max(maxX, v.x);
            minY = Mathf.Min(minY, v.y); maxY = Mathf.Max(maxY, v.y);
            minZ = Mathf.Min(minZ, v.z); maxZ = Mathf.Max(maxZ, v.z);
        }
        e.fitSize = Mathf.Max(0.05f, Mathf.Max(maxX - minX, maxY - minY));
        e.fitCenter = view * new Vector3((minX + maxX) * 0.5f, (minY + maxY) * 0.5f, (minZ + maxZ) * 0.5f);
    }

    private void SetPanelPose(Entry e, Vector3 slotWorld, Quaternion rot, float scale)
    {
        var h = e.holder;
        h.rotation = rot;
        h.localScale = Vector3.one * scale;
        h.position = slotWorld - h.rotation * (e.fitCenter * scale);
    }

    // ---------------- doors / drawers ----------------
    // Rebuilt from the stubbed Gameplay.Objects.DoorObjectAnimator: its serialized data (_isOpenedByDefault,
    // _canClose, _insideObjectParts) and the scene's intact AnimatorControllers, which all expose the bool
    // "IsOpened" (Closed -> Open -> isOpen -> Close). Tapping toggles it; pieces listed in _insideObjectParts can
    // only be placed while their door is open (original tooltip: "objects that can only be placed by opening the door").
    private sealed class Door
    {
        public MonoBehaviour component;
        public Animator animator;
        public string name;
        public bool canClose;
        public bool isOpened;
        public ObjectPart owner;
        public readonly HashSet<ObjectPart> inside = new HashSet<ObjectPart>();
        public readonly List<Renderer> renderers = new List<Renderer>();
    }

    private static readonly int IsOpenedParam = Animator.StringToHash("IsOpened");
    private readonly List<Door> doors = new List<Door>();

    private void SetupDoors()
    {
        const System.Reflection.BindingFlags F = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
        foreach (var mb in FindObjectsOfType<DoorObjectAnimator>(true))
        {
            if (mb.gameObject.scene != gameObject.scene) continue;
            var t = mb.GetType();
            var door = new Door
            {
                component = mb,
                animator = mb.GetComponent<Animator>(),
                name = mb.gameObject.name,
                canClose = GetField(t, mb, "_canClose", F, true),
                isOpened = GetField(t, mb, "_isOpenedByDefault", F, false),
            };
            if (door.animator == null || door.animator.runtimeAnimatorController == null || !HasBool(door.animator, "IsOpened")) continue;

            var list = t.GetField("_insideObjectParts", F)?.GetValue(mb);
            var objs = list?.GetType().GetField("_objects", F)?.GetValue(list) as List<GameObject>;
            if (objs != null)
                foreach (var go in objs.Where(g => g != null))
                    foreach (var p in go.GetComponentsInChildren<ObjectPart>(true)) door.inside.Add(p);

            var insideRoots = objs == null ? new List<Transform>() : objs.Where(g => g != null).Select(g => g.transform).ToList();
            foreach (var r in mb.GetComponentsInChildren<Renderer>(true))
                if (!(r is ParticleSystemRenderer) && !insideRoots.Any(root => r.transform.IsChildOf(root))) door.renderers.Add(r);

            for (var p = mb.transform; p != null; p = p.parent)
            {
                var part = p.GetComponent<ObjectPart>();
                if (part != null && !door.inside.Contains(part)) { door.owner = part; break; }
            }
            door.animator.SetBool(IsOpenedParam, door.isOpened);
            doors.Add(door);
        }
        Debug.Log("[PinWorld Playable] Doors: " + string.Join(", ", doors.Select(d => d.name + "(inside=" + d.inside.Count + ")")));
    }

    private static bool GetField(Type t, object o, string name, System.Reflection.BindingFlags f, bool fallback)
    {
        var fi = t.GetField(name, f);
        return fi != null && fi.FieldType == typeof(bool) ? (bool)fi.GetValue(o) : fallback;
    }

    private static bool HasBool(Animator a, string name)
    {
        try { return a.parameters.Any(p => p.name == name && p.type == AnimatorControllerParameterType.Bool); }
        catch { return false; }
    }

    private bool DoorUsable(Door d)
    {
        if (d.owner == null) return true;
        var e = entries.FirstOrDefault(x => x.members.Any(m => m.part == d.owner));
        return e == null || e.placed; // not a panel piece (fixed) or already assembled
    }

    private Door ClosedDoorFor(Entry e)
    {
        foreach (var d in doors)
            if (!d.isOpened && e.members.Any(m => d.inside.Contains(m.part))) return d;
        return null;
    }

    private void SetDoor(Door d, bool open)
    {
        if (d.isOpened == open) return;
        d.isOpened = open;
        d.animator.SetBool(IsOpenedParam, open);
        lastEvent = (open ? "opened " : "closed ") + d.name;
        Debug.Log("[PinWorld Playable] Door " + lastEvent);
    }

    // Screen-space door pick: a raycast hit on the door's own geometry wins; otherwise the smallest door whose
    // projected renderer bounds contain the click (doors nest, e.g. the secret box inside the right door).
    private Door DoorAt(Vector2 screen)
    {
        var ray = cam.ScreenPointToRay(screen);
        foreach (var hit in Physics.RaycastAll(ray, 200f).OrderBy(h => h.distance))
        {
            Door best = null;
            foreach (var d in doors)
                if (hit.transform.IsChildOf(d.component.transform) && !d.inside.Any(p => p != null && hit.transform.IsChildOf(p.transform)))
                    if (best == null || d.component.transform.IsChildOf(best.component.transform)) best = d;
            if (best != null) return best;
        }
        Door pick = null;
        float pickArea = float.MaxValue;
        foreach (var d in doors)
        {
            Rect r;
            if (!ScreenRect(d.renderers, out r) || !r.Contains(screen)) continue;
            float area = r.width * r.height;
            if (area < pickArea) { pick = d; pickArea = area; }
        }
        return pick;
    }

    private bool ScreenRect(List<Renderer> rs, out Rect rect)
    {
        rect = default(Rect);
        bool any = false;
        float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
        foreach (var r in rs)
        {
            if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) continue;
            var b = r.bounds;
            for (int i = 0; i < 8; i++)
            {
                var c = b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                var s = cam.WorldToScreenPoint(c);
                if (s.z <= 0) continue;
                x0 = Mathf.Min(x0, s.x); y0 = Mathf.Min(y0, s.y); x1 = Mathf.Max(x1, s.x); y1 = Mathf.Max(y1, s.y);
                any = true;
            }
        }
        if (any) rect = Rect.MinMaxRect(x0, y0, x1, y1);
        return any;
    }

    private bool TapDoorAt(Vector2 screen)
    {
        if (PanelScreenRect().Contains(screen)) return false;
        var d = DoorAt(screen);
        if (d == null) return false;
        if (!DoorUsable(d)) { ShowToast("先把这件家具放好，才能打开"); lastEvent = "door locked " + d.name; return true; }
        if (d.isOpened && !d.canClose) return true;
        SetDoor(d, !d.isOpened);
        return true;
    }

    private void ShowToast(string text)
    {
        toast = text;
        toastUntil = Time.unscaledTime + 2.2f;
    }

    private void WireButtons()
    {
        var wired = new List<string>();
        foreach (var b in FindObjectsOfType<Button>(true))
        {
            if (b == null || (b.gameObject.scene != gameObject.scene && b.gameObject.scene.name != "HUD")) continue;
            var path = Path(b.transform);
            UnityEngine.Events.UnityAction action = null;
            if (b.name == "PauseButton") action = TogglePause;
            else if (path.Contains("HintButtonContainer")) action = ShowHint;
            else if (path.Contains("TutorialButton")) action = () => startTime = Time.unscaledTime;
            else if (path.Contains("Camera4DragObject") && b.name == "ScrollViewUpButton") action = () => Scroll(-1);
            else if (path.Contains("Camera4DragObject") && b.name == "ScrollViewDownButton") action = () => Scroll(1);
            if (action == null && IsFoxy && (b.name == "PhotoModeButton" || b.name == "CameraButton")) action = TogglePhotoMode;
            if (action == null && !IsRoom && b.name == "MapButton") action = ReturnToMap;
            if (action == null && IsFoxy && b.name == "MainMenuButton") action = ReturnToMap;
            if (action == null) continue;
            b.onClick.AddListener(action);
            b.interactable = true;
            wired.Add(path);
        }
        Debug.Log("[PinWorld Playable] Wired buttons: " + string.Join(", ", wired));
    }

    // ---------------- panel layout ----------------
    // Screen-space rect of the ObjectsPanel background; falls back to a right-hand column if the panel is unavailable.
    private Rect PanelScreenRect()
    {
        if (panelRect != null && panelRect.gameObject.activeInHierarchy)
        {
            var canvas = panelRect.GetComponentInParent<Canvas>();
            var uiCam = canvas == null || canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : (canvas.worldCamera != null ? canvas.worldCamera : cam);
            var corners = new Vector3[4];
            panelRect.GetWorldCorners(corners);
            var pts = corners.Select(c => RectTransformUtility.WorldToScreenPoint(uiCam, c)).ToArray();
            var r = Rect.MinMaxRect(pts.Min(p => p.x), pts.Min(p => p.y), pts.Max(p => p.x), pts.Max(p => p.y));
            if (r.width > 40 && r.height > 120 && r.xMin >= -5 && r.xMax <= Screen.width + 5) return r;
        }
        return new Rect(Screen.width * 0.83f, Screen.height * 0.15f, Screen.width * 0.13f, Screen.height * 0.7f);
    }

    private Vector2 SlotScreenCenter(int slot, out float slotPx)
    {
        var r = PanelScreenRect();
        float h = r.height / SlotCount;
        slotPx = Mathf.Min(r.width, h);
        return new Vector2(r.center.x, r.yMax - (slot + 0.5f) * h);
    }

    private float WorldPerPixel(float depth)
    {
        return 2f * depth * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) / Screen.height;
    }

    private int SlotOf(Entry e)
    {
        int i = queue.IndexOf(e) - scroll;
        return i >= 0 && i < SlotCount ? i : -1;
    }

    private IEnumerable<Entry> Visible() { return !FoxRevealed ? queue.Where(e => e == foxEntry) : queue.Skip(scroll).Take(SlotCount); }

    private void Scroll(int delta)
    {
        if (dragging != null || completed || !FoxRevealed) return;
        int max = Mathf.Max(0, queue.Count - SlotCount);
        int next = Mathf.Clamp(scroll + delta, 0, max);
        if (next == scroll) return;
        scroll = next;
        foreach (var e in queue) e.returning = false;
        lastEvent = "scroll " + scroll;
    }

    private void LayoutPanel()
    {
        bool revealed = FoxRevealed;
        for (int i = 0; i < queue.Count; i++)
        {
            var e = queue[i];
            int slot = i - scroll;
            bool visible = slot >= 0 && slot < SlotCount && (revealed || e == foxEntry);
            bool show = visible || e == dragging || e.returning;
            if (show && e.holder == null) BuildPanelClone(e);
            if (e.holder != null && e.holder.gameObject.activeSelf != show) e.holder.gameObject.SetActive(show);
            if (!visible || e == dragging || e.returning) continue;
            float slotPx;
            var sp = SlotScreenCenter(slot, out slotPx);
            e.panelScale = slotPx * SlotFill * WorldPerPixel(PanelDepth) / e.fitSize;
            var rot = cam.transform.rotation * PanelTilt * Quaternion.AngleAxis(Mathf.Sin(Time.unscaledTime * 0.8f + slot) * 20f, Vector3.up);
            SetPanelPose(e, panelCam.ScreenToWorldPoint(new Vector3(sp.x, sp.y, PanelDepth)), rot, e.panelScale);
        }
    }

    // ---------------- snapping ----------------
    // Targets are read from the live renderers so pieces inside an opened drawer/door follow it.
    private static Vector3 LiveCenter(Member m)
    {
        Bounds? b = null;
        foreach (var kv in m.renderers)
        {
            if (kv.Key == null) continue;
            if (b == null) b = kv.Key.bounds; else { var x = b.Value; x.Encapsulate(kv.Key.bounds); b = x; }
        }
        if (b.HasValue) m.center = b.Value.center;
        return m.center;
    }

    private float SnapRadius(Entry e)
    {
        float dist = Vector3.Distance(cam.transform.position, LiveCenter(e.lead));
        var cfg = e.lead.part.m_snapConfig;
        if (cfg != null) return cfg.m_snapDistance + cfg.m_placeDistanceCoef * dist + cfg.m_placeObjectSizeCoef * e.size;
        return 0.6f + 0.03f * dist; // fallback when the SnapConfig reference is missing
    }

    private float TargetDepth(Entry e) { return Mathf.Max(0.5f, Vector3.Dot(LiveCenter(e.lead) - cam.transform.position, cam.transform.forward)); }

    private float SnapRadiusPx(Entry e)
    {
        float wpp = WorldPerPixel(TargetDepth(e));
        float pieceHalfPx = 0.35f * e.size / wpp; // large pieces snap when dropped anywhere over their own outline
        if (IsFoxy)
            return Mathf.Clamp(Mathf.Max(SnapRadius(e) / wpp, pieceHalfPx), Screen.height * 0.035f, Screen.height * 0.075f);
        return Mathf.Max(Screen.height * 0.09f, SnapRadius(e) / wpp, pieceHalfPx);
    }

    private Vector2 TargetScreen(Entry e, Vector2 near)
    {
        Vector2 best = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
        float bestD = float.PositiveInfinity;
        foreach (var m in e.members)
        {
            var projected = cam.WorldToScreenPoint(LiveCenter(m));
            if (!IsLegacyPuzzle && !IsDropPoint(projected)) continue;
            Vector2 s = projected;
            float d = Vector2.Distance(s, near);
            if (d < bestD) { best = s; bestD = d; }
        }
        // Large floor/wall pieces can have their centre behind the inventory or outside the viewport.
        // Snap to their visible projected surface, never to inventory pixels. Keep the same rule for real input.
        var viewport = Rect.MinMaxRect(4f, 4f, Screen.width - 4f, Screen.height - 4f);
        var panel = PanelScreenRect();
        foreach (var member in e.members)
        foreach (var renderer in member.renderers)
        {
            if (renderer.Key == null) continue;
            Rect bounds;
            if (!ScreenRect(new List<Renderer> { renderer.Key }, out bounds)) continue;
            bounds = Rect.MinMaxRect(Mathf.Max(bounds.xMin, viewport.xMin), Mathf.Max(bounds.yMin, viewport.yMin),
                Mathf.Min(bounds.xMax, viewport.xMax), Mathf.Min(bounds.yMax, viewport.yMax));
            if (bounds.width <= 0f || bounds.height <= 0f) continue;
            var point = new Vector2(Mathf.Clamp(near.x, bounds.xMin, bounds.xMax), Mathf.Clamp(near.y, bounds.yMin, bounds.yMax));
            if (panel.Contains(point)) point.x = Mathf.Min(bounds.xMax, panel.xMin - 8f);
            if (!bounds.Contains(point) || panel.Contains(point)) continue;
            // Require the pointer ray to meet the world-space bounds: projected AABB alone overaccepts thin pieces.
            float hit;
            if (!renderer.Key.bounds.IntersectRay(cam.ScreenPointToRay(point), out hit)) continue;
            float distance = Vector2.Distance(point, near);
            if (distance < bestD || panel.Contains(best) || !viewport.Contains(best)) { best = point; bestD = distance; }
        }
        return best;
    }

    private Vector2 HolderScreen(Entry e)
    {
        if (e.holder == null) LayoutPanel();
        var h = e.holder;
        return panelCam.WorldToScreenPoint(h.position + h.rotation * (e.fitCenter * h.localScale.x));
    }

    // ---------------- input (shared by mouse and IPC simulation) ----------------
    public bool BeginDrag(Vector2 screen)
    {
        if (!ready || completed || paused || intro || photoMode || leaving || cam == null || dragging != null) return false;
        Entry best = null;
        float bestDist = float.MaxValue;
        foreach (var e in Visible().Where(x => !x.placed && !x.returning))
        {
            float slotPx;
            SlotScreenCenter(Math.Max(0, SlotOf(e)), out slotPx);
            float d = Vector2.Distance(screen, HolderScreen(e));
            if (d <= Mathf.Max(40f, slotPx * 0.5f) && d < bestDist) { best = e; bestDist = d; }
        }
        if (best == null) return false;
        // Reframe an unreachable target before the player starts moving the piece.
        if (!IsLegacyPuzzle && !IsDropPoint(TargetScreen(best, screen))) FocusHintTarget(best);
        dragging = best;
        if (IsFoxy) StartFoxyRig(best, false);
        var bh = best.holder;
        dragWorld = bh.position + bh.rotation * (best.fitCenter * bh.localScale.x);
        dragRot = bh.rotation;
        dragScaleGoal = bh.localScale;
        ShowGhost(best, true, ghostMaterial);
        lastEvent = "pick " + best.name;
        Debug.Log("[PinWorld Playable] Pick " + best.name + " at " + screen);
        Drag(screen);
        return true;
    }

    private Vector3 dragWorld;
    private Quaternion dragRot;

    public void Drag(Vector2 screen)
    {
        if (dragging == null) return;
        dragWorld = panelCam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, PanelDepth));
        // Over the panel the piece keeps its slot size; over the room it is shown exactly as large as its white
        // model at the target (perspective-correct), so it matches the surrounding objects.
        bool overPanel = PanelScreenRect().Contains(screen);
        float trueScale = PanelDepth / TargetDepth(dragging);
        dragScaleGoal = Vector3.one * (overPanel ? dragging.panelScale : trueScale);
        dragRot = overPanel ? cam.transform.rotation * PanelTilt : cam.transform.rotation;
        var h = dragging.holder;
        SetPanelPose(dragging, dragWorld, h.rotation, h.localScale.x);
    }

    public void EndDrag(Vector2 screen)
    {
        if (dragging == null) return;
        Drag(screen);
        var e = dragging;
        dragging = null;
        ShowGhost(e, false, null);
        float d = Vector2.Distance(screen, TargetScreen(e, screen));
        float r = SnapRadiusPx(e);
        var blocker = ClosedDoorFor(e);
        // Never accept a drop back in the panel or onto a target behind the camera.
        bool targetVisible = !IsLegacyPuzzle || e.members.Any(m => cam.WorldToScreenPoint(LiveCenter(m)).z > cam.nearClipPlane);
        bool canSnap = targetVisible && (IsLegacyPuzzle ? !PanelScreenRect().Contains(screen) : IsDropPoint(screen)) && d <= r;
        if (canSnap && blocker != null)
        {
            lastEvent = "blocked " + e.name + " by closed " + blocker.name;
            ShowToast("先打开柜门，再把它放进去");
            StartCoroutine(ReturnToSlot(e));
        }
        else if (canSnap) Place(e);
        else
        {
            lastEvent = "missed " + e.name + " dPx=" + d.ToString("F0") + " rPx=" + r.ToString("F0");
            StartCoroutine(ReturnToSlot(e));
        }
        Debug.Log("[PinWorld Playable] " + lastEvent);
    }

    private void Place(Entry e)
    {
        foreach (var m in e.members)
        {
            foreach (var kv in m.renderers) if (kv.Key != null) kv.Key.sharedMaterials = kv.Value;
            m.part.m_isPlaced = true;
            try { if (m.part.m_onPlaceEvent != null) m.part.m_onPlaceEvent.Invoke(); }
            catch (Exception ex) { Debug.LogWarning("[PinWorld Playable] m_onPlaceEvent failed on " + m.part.name + ": " + ex.Message); }
            foreach (var handler in blendUnlockHandlers)
                if (handler != null) handler.NotifyBlendUnlockPlacement(m.part);
            if (!IsFoxy) StartCoroutine(Pop(m.part.transform, m.part.transform.localScale));
        }
        if (e.holder != null) Destroy(e.holder.gameObject);
        e.holder = null;
        e.placed = true;
        if (IsFoxy)
        {
            StartFoxyRig(e, false);
            if (e == foxEntry)
            {
                foxThings.gameObject.SetActive(true);
                foreach (var p in e.lead.part.transform.parent.GetComponentsInChildren<ObjectPart>(true)) p.m_isPlaced = true;
            }
            foreach (var motion in foxMotions.Where(x => x.data != null))
                if (e.members.Any(m => motion.target.IsChildOf(m.part.transform) || m.part.transform.IsChildOf(motion.target)))
                    motion.started = foxAnimationTime;
        }
        queue.Remove(e);
        scroll = Mathf.Clamp(scroll, 0, Mathf.Max(0, queue.Count - SlotCount));
        lastEvent = "placed " + e.name;
        UpdateProgress();
        if (queue.Count == 0 && !completed) StartCoroutine(CompleteRoutine());
    }

    private IEnumerator Pop(Transform t, Vector3 scale)
    {
        for (float k = 0; k < 1f && t != null; k += Time.unscaledDeltaTime / 0.25f)
        {
            t.localScale = scale * (1f + 0.08f * Mathf.Sin(k * Mathf.PI));
            yield return null;
        }
        if (t != null) t.localScale = scale;
    }

    private IEnumerator ReturnToSlot(Entry e)
    {
        if (IsFoxy) StartFoxyRig(e, true);
        e.returning = true;
        var h = e.holder;
        var from = h.position + h.rotation * (e.fitCenter * h.localScale.x);
        var fromRot = h.rotation;
        float fromScale = h.localScale.x;
        for (float k = 0; k < 1f && e.returning && h != null; k += Time.unscaledDeltaTime / 0.25f)
        {
            int slot = SlotOf(e);
            if (slot < 0) break;
            float slotPx;
            var sp = SlotScreenCenter(slot, out slotPx);
            var to = panelCam.ScreenToWorldPoint(new Vector3(sp.x, sp.y, PanelDepth));
            float s = 1f - (1f - k) * (1f - k);
            SetPanelPose(e, Vector3.Lerp(from, to, s), Quaternion.Slerp(fromRot, cam.transform.rotation * PanelTilt, s), Mathf.Lerp(fromScale, e.panelScale, s));
            yield return null;
        }
        e.returning = false;
    }

    private void ShowGhost(Entry e, bool show, Material material)
    {
        if (!show || material == null)
        {
            if (e.ghost != null) Destroy(e.ghost);
            e.ghost = null;
            return;
        }
        if (e.ghost != null) Destroy(e.ghost);
        e.ghost = new GameObject("PinWorld Target Hint " + e.name);
        SceneManager.MoveGameObjectToScene(e.ghost, gameObject.scene);
        foreach (var m in e.members)
        foreach (var rkv in m.renderers)
        {
            var src = rkv.Key as MeshRenderer;
            var mf = src != null ? src.GetComponent<MeshFilter>() : null;
            if (mf == null || mf.sharedMesh == null) continue;
            var g = new GameObject("hint");
            g.transform.SetParent(e.ghost.transform, false);
            g.transform.SetPositionAndRotation(src.transform.position, src.transform.rotation);
            g.transform.localScale = src.transform.lossyScale;
            g.AddComponent<MeshFilter>().sharedMesh = mf.sharedMesh;
            var mr = g.AddComponent<MeshRenderer>();
            mr.sharedMaterials = Enumerable.Repeat(material, Mathf.Max(1, mf.sharedMesh.subMeshCount)).ToArray();
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }

    // ---------------- hint / pause / completion ----------------
    public void ShowHint()
    {
        if (!ready || completed || paused || intro || photoMode || leaving || noPuzzle || dragging != null) return;
        var e = Visible().FirstOrDefault(x => !x.returning);
        if (e == null) return;
        if (!IsLegacyPuzzle) FocusHintTarget(e);
        StopCoroutine("HintRoutine");
        StartCoroutine(HintRoutine(e));
        if (ClosedDoorFor(e) != null) ShowToast("这件物品在柜子里，先点击柜门打开");
        lastEvent = "hint " + e.name;
    }

    private GameObject activeHint;

    private Vector3 levelViewPivot, levelViewOffset;

    private void FocusHintTarget(Entry e)
    {
        var target = LiveCenter(e.lead);
        if (IsDropPoint(cam.WorldToScreenPoint(target))) return;

        ObjectFocusCamera focus = e.lead.part.m_objectFocusCamera;
        for (var t = e.lead.part.transform; focus == null && t != null; t = t.parent)
            focus = t.GetComponent<ObjectFocusCamera>();
        var offset = focus != null && focus != levelFocus ? FocusPosition(focus) - target : levelViewOffset;
        if (offset.sqrMagnitude < 0.001f) offset = -cam.transform.forward;
        // An authored focus can describe a different staging set (Travel); keep the local shot inside the clip range.
        float maxDistance = Mathf.Min(cam.farClipPlane * 0.8f, levelViewOffset.magnitude * 2f);
        float minDistance = Mathf.Max(cam.nearClipPlane + e.lead.size, e.lead.size * 1.5f);
        float distance = Mathf.Min(Mathf.Max(offset.magnitude, minDistance), Mathf.Max(maxDistance, minDistance));
        pivot = target;
        baseOffset = offset.normalized * distance;
        yaw = pitch = 0f;
        zoom = 1f;
        ApplyOrbit();
        baseRight = cam.transform.right;
        orbiting = false;
        LayoutPanel();
    }

    private bool IsDropPoint(Vector3 projected) => projected.z > cam.nearClipPlane &&
        projected.z < cam.farClipPlane && IsDropPoint((Vector2)projected);

    private bool IsDropPoint(Vector2 screen) => screen.x >= 4f && screen.x <= Screen.width - 4f &&
        screen.y >= 4f && screen.y <= Screen.height - 4f && !PanelScreenRect().Contains(screen);

    private IEnumerator HintRoutine(Entry e)
    {
        if (activeHint != null) Destroy(activeHint);
        ShowGhost(e, true, hintMaterial);
        var ghost = e.ghost;
        activeHint = ghost;
        float end = Time.unscaledTime + 2.5f;
        while (Time.unscaledTime < end && ghost != null && e.ghost == ghost && activeHint == ghost && !e.placed)
        {
            var c = hintMaterial.color;
            c.a = 0.35f + 0.25f * Mathf.Sin(Time.unscaledTime * 6f);
            hintMaterial.color = c;
            yield return null;
        }
        if (ghost != null && e.ghost == ghost) ShowGhost(e, false, null);
    }

    public void TogglePause()
    {
        if (!ready || completed || leaving) return;
        if (dragging != null) EndDrag(new Vector2(-1000f, -1000f));
        orbiting = false;
        paused = !paused;
        Time.timeScale = paused ? 0f : 1f;
        lastEvent = paused ? "paused" : "resumed";
    }

    private IEnumerator CompleteRoutine()
    {
        completed = true;
        finishTime = Time.unscaledTime;
        RestoreDecor();
        PinWorldEntryFlow.MarkLevelCompleted(gameObject.scene.name);
        foreach (var e in entries) ShowGhost(e, false, null);
        if (IsFoxy) SetGameplayUIVisible(false);
        Debug.Log("[PinWorld Playable] Level complete: all " + entries.Count + " items placed.");
        yield return new WaitForSecondsRealtime(0.6f);
        var fromPos = cam.transform.position;
        var fromRot = cam.transform.rotation;
        var finishPivot = IsLegacyPuzzle ? pivot : levelViewPivot;
        var toPos = completedCameraPos ?? (finishPivot + (IsLegacyPuzzle ? baseOffset : levelViewOffset));
        var toRot = Quaternion.LookRotation(finishPivot - toPos);
        for (float k = 0; k < 1f; k += Time.unscaledDeltaTime / 2.2f)
        {
            float s = Mathf.SmoothStep(0f, 1f, k);
            cam.transform.SetPositionAndRotation(Vector3.Lerp(fromPos, toPos, s), Quaternion.Slerp(fromRot, toRot, s));
            yield return null;
        }
        cam.transform.SetPositionAndRotation(toPos, toRot);
        yield return new WaitForSecondsRealtime(0.4f);
        showComplete = true;
    }

    private void UpdateProgress()
    {
        if (progressFill == null || entries.Count == 0) return;
        float ratio = entries.Count(x => x.placed) / (float)entries.Count;
        if (progressFill.sprite != null)
        {
            progressFill.type = Image.Type.Filled;
            progressFill.fillMethod = Image.FillMethod.Horizontal;
            progressFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            progressFill.fillAmount = ratio;
        }
        else
        {
            var rt = progressFill.rectTransform;
            if (rt.pivot.x != 0f)
            {
                var size = rt.rect.size;
                rt.anchoredPosition += new Vector2((0f - rt.pivot.x) * size.x, 0f);
                rt.pivot = new Vector2(0f, rt.pivot.y);
            }
            rt.localScale = new Vector3(Mathf.Max(0.0001f, ratio), 1f, 1f);
        }
    }

    // ---------------- camera ----------------
    private void ApplyOrbit()
    {
        var offset = Quaternion.AngleAxis(yaw, Vector3.up) * (Quaternion.AngleAxis(pitch, baseRight) * baseOffset) * zoom;
        var pos = pivot + offset;
        cam.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(pivot - pos));
    }

    private void HandleInput()
    {
        Vector2 mouse = Input.mousePosition;
        if (Input.GetMouseButtonDown(0))
        {
            bool overUI = UnityEngine.EventSystems.EventSystem.current != null && UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject();
            if (!BeginDrag(mouse) && !PanelScreenRect().Contains(mouse) && !overUI && !OverFoxyControls(mouse))
            { orbiting = true; orbitMoved = false; orbitPress = mouse; lastMouse = mouse; }
        }
        else if (Input.GetMouseButtonDown(1)) { orbiting = true; orbitMoved = false; orbitPress = mouse; lastMouse = mouse; }

        if (dragging != null && Input.GetMouseButton(0)) Drag(mouse);
        else if (orbiting && (Input.GetMouseButton(0) || Input.GetMouseButton(1)))
        {
            if (!orbitMoved && Vector2.Distance(mouse, orbitPress) > 6f) orbitMoved = true;
            if (orbitMoved)
            {
                var delta = mouse - lastMouse;
                yaw = Mathf.Clamp(yaw + delta.x * 0.15f, IsFoxy ? -180f : -35f, IsFoxy ? 180f : 35f);
                pitch = Mathf.Clamp(pitch - delta.y * 0.12f, IsFoxy ? -25f : -12f, IsFoxy ? 35f : 18f);
                ApplyOrbit();
            }
            lastMouse = mouse;
        }

        if (Input.GetMouseButtonUp(0) && dragging != null) EndDrag(mouse);
        else if (Input.GetMouseButtonUp(0) && orbiting && !orbitMoved) TapDoorAt(mouse);
        if (!Input.GetMouseButton(0) && !Input.GetMouseButton(1)) orbiting = false;

        float wheel = Input.mouseScrollDelta.y;
        if (Mathf.Abs(wheel) > 0.01f && dragging == null)
        {
            if (PanelScreenRect().Contains(mouse)) Scroll(wheel > 0 ? -1 : 1);
            else { zoom = Mathf.Clamp(zoom * (1f - wheel * 0.08f), 0.55f, 1.25f); ApplyOrbit(); }
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (photoMode) TogglePhotoMode(); else TogglePause();
        }
        if (Input.GetKeyDown(KeyCode.H)) ShowHint();
        if (IsFoxy && Input.GetKeyDown(KeyCode.P)) TogglePhotoMode();
        if (photoMode && Input.GetKeyDown(KeyCode.Space)) TakePhoto();
    }

    private void Update()
    {
        if (!ready || leaving || PinWorldEntryFlow.IsLoading) return;
        if (noPuzzle)
        {
            if (Input.GetKeyDown(KeyCode.Escape)) ReturnToMap();
            else if (cam != null) HandleInput();
            return;
        }
        if (cam == null || panelCam == null) return;
        AnimateFoxy();
        if ((!completed || photoMode) && !paused && !intro) HandleInput();
        else if (IsFoxy && completed && showComplete && Input.GetKeyDown(KeyCode.P)) TogglePhotoMode();
        else if (paused && Input.GetKeyDown(KeyCode.Escape)) TogglePause();
        LayoutPanel();
        if (photoMode)
            foreach (var e in queue) if (e.holder != null) e.holder.gameObject.SetActive(false);
        if (dragging != null)
        {
            var h = dragging.holder;
            float k = 1f - Mathf.Exp(-14f * Time.unscaledDeltaTime);
            float scale = Mathf.Lerp(h.localScale.x, dragScaleGoal.x, k);
            SetPanelPose(dragging, dragWorld, Quaternion.Slerp(h.rotation, dragRot, k), scale);
            if (dragging.ghost != null && ghostMaterial != null)
            {
                Vector2 mouse = Input.mousePosition;
                bool near = Vector2.Distance(mouse, TargetScreen(dragging, mouse)) <= SnapRadiusPx(dragging);
                var c = ghostMaterial.color;
                c.a = near ? 0.65f : 0.3f + 0.1f * Mathf.Sin(Time.unscaledTime * 4f);
                ghostMaterial.color = c;
            }
        }
    }

    // ---------------- Level2 photo / return flow ----------------
    private void SetGameplayUIVisible(bool visible)
    {
        if (visible)
        {
            foreach (var go in photoHidden) if (go != null) go.SetActive(true);
            photoHidden.Clear();
            return;
        }
        var common = FindInLoadedScenes("LevelCommon");
        if (common == null) return;
        foreach (var path in new[] { "Canvas", "HUDCanvas", "PanelCanvas", "Main Camera/Camera4DragObject/BackCanvas", "Main Camera/Camera4DragObject/PanelCanvas", "Main Camera/Camera4DragObject/ObjectsPanel" })
        {
            var t = common.Find(path);
            if (t == null || !t.gameObject.activeSelf || photoHidden.Contains(t.gameObject)) continue;
            photoHidden.Add(t.gameObject);
            t.gameObject.SetActive(false);
        }
    }

    public void TogglePhotoMode()
    {
        if (!IsFoxy || !ready || intro || paused || leaving || takingPhoto || (completed && !showComplete)) return;
        if (dragging != null) EndDrag(new Vector2(-1000f, -1000f));
        photoMode = !photoMode;
        orbiting = false;
        if (photoMode) SetGameplayUIVisible(false);
        else if (!completed) SetGameplayUIVisible(true);
        // Completion animation may have chosen a different pose. Orbit starts from the current photo view.
        baseOffset = cam.transform.position - pivot;
        baseRight = cam.transform.right;
        yaw = pitch = 0f;
        zoom = 1f;
        lastEvent = photoMode ? "photo mode" : "photo closed";
    }

    public void TakePhoto()
    {
        if (!photoMode || takingPhoto || leaving) return;
        StartCoroutine(PhotoRoutine());
    }

    private IEnumerator PhotoRoutine()
    {
        takingPhoto = true;
        yield return new WaitForEndOfFrame(); // OnGUI and legacy canvases are hidden for this whole frame.
        var shot = ScreenCapture.CaptureScreenshotAsTexture();
        try
        {
            string folder = System.IO.Path.Combine(Application.persistentDataPath, "Photos");
            System.IO.Directory.CreateDirectory(folder);
            string file = System.IO.Path.Combine(folder, gameObject.scene.name + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png");
            System.IO.File.WriteAllBytes(file, shot.EncodeToPNG());
            lastEvent = "photo saved " + file;
            ShowToast("照片已保存到 Photos 文件夹");
            Debug.Log("[PinWorld Playable] " + lastEvent);
        }
        catch (Exception ex)
        {
            ShowToast("照片保存失败");
            Debug.LogWarning("[PinWorld Playable] Photo save failed: " + ex.Message);
        }
        finally
        {
            if (shot != null) Destroy(shot);
            takingPhoto = false;
        }
        photoFlashUntil = Time.unscaledTime + 0.18f;
    }

    public bool CanReturnFromCompletion => showComplete && !paused && !photoMode && !leaving;

    public void ReturnFromCompletion()
    {
        if (CanReturnFromCompletion) ReturnToMap();
    }

    public void ReturnToMap()
    {
        if (!ready || leaving || takingPhoto) return;
        if (PinWorldEntryFlow.ReturnToMap()) BeginLeaving();
    }

    private void BeginLeaving()
    {
        leaving = true;
        paused = false;
        Time.timeScale = 1f;
    }

    private bool OverFoxyControls(Vector2 screen)
    {
        if (!IsFoxy) return false;
        var point = new Vector2(screen.x, Screen.height - screen.y);
        return point.y > Screen.height * 0.88f;
    }

    private void DrawFoxyControls(float W, float H, GUIStyle label, Color cream)
    {
        var button = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(H * 0.019f) };
        if (!intro && !paused && showComplete && !photoMode)
        {
            if (GUI.Button(new Rect(W * 0.48f, H * 0.90f, W * 0.04f, H * 0.045f), "◉", button)) TogglePhotoMode();
            if (GUI.Button(new Rect(W * 0.91f, H * 0.95f, W * 0.085f, H * 0.045f), "返回地图 ›", button)) ReturnFromCompletion();
        }
        if (photoMode)
        {
            ShadowLabel(new Rect(W * 0.2f, H * 0.9f, W * 0.6f, H * 0.035f), "拖动旋转视角 · 滚轮缩放 · 空格拍照 · Esc 返回", label, cream);
            if (GUI.Button(new Rect(W * 0.43f, H * 0.945f, W * 0.14f, H * 0.045f), "拍摄照片", button)) TakePhoto();
            if (Time.unscaledTime < toastUntil) ShadowLabel(new Rect(W * 0.2f, H * 0.82f, W * 0.6f, H * 0.05f), toast, label, cream);
        }
        if (Time.unscaledTime < photoFlashUntil)
            Panel(new Rect(0, 0, W, H), new Color(1f, 1f, 1f, Mathf.Clamp01((photoFlashUntil - Time.unscaledTime) / 0.18f)));
    }

    // ---------------- UI ----------------
    private static void ShadowLabel(Rect rect, string text, GUIStyle style, Color color)
    {
        var prev = style.normal.textColor;
        style.normal.textColor = new Color(0f, 0f, 0f, 0.45f);
        GUI.Label(new Rect(rect.x + 2, rect.y + 2, rect.width, rect.height), text, style);
        style.normal.textColor = color;
        GUI.Label(rect, text, style);
        style.normal.textColor = prev;
    }

    private static void Panel(Rect box, Color color)
    {
        var prev = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(box, Texture2D.whiteTexture);
        GUI.color = prev;
    }

    private void OnGUI()
    {
        if (!ready || cam == null || takingPhoto || leaving) return;
        float H = Screen.height, W = Screen.width;
        if (noPuzzle)
        {
            var back = new Rect(W * 0.81f, H * 0.93f, W * 0.17f, H * 0.055f);
            if (starsFinale != null && !string.IsNullOrEmpty(starsFinale.CurrentSubtitle))
            {
                var subtitle = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleCenter, wordWrap = true, fontSize = Mathf.RoundToInt(H * 0.024f)
                };
                var box = new Rect(W * 0.15f, H * 0.66f, W * 0.70f, H * 0.23f);
                Panel(box, new Color(0f, 0f, 0f, 0.55f));
                ShadowLabel(box, starsFinale.CurrentSubtitle, subtitle, Color.white);
            }
            if (GUI.Button(back, "返回地图"))
            {
                if (CanReturnFromCompletion) ReturnFromCompletion();
                else ReturnToMap();
            }
            return;
        }
        var label = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(H * 0.022f) };
        var cream = new Color(1f, 0.97f, 0.9f, 1f);
        if (IsFoxy) DrawFoxyControls(W, H, label, cream);
        if (photoMode) return;
        if (IsFoxy && !completed)
            foreach (var e in entries.Where(e => e.ghost != null))
            {
                var target = cam.WorldToScreenPoint(LiveCenter(e.lead));
                if (target.z <= cam.nearClipPlane) continue;
                float size = H * 0.06f;
                var marker = new GUIStyle(label) { fontSize = Mathf.RoundToInt(size), normal = { textColor = cream } };
                GUI.Label(new Rect(target.x - size * 0.5f, H - target.y - size * 0.5f, size, size), "◎", marker);
            }
        DrawSubtitle(W, H);

        if (!completed)
        {
            int placed = entries.Count(x => x.placed);
            if (!IsFoxy) ShadowLabel(new Rect(W * 0.3f, H * 0.045f, W * 0.4f, H * 0.04f), "已放置 " + placed + " / " + entries.Count, label, cream);
            var panel = PanelScreenRect();
            if (queue.Count > SlotCount && !IsFoxy)
            {
                var small = new GUIStyle(label) { fontSize = Mathf.RoundToInt(H * 0.018f) };
                ShadowLabel(new Rect(panel.x, H - panel.y + 4f, panel.width, H * 0.03f), (scroll + 1) + "-" + Mathf.Min(queue.Count, scroll + SlotCount) + " / " + queue.Count, small, cream);
            }
            if (!intro && Time.unscaledTime > subtitleEnd && Time.unscaledTime - startTime < 10f)
                ShadowLabel(new Rect(0, H * 0.09f, W * 0.8f, H * 0.05f), IsFoxy ? "拖动右侧彩色物件到漂浮目标 · 空白处旋转 · 滚轮缩放 · H 提示" : HintText, label, cream);
            if (!string.IsNullOrEmpty(toast) && Time.unscaledTime < toastUntil)
            {
                var tr = new Rect(W * 0.3f, H * 0.8f, W * 0.4f, H * 0.055f);
                Panel(tr, new Color(0.25f, 0.16f, 0.1f, 0.75f));
                ShadowLabel(tr, toast, label, cream);
            }
        }

        if (paused)
        {
            Panel(new Rect(0, 0, W, H), new Color(0f, 0f, 0f, 0.45f));
            float w = W * 0.24f, h = H * 0.34f;
            var box = new Rect((W - w) / 2, (H - h) / 2, w, h);
            Panel(box, new Color(0.36f, 0.24f, 0.16f, 0.92f));
            var title = new GUIStyle(label) { fontSize = Mathf.RoundToInt(h * 0.12f) };
            ShadowLabel(new Rect(box.x, box.y + h * 0.04f, w, h * 0.2f), "暂停", title, cream);
            var btn = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(h * 0.075f) };
            if (GUI.Button(new Rect(box.x + w * 0.15f, box.y + h * 0.3f, w * 0.7f, h * 0.16f), "继续游戏", btn)) TogglePause();
            if (GUI.Button(new Rect(box.x + w * 0.15f, box.y + h * 0.52f, w * 0.7f, h * 0.16f), "重新开始", btn)) Restart();
            if (GUI.Button(new Rect(box.x + w * 0.15f, box.y + h * 0.74f, w * 0.7f, h * 0.16f), IsFoxy ? "返回地图" : "返回菜单", btn)) { if (IsFoxy) ReturnToMap(); else ReturnToMenu(); }
        }

        if (showComplete && IsFoxy)
            ShadowLabel(new Rect(0, H * 0.955f, W, H * 0.04f), "关卡完成！", label, cream);
        if (showComplete && !IsFoxy)
        {
            float w = W * 0.28f, h = H * 0.3f;
            var box = new Rect((W - w) / 2, (H - h) / 2, w, h);
            Panel(box, new Color(0.36f, 0.24f, 0.16f, 0.9f));
            var title = new GUIStyle(label) { fontSize = Mathf.RoundToInt(h * 0.15f) };
            ShadowLabel(new Rect(box.x, box.y + h * 0.06f, w, h * 0.25f), "关卡完成！", title, cream);
            int secs = Mathf.RoundToInt(finishTime - startTime);
            var info = new GUIStyle(label) { fontSize = Mathf.RoundToInt(h * 0.075f) };
            ShadowLabel(new Rect(box.x, box.y + h * 0.33f, w, h * 0.15f), "共放置 " + entries.Count + " 件物品    用时 " + (secs / 60) + ":" + (secs % 60).ToString("00"), info, cream);
            var btn = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(h * 0.08f) };
            if (GUI.Button(new Rect(box.x + w * 0.08f, box.y + h * 0.62f, w * 0.38f, h * 0.22f), "重新开始", btn)) Restart();
            if (GUI.Button(new Rect(box.x + w * 0.54f, box.y + h * 0.62f, w * 0.38f, h * 0.22f), IsRoom ? "返回菜单" : "返回地图", btn))
            {
                if (IsRoom) ReturnToMenu(); else ReturnFromCompletion();
            }
        }
    }

    public void Restart()
    {
        if (!ready || leaving || takingPhoto) return;
        if (PinWorldEntryFlow.RestartLevel()) BeginLeaving();
        else ShowToast("当前场景无法重新加载");
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        if (!Application.CanStreamedLevelBeLoaded(MenuScene)) { Debug.LogError("[PinWorld Playable] Menu scene not in build settings: " + MenuScene); return; }
        PinWorldEntryFlow.OpenMenu();
    }

    // ---------------- IPC helpers (automated, NOT physical mouse input) ----------------
    private static string Path(Transform t) { return t.parent == null ? t.name : Path(t.parent) + "/" + t.name; }

    public static string FoxAnimationAudit()
    {
        var i = Instance;
        if (i == null || !i.IsFoxy) return "Foxy playable required";
        var report = new System.Text.StringBuilder();
        float clock = i.foxAnimationTime;
        var starts = i.foxRigs.Select(r => r.started).ToArray();
        try
        {
            for (int n = 0; n < i.foxRigs.Count; n++)
            {
                var rig = i.foxRigs[n];
                rig.started = clock;
                i.LateUpdate();
                var before = rig.rest.Select(p => CaptureFoxPose(p.target)).ToArray();
                var skins = rig.animator.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                var vertices = new List<Vector3[]>();
                var mesh = new Mesh();
                foreach (var skin in skins) { skin.BakeMesh(mesh); vertices.Add(mesh.vertices); }
                i.foxAnimationTime = clock + rig.clip.length * 0.37f;
                i.LateUpdate();
                int changed = before.Count(p => Vector3.Distance(p.position, p.target.localPosition) > 0.00001f ||
                    Quaternion.Angle(p.rotation, p.target.localRotation) > 0.01f || Vector3.Distance(p.scale, p.target.localScale) > 0.00001f);
                float delta = 0f;
                for (int s = 0; s < skins.Length; s++)
                {
                    skins[s].BakeMesh(mesh);
                    var after = mesh.vertices;
                    for (int v = 0; v < after.Length; v++) delta = Mathf.Max(delta, Vector3.Distance(vertices[s][v], after[v]));
                }
                Destroy(mesh);
                report.AppendLine("RIG " + Path(rig.animator.transform) + " clip=" + rig.clip.name + " changedTargets=" + changed + " vertexDelta=" + delta.ToString("G6"));
                rig.started = starts[n];
                i.foxAnimationTime = clock;
            }
            bool revealed = i.foxEntry.placed;
            bool thingsActive = i.foxThings.gameObject.activeSelf;
            var curveStarts = i.foxMotions.Select(m => m.started).ToArray();
            try
            {
                i.foxEntry.placed = true;
                i.foxThings.gameObject.SetActive(true);
                foreach (var motion in i.foxMotions.Where(m => m.data != null))
                {
                    motion.started = clock;
                    i.foxAnimationTime = clock;
                    i.AnimateFoxy();
                    var before = CaptureFoxPose(motion.target);
                    float delta = 0f;
                    for (int sample = 1; sample <= 9; sample++)
                    {
                        i.foxAnimationTime = clock + motion.duration * sample / 10f / Mathf.Max(0.01f, motion.data.m_curveSpeed);
                        i.AnimateFoxy();
                        delta = Mathf.Max(delta, Vector3.Distance(before.position, motion.target.localPosition) +
                            Quaternion.Angle(before.rotation, motion.target.localRotation) + Vector3.Distance(before.scale, motion.target.localScale));
                    }
                    report.AppendLine("CURVE " + Path(motion.target) + " targetDelta=" + delta.ToString("G6") + " mode=" + motion.data.m_autoPlayMode);
                    motion.started = -1f;
                    motion.target.localPosition = motion.position;
                    motion.target.localRotation = motion.rotation;
                    motion.target.localScale = motion.scale;
                }
            }
            finally
            {
                i.foxEntry.placed = revealed;
                i.foxThings.gameObject.SetActive(thingsActive);
                for (int n = 0; n < curveStarts.Length; n++) i.foxMotions[n].started = curveStarts[n];
                i.foxAnimationTime = clock;
            }
            foreach (var e in i.entries)
            {
                var rigs = i.foxRigs.Where(r => e.members.Any(m => r.animator.transform.IsChildOf(m.part.transform) || m.part.transform.IsChildOf(r.animator.transform))).ToArray();
                var curves = i.foxMotions.Where(r => r.data != null && e.members.Any(m => r.target.IsChildOf(m.part.transform) || m.part.transform.IsChildOf(r.target))).ToArray();
                report.AppendLine("ENTRY " + e.name + " rigs=" + rigs.Length + " curves=" + curves.Length +
                    (rigs.Length + curves.Length == 0 ? " NO_AUTHORED_ANIMATION" : ""));
            }
        }
        finally
        {
            i.foxAnimationTime = clock;
            for (int n = 0; n < starts.Length; n++) i.foxRigs[n].started = starts[n];
            i.LateUpdate();
        }
        return report.ToString();
    }

    public static string Diagnose()
    {
        var sb = new System.Text.StringBuilder();
        var i = Instance;
        var c = Camera.main;
        if (c == null) return "no camera";
        sb.AppendLine("CAM pos=" + c.transform.position.ToString("F2") + " mask=" + c.cullingMask + " screen=" + Screen.width + "x" + Screen.height);
        if (i == null || !i.ready) return sb.Append("playable not ready").ToString();
        sb.AppendLine("PANEL rect=" + i.PanelScreenRect() + " source=" + (i.panelRect != null ? Path(i.panelRect) : "fallback") + " pivot=" + i.pivot.ToString("F2") + " completeCam=" + i.completedCameraPos);
        sb.AppendLine("ITEMS entries=" + i.entries.Count + " pieces=" + i.entries.Sum(e => e.members.Count) + " groups=" + i.entries.Count(e => e.members.Count > 1) + " queue=" + i.queue.Count + " scroll=" + i.scroll);
        foreach (var e in i.Visible())
        {
            float slotPx;
            var slot = i.SlotScreenCenter(i.SlotOf(e), out slotPx);
            sb.AppendLine(" S" + i.SlotOf(e) + " " + e.name + " slot=" + slot.ToString("F0") + " holder=" + i.HolderScreen(e).ToString("F0") + " active=" + e.holder.gameObject.activeInHierarchy
                          + " scale=" + e.holder.localScale.x.ToString("F3") + " fit=" + e.fitSize.ToString("F2") + " fillPx=" + (e.fitSize * e.holder.localScale.x / i.WorldPerPixel(PanelDepth)).ToString("F0") + "/" + slotPx.ToString("F0")
                          + " target=" + i.TargetScreen(e, slot).ToString("F0") + " snapPx=" + i.SnapRadiusPx(e).ToString("F0"));
        }
        sb.AppendLine("ORDER " + string.Join(", ", i.queue.Take(12).Select(e => e.name)));
        // Size check: copy at in-room drag scale vs. the white model it must match (ratio should be ~1).
        int bad = 0;
        var worst = new List<string>();
        foreach (var e in i.entries.Where(x => !x.placed && x.holder != null))
        {
            float copyPx = e.fitSize * (PanelDepth / i.TargetDepth(e)) / i.WorldPerPixel(PanelDepth);
            float roomPx = e.lead.size / i.WorldPerPixel(i.TargetDepth(e));
            float ratio = copyPx / Mathf.Max(1f, roomPx);
            if (ratio > 1.6f || ratio < 0.4f) { bad++; if (worst.Count < 8) worst.Add(e.name + " x" + ratio.ToString("F1")); }
        }
        sb.AppendLine("SIZECHECK unplaced=" + i.entries.Count(x => !x.placed) + " mismatched=" + bad + " scaleFixes=" + i.scaleFixes + (worst.Count > 0 ? " worst: " + string.Join(", ", worst) : ""));
        return sb.ToString();
    }

    public static string Status()
    {
        var i = Instance;
        if (i == null) return "no-playable";
        return "scene=" + i.gameObject.scene.name + " entries=" + i.entries.Count + " placed=" + i.entries.Count(x => x.placed) + " remaining=" + i.queue.Count + " scroll=" + i.scroll +
               " completed=" + i.completed + " showComplete=" + i.showComplete + " paused=" + i.paused + " photo=" + i.photoMode +
               " motions=" + i.foxMotions.Count + " triggeredCurves=" + i.foxMotions.Count(m => m.started >= 0f) + " revealed=" + i.FoxRevealed + " rigClips=" + i.foxRigs.Count + " activeRigs=" + i.foxRigs.Count(r => r.started >= 0f) + " last=" + i.lastEvent +
               " | visible: " + string.Join("; ", i.Visible().Select(e => e.name));
    }

    public static string SimulateDrag(int slot, bool toTarget)
    {
        var i = Instance;
        if (i == null || !i.ready) throw new InvalidOperationException("Playable not ready.");
        var e = i.Visible().ElementAtOrDefault(slot);
        if (e == null) throw new InvalidOperationException("No panel item in slot " + slot + ".");
        Vector2 from = i.HolderScreen(e);
        if (!i.BeginDrag(from)) throw new InvalidOperationException("Pick failed at " + from);
        Vector2 to = toTarget ? i.TargetScreen(e, from) : new Vector2(Screen.width * 0.04f, Screen.height * 0.5f);
        if (toTarget && !i.IsLegacyPuzzle && !i.IsDropPoint(to))
        {
            i.EndDrag(new Vector2(-1000f, -1000f));
            throw new InvalidOperationException("No visible drop target for " + Path(e.lead.part.transform));
        }
        for (int s = 1; s <= 10; s++) i.Drag(Vector2.Lerp(from, to, s / 10f));
        i.EndDrag(to);
        return Status();
    }

    public static string SimulateSolve(int count)
    {
        var i = Instance;
        if (i == null || !i.ready) throw new InvalidOperationException("Playable not ready.");
        int n = 0;
        // count < 0: solve only until every door's own furniture piece is assembled (doors become tappable),
        // skipping items gated behind still-closed doors so the door test starts with real closed doors.
        bool untilDoors = count < 0;
        while ((untilDoors || n < count) && i.queue.Count > 0)
        {
            if (untilDoors && i.doors.All(i.DoorUsable)) break;
            int before = i.queue.Count;
            var next = i.Visible().FirstOrDefault();
            var gate = next == null ? null : i.ClosedDoorFor(next);
            if (gate != null && untilDoors)
            {
                // move the gated item behind the others instead of opening its door
                i.queue.Remove(next); i.queue.Add(next);
                if (i.queue.Take(i.queue.Count).All(x => i.ClosedDoorFor(x) != null)) break;
                continue;
            }
            if (gate != null) i.SetDoor(gate, true); // automated run: open the door the player would tap first
            // Search only camera poses available through normal orbit/zoom controls. No direct placement.
            var from = i.HolderScreen(next);
            var target = i.TargetScreen(next, from);
            if (i.IsLegacyPuzzle && (i.PanelScreenRect().Contains(target) || target.x < 4 || target.x > Screen.width - 4 || target.y < 4 || target.y > Screen.height - 4))
            {
                bool found = false;
                foreach (float z in new[] { 1.25f, 1f, 0.8f, 0.55f })
                {
                    foreach (float y in new[] { 0f, -35f, 35f })
                    {
                        foreach (float p in new[] { 0f, -12f, 18f })
                        {
                            i.zoom = z; i.yaw = y; i.pitch = p; i.ApplyOrbit(); i.LayoutPanel();
                            target = i.TargetScreen(next, i.HolderScreen(next));
                            found = !i.PanelScreenRect().Contains(target) && target.x >= 4 && target.x <= Screen.width - 4 && target.y >= 4 && target.y <= Screen.height - 4;
                            if (found) break;
                        }
                        if (found) break;
                    }
                    if (found) break;
                }
            }
            SimulateDrag(0, true);
            if (i.queue.Count == before) throw new InvalidOperationException("Item did not snap: " + i.lastEvent);
            n++;
        }
        return "solved " + n + " | " + Status();
    }

    public static string DoorStatus()
    {
        var i = Instance;
        var sb = new System.Text.StringBuilder();
        for (int k = 0; k < i.doors.Count; k++)
        {
            var d = i.doors[k];
            Rect r;
            bool on = i.ScreenRect(d.renderers, out r);
            var st = d.animator.GetCurrentAnimatorStateInfo(0);
            var clips = d.animator.GetCurrentAnimatorClipInfo(0);
            sb.AppendLine("DOOR " + k + " " + d.name + " opened=" + d.isOpened + " param=" + d.animator.GetBool(IsOpenedParam)
                          + " usable=" + i.DoorUsable(d) + " owner=" + (d.owner != null ? d.owner.name : "none") + " inside=" + d.inside.Count
                          + " clip=" + (clips.Length > 0 ? clips[0].clip.name : "none") + " t=" + st.normalizedTime.ToString("F2")
                          + " localRot=" + d.component.transform.localEulerAngles.ToString("F1") + " localPos=" + d.component.transform.localPosition.ToString("F3")
                          + " screen=" + (on ? r.center.ToString("F0") : "off"));
        }
        return sb.Length == 0 ? "no doors" : sb.ToString();
    }

    // Tap the door's projected centre through the same path as a real click (TapDoorAt), NOT a direct state set.
    public static string SimulateDoorTap(int index)
    {
        var i = Instance;
        var d = i.doors[index];
        Rect r;
        if (!i.ScreenRect(d.renderers, out r)) throw new InvalidOperationException("Door off screen: " + d.name);
        bool handled = i.TapDoorAt(r.center);
        var hit = i.DoorAt(r.center);
        return "tap " + d.name + " at " + r.center.ToString("F0") + " handled=" + handled + " pickedDoor=" + (hit != null ? hit.name : "none") + " last=" + i.lastEvent;
    }

    // Try to drop the first gated panel item while its door is closed: must be refused (blocked).
    public static string SimulateGatedDrop()
    {
        var i = Instance;
        var e = i.queue.FirstOrDefault(x => i.ClosedDoorFor(x) != null);
        if (e == null) return "no gated item remaining";
        int pos = i.queue.IndexOf(e);
        i.scroll = Mathf.Clamp(pos, 0, Mathf.Max(0, i.queue.Count - SlotCount));
        int slot = i.SlotOf(e);
        foreach (var q in i.queue) q.returning = false;
        i.LayoutPanel();
        Vector2 from = i.HolderScreen(e);
        Vector2 to = i.TargetScreen(e, from);
        if (!i.BeginDrag(from)) throw new InvalidOperationException("Pick failed at " + from + " slot " + slot);
        for (int s = 1; s <= 10; s++) i.Drag(Vector2.Lerp(from, to, s / 10f));
        i.EndDrag(to);
        return "gated drop " + e.name + " -> placed=" + e.placed + " last=" + i.lastEvent;
    }

    // Per-slot render dump: what the panel copy actually draws and where it lands on screen.
    public static string EntryDump(string filter)
    {
        var i = Instance;
        var sb = new System.Text.StringBuilder();
        for (int n = 0; n < i.entries.Count; n++)
        {
            var e = i.entries[n];
            if (!string.IsNullOrEmpty(filter) && e.name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 && !e.members.Any(m => Path(m.part.transform).IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)) continue;
            sb.AppendLine("ENTRY #" + n + " " + e.name + " members=" + e.members.Count + " path=" + Path(e.lead.part.transform));
            foreach (var kv in e.lead.renderers)
                sb.AppendLine("  SRC " + Path(kv.Key.transform) + " " + kv.Key.GetType().Name + " mats=" + string.Join("|", kv.Value.Select(m => m == null ? "null" : m.name + "<" + m.shader.name + "> main=" + (m.HasProperty("_MainTex") && m.GetTexture("_MainTex") != null ? m.GetTexture("_MainTex").name : "none") + " col=" + (m.HasProperty("_Color") ? m.GetColor("_Color").ToString("F2") : "-"))));
            foreach (var r in e.lead.part.GetComponentsInChildren<Renderer>(true))
                if (!e.lead.renderers.Any(kv => kv.Key == r))
                    sb.AppendLine("  NOTOWN " + Path(r.transform) + " enabled=" + r.enabled + " active=" + r.gameObject.activeInHierarchy + " mats=" + string.Join("|", r.sharedMaterials.Select(m => m == null ? "null" : m.name)));
        }
        return sb.Length == 0 ? "no entry matches " + filter : sb.ToString();
    }

    public static string SlotDump()
    {
        var i = Instance;
        var sb = new System.Text.StringBuilder();
        foreach (var e in i.Visible())
        {
            sb.AppendLine("SLOT " + i.SlotOf(e) + " " + e.name + " holderActive=" + e.holder.gameObject.activeInHierarchy + " scale=" + e.holder.localScale.x.ToString("F4") + " fit=" + e.fitSize.ToString("F2") + " fitCenter=" + e.fitCenter.ToString("F2"));
            foreach (var kv in e.lead.renderers)
                sb.AppendLine("  SRC " + kv.Key.GetType().Name + " " + kv.Key.name + " enabled=" + kv.Key.enabled + " bounds=" + kv.Key.bounds.size.ToString("F2")
                              + " mats=" + string.Join("|", kv.Value.Select(m => m == null ? "null" : m.name + "<" + m.shader.name + " q" + m.renderQueue + ">")));
            foreach (var r in e.holder.GetComponentsInChildren<Renderer>(true))
            {
                var mf = r.GetComponent<MeshFilter>();
                var b = r.bounds;
                var a = i.panelCam.WorldToScreenPoint(b.min);
                var c = i.panelCam.WorldToScreenPoint(b.max);
                sb.AppendLine("  CLONE " + r.name + " layer=" + r.gameObject.layer + " enabled=" + r.enabled + " visible=" + r.isVisible
                              + " mesh=" + (mf != null && mf.sharedMesh != null ? mf.sharedMesh.name + " v" + mf.sharedMesh.vertexCount + " sub" + mf.sharedMesh.subMeshCount + " readable=" + mf.sharedMesh.isReadable : "none")
                              + " worldSize=" + b.size.ToString("F3") + " screen=" + ((Vector2)a).ToString("F0") + ".." + ((Vector2)c).ToString("F0") + " z=" + a.z.ToString("F2"));
            }
        }
        return sb.ToString();
    }

    // Shader census for all active renderers in loaded scenes (to find remaining dummy-exported shaders in use).
    public static string ShaderCensus()
    {
        var counts = new Dictionary<string, int>();
        for (int s = 0; s < SceneManager.sceneCount; s++)
        {
            var sc = SceneManager.GetSceneAt(s);
            if (!sc.isLoaded) continue;
            foreach (var root in sc.GetRootGameObjects())
            foreach (var r in root.GetComponentsInChildren<Renderer>())
            {
                if (!r.enabled || !r.gameObject.activeInHierarchy) continue;
                foreach (var m in r.sharedMaterials)
                {
                    string key = r.GetType().Name + " " + (m == null ? "<null>" : m.shader.name);
                    int c; counts.TryGetValue(key, out c); counts[key] = c + 1;
                }
            }
        }
        var lines = counts.OrderByDescending(kv => kv.Value).Select(kv => kv.Value + " " + kv.Key).ToList();
        // Live particle systems: which ones actually emit (source of on-screen dots).
        for (int s = 0; s < SceneManager.sceneCount; s++)
        {
            var sc = SceneManager.GetSceneAt(s);
            if (!sc.isLoaded) continue;
            foreach (var root in sc.GetRootGameObjects())
            foreach (var ps in root.GetComponentsInChildren<ParticleSystem>())
            {
                var pr = ps.GetComponent<ParticleSystemRenderer>();
                var mat = pr != null ? pr.sharedMaterial : null;
                lines.Add("PS " + Path(ps.transform) + " alive=" + ps.particleCount + " max=" + ps.main.maxParticles
                          + " size=" + ps.main.startSize.constantMin.ToString("F3") + "-" + ps.main.startSize.constantMax.ToString("F3")
                          + " mode=" + (pr != null ? pr.renderMode.ToString() : "none")
                          + " mat=" + (mat == null ? "null" : mat.name + "<" + mat.shader.name + ">")
                          + " tex=" + (mat != null && mat.HasProperty("_BaseMap") && mat.GetTexture("_BaseMap") != null ? mat.GetTexture("_BaseMap").name : "none"));
            }
        }
        return string.Join("\n", lines);
    }

    // Size forensics for mismatched entries: source renderer bounds vs. mesh-derived boxes vs. the panel copy.
    public static string SizeDump()
    {
        var i = Instance;
        var sb = new System.Text.StringBuilder();
        foreach (var e in i.entries.Where(x => !x.placed && x.holder != null))
        {
            float copyPx = e.fitSize * (PanelDepth / i.TargetDepth(e)) / i.WorldPerPixel(PanelDepth);
            float roomPx = e.lead.size / i.WorldPerPixel(i.TargetDepth(e));
            float ratio = copyPx / Mathf.Max(1f, roomPx);
            if (ratio <= 1.6f && ratio >= 0.4f && !e.lead.renderers.Any(kv => kv.Key is SkinnedMeshRenderer)) continue;
            sb.AppendLine("ENTRY " + e.name + " ratio=" + ratio.ToString("F2") + " leadSize=" + e.lead.size.ToString("F3") + " fitSize=" + e.fitSize.ToString("F3"));
            float hs = e.holder.lossyScale.x;
            foreach (var kv in e.lead.renderers)
            {
                var r = kv.Key;
                sb.Append("  " + r.GetType().Name + " " + r.name + " rBounds=" + r.bounds.size.magnitude.ToString("F3") + " lossy=" + r.transform.lossyScale.ToString("F3"));
                var smr = r as SkinnedMeshRenderer;
                if (smr != null)
                {
                    var b1 = new Mesh(); smr.BakeMesh(b1, true);
                    var b0 = new Mesh(); smr.BakeMesh(b0, false);
                    sb.Append(" local=" + smr.localBounds.size.magnitude.ToString("F3") + " offscreen=" + smr.updateWhenOffscreen
                              + " bakeScaled=" + WorldBox(r.transform, b1.bounds).size.magnitude.ToString("F3")
                              + " bakeUnscaled=" + WorldBox(r.transform, b0.bounds).size.magnitude.ToString("F3")
                              + " shared=" + (smr.sharedMesh != null ? WorldBox(r.transform, smr.sharedMesh.bounds).size.magnitude.ToString("F3") : "none")
                              + " bones=" + (smr.bones == null ? 0 : smr.bones.Length) + " root=" + (smr.rootBone != null ? smr.rootBone.name + smr.rootBone.lossyScale.ToString("F2") : "none"));
                    Destroy(b1); Destroy(b0);
                }
                else
                {
                    var mf = r.GetComponent<MeshFilter>();
                    if (mf != null && mf.sharedMesh != null) sb.Append(" meshBox=" + WorldBox(r.transform, mf.sharedMesh.bounds).size.magnitude.ToString("F3"));
                }
                var clone = e.holder.Cast<Transform>().FirstOrDefault(t => t.name == r.name);
                if (clone != null)
                {
                    var cr = clone.GetComponent<Renderer>();
                    sb.Append(" copyAtScale1=" + (cr.bounds.size.magnitude / Mathf.Max(1e-6f, hs)).ToString("F3"));
                }
                sb.AppendLine();
            }
        }
        return sb.Length == 0 ? "no skinned or mismatched entries" : sb.ToString();
    }

    public static string SimulateHint() { Instance.ShowHint(); return Status(); }

    // Renderers in a viewport rect ("x0,y0,x1,y1", y from bottom) that still draw real (non white-model) materials.
    public static string ColorDump(string rect)
    {
        var i = Instance;
        if (i == null || !i.ready) return "playable not ready";
        var v = string.IsNullOrEmpty(rect) ? new[] { 0f, 0f, 1f, 1f } : rect.Split(',').Select(float.Parse).ToArray();
        var area = Rect.MinMaxRect(v[0], v[1], v[2], v[3]);
        var root = FindInLoadedScenes("PlacementController/ObjectsRoot");
        var sb = new System.Text.StringBuilder();
        foreach (var r in FindObjectsOfType<Renderer>())
        {
            if (r.gameObject.scene != i.gameObject.scene || !r.enabled || !r.gameObject.activeInHierarchy || r.gameObject.layer == DragLayer || r is ParticleSystemRenderer) continue;
            var vp = i.cam.WorldToViewportPoint(r.bounds.center);
            if (vp.z <= 0 || !area.Contains(vp)) continue;
            var white = r.sharedMaterials.Any(m => m != null && i.whiteMaterials.ContainsValue(m));
            ObjectPart owner = null;
            for (var t = r.transform; t != null && owner == null; t = t.parent) owner = t.GetComponent<ObjectPart>();
            var entry = owner == null ? null : i.entries.FirstOrDefault(e => e.members.Any(m => m.part == owner));
            var snap = i.collectSnapshot.TryGetValue(r, out var state) ? $"enabled={state.enabled} active={state.active}" : null;
            sb.AppendLine((white ? "WHITE " : "COLOR ") + Path(r.transform) + " vp=" + ((Vector2)vp).ToString("F2") + " size=" + r.bounds.size.magnitude.ToString("F2")
                          + " underRoot=" + (root != null && r.transform.IsChildOf(root))
                          + " owner=" + (owner == null ? "none" : owner.name + " dontAuto=" + owner.m_dontAutoAddToPanel + " entry=" + (entry == null ? "none" : entry.name + " placed=" + entry.placed))
                          + " atCollect=" + (snap ?? "missing")
                          + " mats=" + string.Join("|", r.sharedMaterials.Select(m => m == null ? "null" : m.name + "<" + m.shader.name + ">")));
        }
        return sb.Length == 0 ? "nothing in rect" : sb.ToString();
    }

    // Pick slot N and hold it just beside its target (no release) so the in-room drag size can be captured.
    public static string SimulateHold(int slot)
    {
        var i = Instance;
        var e = i.Visible().ElementAtOrDefault(slot);
        if (e == null) throw new InvalidOperationException("No panel item in slot " + slot + ".");
        Vector2 from = i.HolderScreen(e);
        Vector2 target = i.TargetScreen(e, from);
        Vector2 to = target + new Vector2(-Screen.height * 0.12f, Screen.height * 0.08f);
        if (!i.BeginDrag(from)) throw new InvalidOperationException("Pick failed at " + from);
        for (int s = 1; s <= 10; s++) i.Drag(Vector2.Lerp(from, to, s / 10f));
        i.dragging.holder.localScale = i.dragScaleGoal;
        i.SetPanelPose(i.dragging, i.dragWorld, i.dragRot, i.dragScaleGoal.x);
        float copyPx = e.fitSize * i.dragScaleGoal.x / i.WorldPerPixel(PanelDepth);
        float roomPx = e.lead.size / i.WorldPerPixel(i.TargetDepth(e));
        return "holding " + e.name + " copyPx=" + copyPx.ToString("F0") + " whiteModelPx=" + roomPx.ToString("F0");
    }

    public static string SimulateRelease()
    {
        var i = Instance;
        if (i.dragging == null) return "not dragging";
        i.EndDrag(new Vector2(-1000f, -1000f));
        return Status();
    }
    public static string SimulatePause() { Instance.TogglePause(); return Status(); }
    public static string SimulateScrollDown() { Instance.Scroll(1); return Status(); }
    public static string SimulateScrollUp() { Instance.Scroll(-1); return Status(); }

    public static string SimulateOrbit()
    {
        var i = Instance;
        i.yaw = 20f; i.pitch = 8f; i.zoom = 0.8f;
        i.ApplyOrbit();
        return "orbit yaw=20 pitch=8 zoom=0.8 cam=" + i.cam.transform.position.ToString("F2") + " | " + Status();
    }

    public static string SimulateOrbitReset()
    {
        var i = Instance;
        i.yaw = 0f; i.pitch = 0f; i.zoom = 1f;
        i.ApplyOrbit();
        return Status();
    }
}
