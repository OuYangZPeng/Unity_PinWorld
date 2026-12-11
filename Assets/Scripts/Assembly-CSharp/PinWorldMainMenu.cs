using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

// Reconstructed Chest main menu (MainMenuView/ChestSceneController/Cinemachine are stubs or missing scripts here).
// Driven by serialized scene data: "CM Main Menu (first)" vcam pose + LookAt target + lens FOV 20,
// PlacementController/Objects/Chest/Up_anim_x350 (lid hinge), BackForLogo plaque, PinWorld logo letters.
public sealed class PinWorldMainMenu : MonoBehaviour
{
    public static PinWorldMainMenu Instance { get; private set; }

    private static readonly string[] Items = { "继续", "设置", "制作名单", "附加内容", "退出" };
    private const string Copyright = "2026 © Daedalic Entertainment GmbH. The Daedalic logo is a trademark of Daedalic Entertainment GmbH, Germany. All rights reserved.";

    private Camera cam;
    private Transform vcam, lookAt, lid;
    private Texture heart;
    private float menuAlpha = 1f;
    private float fade;               // full-screen cream overlay 0..1
    private Color fadeColor = new Color(1f, 0.96f, 0.80f);
    private bool busy;
    private int hover = -1;
    private string toast;
    private float toastUntil;

    public static void Attach(Scene scene)
    {
        if (Instance != null) Destroy(Instance.gameObject);
        var go = new GameObject("PinWorld Main Menu (reconstructed)");
        SceneManager.MoveGameObjectToScene(go, scene);
        Instance = go.AddComponent<PinWorldMainMenu>();
    }

    private static Transform Find(string path)
    {
        var parts = path.Split('/');
        foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
            if (root.name == parts[0])
            {
                var t = parts.Length == 1 ? root.transform : root.transform.Find(string.Join("/", parts.Skip(1).ToArray()));
                if (t != null) return t;
            }
        return null;
    }

    private void Start()
    {
        double started = Time.realtimeSinceStartupAsDouble;
        cam = Camera.main;
        vcam = Find("CM Main Menu (first)");
        lookAt = Find("Camera Point/Look At Camera Point_anim");
        lid = Find("PlacementController/Objects/Chest/Up_anim_x350");
        var heartImage = Find("MainMenuCanvas/CanvasGroup/Buttons/BonusButton/BonusButton/TextSizerForIcon/Image");
        var image = heartImage != null ? heartImage.GetComponent<UnityEngine.UI.Image>() : null;
        heart = image != null && image.sprite != null ? image.sprite.texture : null;

        // The serialized uGUI menu uses TextMeshPro + missing selection scripts; IMGUI replaces it.
        var canvas = Find("MainMenuCanvas");
        if (canvas != null) foreach (var c in canvas.GetComponentsInChildren<Canvas>(true)) c.enabled = false;

        if (cam != null)
        {
            cam.fieldOfView = 20f;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 200f;
            PlaceCamera(0f);
        }
        // ChestBack (sky dome) leaves holes where the camera looks past its panels; the original clears to a
        // matching night gradient, so put a screen-fixed gradient backdrop (sampled from the reference) behind it.
        if (cam != null) CreateBackdrop();
        SetSpot(1f);
        Debug.Log("[PinWorld Menu] Ready: vcam=" + (vcam != null) + " lookAt=" + (lookAt != null) + " lid=" + (lid != null) + " heart=" + (heart != null));
        PinWorldEntryFlow.LogElapsed("Chest Start initialization", started);
    }

    // Top -> bottom night sky, sampled from the original main menu (screen-space column left of the menu).
    private static readonly Color32[] SkyGradient =
    {
        new Color32(0, 1, 8, 255), new Color32(0, 2, 11, 255), new Color32(0, 2, 13, 255), new Color32(0, 4, 14, 255),
        new Color32(0, 5, 17, 255), new Color32(1, 8, 20, 255), new Color32(1, 10, 23, 255), new Color32(0, 14, 26, 255),
        new Color32(0, 16, 27, 255), new Color32(0, 16, 27, 255), new Color32(0, 14, 26, 255), new Color32(1, 6, 18, 255),
        new Color32(0, 2, 11, 255), new Color32(0, 1, 6, 255), new Color32(0, 0, 3, 255), new Color32(0, 0, 3, 255),
    };

    private void CreateBackdrop()
    {
        var tex = new Texture2D(1, SkyGradient.Length, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        var px = new Color32[SkyGradient.Length];
        for (int i = 0; i < px.Length; i++) px[i] = SkyGradient[px.Length - 1 - i]; // texture rows go bottom -> top
        tex.SetPixels32(px);
        tex.Apply();
        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = "PinWorld Menu Sky Backdrop";
        Destroy(quad.GetComponent<Collider>());
        var mat = new Material(Shader.Find("Unlit/Texture")) { mainTexture = tex, renderQueue = 1000 };
        quad.GetComponent<MeshRenderer>().sharedMaterial = mat;
        quad.layer = cam.gameObject.layer;
        quad.transform.SetParent(cam.transform, false);
        float dist = cam.farClipPlane * 0.95f;
        float h = 2f * dist * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * 1.1f;
        quad.transform.localPosition = new Vector3(0f, 0f, dist);
        quad.transform.localRotation = Quaternion.identity;
        quad.transform.localScale = new Vector3(h * cam.aspect * 1.1f, h, 1f);
    }

    // Approximates Spot Light_Chest (top, cool white, ~46°) which the substitute CustomLit shader cannot evaluate.
    private static void SetSpot(float strength)
    {
        Shader.SetGlobalVector("_PinWorldSpot", new Vector4(0f, 0f, 1.5f, 7.5f));
        Shader.SetGlobalVector("_PinWorldSpotParams", new Vector4(strength, 10f, 0.16f, 1.12f));
        Shader.SetGlobalVector("_PinWorldSpotTint", new Vector4(0.93f, 0.97f, 1.08f, 1f));
    }

    private void OnDestroy()
    {
        Shader.SetGlobalVector("_PinWorldSpotParams", Vector4.zero);
        if (Instance == this) Instance = null;
    }

    private Vector3 MenuPos { get { return vcam != null ? vcam.position : new Vector3(-30.4f, 7.68f, 43.93f); } }
    private Vector3 MenuLook { get { return lookAt != null ? lookAt.position : new Vector3(0f, 4f, 0f); } }

    private void PlaceCamera(float idle)
    {
        var pos = MenuPos + new Vector3(Mathf.Sin(idle * 0.25f) * 0.25f, Mathf.Sin(idle * 0.31f) * 0.12f, 0f);
        cam.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(MenuLook - pos));
    }

    private void LateUpdate()
    {
        if (!busy && cam != null) PlaceCamera(Time.unscaledTime);
    }

    private void OnGUI()
    {
        float W = Screen.width, H = Screen.height;
        GUI.depth = -100;
        if (menuAlpha > 0.001f)
        {
            var old = GUI.color;
            float size = H * 0.021f, step = H * 0.058f;
            float cx = W * 0.225f, y0 = H * 0.36f;
            var e = Event.current;
            hover = -1;
            for (int i = 0; i < Items.Length; i++)
            {
                var r = new Rect(cx - W * 0.08f, y0 + i * step - step * 0.4f, W * 0.16f, step * 0.8f);
                bool over = !busy && r.Contains(e.mousePosition);
                if (over) hover = i;
                var style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(size), fontStyle = FontStyle.Bold };
                var baseCol = i == 3 ? new Color(0.93f, 0.80f, 1f) : new Color(0.82f, 0.84f, 0.92f);
                style.normal.textColor = over ? Color.white : baseCol;
                GUI.color = new Color(1f, 1f, 1f, menuAlpha * (over ? 1f : 0.85f));
                GUI.Label(r, Items[i], style);
                if (i == 3 && heart != null)
                {
                    var tw = style.CalcSize(new GUIContent(Items[i])).x;
                    float hs = size * 1.15f;
                    GUI.color = new Color(1f, 0.93f, 0.30f, menuAlpha);
                    GUI.DrawTexture(new Rect(cx + tw * 0.5f + size * 0.45f, r.center.y - hs * 0.5f, hs, hs), heart, ScaleMode.ScaleToFit);
                }
                if (over && e.type == EventType.MouseUp && e.button == 0) { Click(i); e.Use(); }
            }
            var small = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(H * 0.0125f) };
            small.normal.textColor = new Color(0.55f, 0.52f, 0.50f);
            GUI.color = new Color(1f, 1f, 1f, menuAlpha);
            GUI.Label(new Rect(0, H * 0.965f, W, H * 0.03f), Copyright, small);
            GUI.color = old;
        }
        if (!string.IsNullOrEmpty(toast) && Time.unscaledTime < toastUntil)
        {
            var ts = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(H * 0.022f) };
            ts.normal.textColor = Color.white;
            GUI.Label(new Rect(0, H * 0.82f, W, H * 0.05f), toast, ts);
        }
        if (fade > 0.001f)
        {
            GUI.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, fade);
            GUI.DrawTexture(new Rect(0, 0, W, H), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
    }

    private void Click(int i)
    {
        switch (i)
        {
            case 0: Continue(); break;
            case 4:
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
                break;
            default: toast = Items[i] + "：暂未还原"; toastUntil = Time.unscaledTime + 2f; break;
        }
    }

    public void Continue()
    {
        if (busy) return;
        busy = true;
        menuAlpha = 0.65f;
        StartCoroutine(OpenChestRoutine());
    }

    // Step 2 (timings from the original capture): menu fades while the camera swings to the front (~1.3s), the lid
    // lifts with golden light (~1.3s), the camera dives over the front edge into the glow, bright yellow -> cream.
    private IEnumerator OpenChestRoutine()
    {
        double started = Time.realtimeSinceStartupAsDouble;
        Debug.Log("[PinWorld Menu] Continue: opening chest.");
        yield return null;
        var p0 = cam.transform.position;
        var look0 = MenuLook;
        var p1 = new Vector3(0f, 8.2f, 33f);   var look1 = new Vector3(0f, 4.6f, 0f);
        var p2 = new Vector3(0f, 9.6f, 15.5f); var look2 = new Vector3(0f, 5.6f, -1f);
        var p3 = new Vector3(0f, 7.4f, 4.2f);  var look3 = new Vector3(0f, 2.5f, -3.5f);
        var lidRest = lid != null ? lid.localRotation : Quaternion.identity;
        // The heart lock is placed as its own ObjectPart; the lid keeps an empty "Hart_DONT_DELETE" anchor for it.
        var hart = Find("PlacementController/Objects/Hart");
        if (hart != null && lid != null) hart.SetParent(lid, true);
        var particles = new[] { "Particle System_From Chest", "Particle System_Inner Chest" }.Select(Find).Where(t => t != null).ToArray();
        var cream = new Color(251f / 255f, 235f / 255f, 193f / 255f);
        var yellow = new Color(253f / 255f, 252f / 255f, 157f / 255f);
        var gold = new Color(1f, 0.82f, 0.32f);
        TextMesh plaque = null;

        const float total = 3.6f;
        bool lidStarted = false;
        double animationStarted = Time.realtimeSinceStartupAsDouble;
        while (Time.realtimeSinceStartupAsDouble - animationStarted < total)
        {
            float t = (float)(Time.realtimeSinceStartupAsDouble - animationStarted);
            menuAlpha = 0.65f * (1f - Mathf.Clamp01(t / 0.6f));
            Vector3 pos, look;
            if (t < 1.3f)
            {
                float s = Smooth(t / 1.3f);
                pos = Vector3.Lerp(p0, p1, s); look = Vector3.Lerp(look0, look1, s);
            }
            else if (t < 2.6f)
            {
                float s = Smooth((t - 1.3f) / 1.3f);
                pos = Vector3.Lerp(p1, p2, s); look = Vector3.Lerp(look1, look2, s);
            }
            else
            {
                float s = Mathf.Pow(Mathf.Clamp01((t - 2.6f) / 1.0f), 1.6f);
                pos = Vector3.Lerp(p2, p3, s); look = Vector3.Lerp(look2, look3, s);
                cam.fieldOfView = Mathf.Lerp(20f, 34f, s);
            }
            cam.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(look - pos));

            float open = Smooth(Mathf.Clamp01((t - 1.0f) / 1.5f));
            if (lid != null) lid.localRotation = lidRest * Quaternion.Euler(-100f * open, 0f, 0f);
            if (!lidStarted && t > 1.0f)
            {
                lidStarted = true;
                foreach (var p in particles) p.gameObject.SetActive(true);
                plaque = CreatePlaque();
            }
            if (plaque != null) plaque.color = new Color(1f, 0.95f, 0.45f, Mathf.Clamp01((t - 1.4f) / 0.6f));

            // Light pouring out of the opening: viewport position of the chest mouth.
            var mouth = cam.WorldToViewportPoint(new Vector3(0f, 5.4f, 0f));
            float glowA = Mathf.Clamp01((t - 1.1f) / 1.4f) * 0.75f;
            float glowS = Mathf.Lerp(0.55f, 2.6f, Mathf.Clamp01((t - 1.6f) / 2.0f));
            PinWorldFader.Glow(new Vector2(mouth.x, mouth.y), glowS, glowA, gold);
            PinWorldFader.Set(yellow, Mathf.Clamp01((t - 2.9f) / 0.7f));
            yield return null;
        }
        menuAlpha = 0f;
        if (lid != null) lid.localRotation = lidRest * Quaternion.Euler(-100f, 0f, 0f);
        cam.transform.SetPositionAndRotation(p3, Quaternion.LookRotation(look3 - p3));
        cam.fieldOfView = 34f;
        PinWorldEntryFlow.LogElapsed("Chest animation complete", animationStarted);
        PinWorldFader.Glow(Vector2.zero, 0f, 0f, gold);
        PinWorldFader.Set(yellow, 1f);
        yield return null;
        PinWorldMapFlow.PreloadMap();
        PinWorldEntryFlow.LogElapsed("Chest animation cover -> Map preload", started);
        yield return PinWorldFader.To(cream, 1f, 1.0f);
        PinWorldEntryFlow.LogElapsed("Chest Continue -> Map cover complete", started);
        PinWorldEntryFlow.ContinueFromMenu();
    }

    private static float Smooth(float x) { x = Mathf.Clamp01(x); return x * x * (3f - 2f * x); }

    // The serialized "PinWorldTextGlow" uses TextMeshPro (not reconstructed); show the same glowing word on the heart plaque.
    private TextMesh CreatePlaque()
    {
        var go = new GameObject("PinWorld Plaque Text (reconstructed)");
        SceneManager.MoveGameObjectToScene(go, gameObject.scene);
        go.transform.position = new Vector3(0f, 4.5f, 4.66f);
        go.transform.rotation = Quaternion.Euler(0f, 180f, 0f); // TextMesh reads toward -Z; the chest front faces +Z
        var tm = go.AddComponent<TextMesh>();
        tm.font = PinWorldEntryLabels.BuiltinFont();
        if (tm.font != null) go.GetComponent<MeshRenderer>().sharedMaterial = tm.font.material;
        tm.text = "PinWorld";
        tm.fontSize = 96;
        tm.characterSize = 0.0105f;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.fontStyle = FontStyle.Bold;
        tm.color = new Color(1f, 0.95f, 0.45f, 0f);
        return tm;
    }

    public static string SimulateContinue()
    {
        if (Instance == null) return "no menu";
        Instance.Continue();
        return "continue started";
    }
}
