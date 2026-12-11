using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Reconstructed Map -> chapter card -> first level hand-off (MapView/LevelButton/TransitionWithChapter are stubs).
// Visual sources are the serialized sprites of Map.unity (ColoredMap "Villade base", CloudsUI "Map_clouds",
// LevelButtons/Level1_Room ToPlayBack/ToPlayUp/Hover) and TransitionChapterRoom.unity (TitleImage "Memory",
// background colour). Layout/timing follow the original capture.
public sealed class PinWorldMapFlow : MonoBehaviour
{
    private const string MapScene = "Assets/scenes/Map.unity";
    private const string ChapterScene = "Assets/scenes/TransitionChapterRoom.unity";
    private const string LevelName = "回忆";
    private const string ChapterSubtitle = "序章：此刻，长大后的弗希正在追溯她最珍贵的回忆。";
    private const string ChapterLabel = "(回忆)";

    private static PinWorldMapFlow instance;
    private static readonly Color Cream = new Color(251f / 255f, 235f / 255f, 193f / 255f);
    private static readonly Color Pink = new Color(0.914f, 0.765f, 0.722f);
    private static readonly Color CloudTint = new Color(1f, 1f, 1f);
    // Original framing: map image covers the screen with ~2% zoom; Level1 house area in screen fractions (y down).
    private static readonly Rect HouseRect = new Rect(0.40f, 0.17f, 0.23f, 0.40f);
    private static readonly Vector2 ButtonPos = new Vector2(0.49f, 0.255f);

    private Sprite mapSprite, cloudSprite, playBack, playUp, hoverGlow, title;
    private Sprite foxBack, foxUp, foxGlow, foxIcon;
    private static readonly Vector2 FoxButtonPos = new Vector2(0.40f, 0.73f);
    private bool foxSelected;
    private bool secondUnlocked;
    private Material mapMat;
    private Texture2D reveal;
    private Camera blankCam;

    private enum Stage { None, Map, Card }
    private Stage stage;
    private float mapAlpha, cardAlpha, cardBgAlpha, buttonT;
    private bool selected, busy, hoverButton;
    private float stageStart;

    // Called when the chest starts opening so the map is already loaded once the cream cover is up.
    public static void PreloadMap() { PinWorldEntryFlow.Preload(MapScene); }

    public static void Begin()
    {
        if (instance == null)
        {
            var go = new GameObject("PinWorld Map Flow (reconstructed)");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<PinWorldMapFlow>();
        }
        instance.StartCoroutine(instance.MapRoutine());
    }

    private static Sprite SpriteOf(GameObject[] roots, string path)
    {
        int slash = path.IndexOf('/');
        string rootName = slash < 0 ? path : path.Substring(0, slash);
        Transform t = null;
        foreach (var root in roots)
        {
            if (root.name != rootName) continue;
            t = slash < 0 ? root.transform : root.transform.Find(path.Substring(slash + 1));
            if (t != null) break;
        }
        var img = t != null ? t.GetComponent<UnityEngine.UI.Image>() : null;
        if (img == null || img.sprite == null) Debug.LogWarning("[PinWorld Map] Sprite not found: " + path);
        return img != null ? img.sprite : null;
    }

    // The serialized scene content only drives stubbed views; keep its assets, hide the rest behind our overlay.
    private void SilenceScene(Scene scene)
    {
        foreach (var root in scene.GetRootGameObjects()) root.SetActive(false);
        if (blankCam == null)
        {
            blankCam = new GameObject("PinWorld Overlay Camera").AddComponent<Camera>();
            DontDestroyOnLoad(blankCam.gameObject);
            blankCam.clearFlags = CameraClearFlags.SolidColor;
            blankCam.cullingMask = 0;
        }
        blankCam.backgroundColor = Cream;
        blankCam.gameObject.SetActive(true);
    }

    private IEnumerator MapRoutine()
    {
        busy = true;
        double started = Time.realtimeSinceStartupAsDouble;
        yield return PinWorldEntryFlow.LoadSingle(MapScene);
        PinWorldEntryFlow.LogElapsed("Map load wait", started);
        double initializeStarted = Time.realtimeSinceStartupAsDouble;
        var scene = SceneManager.GetSceneByPath(MapScene);
        var roots = scene.GetRootGameObjects();
        // Keep the original suffixes, rooted at their confirmed serialized parents (not LevelNamesCanvas).
        const string buttons = "MainCamera/CanvasRoot/CanvasUI3d_MapView/LevelButtons/";
        mapSprite = SpriteOf(roots, "MainCamera/CanvasRoot/Mask/ColoredMap");
        cloudSprite = SpriteOf(roots, "CloudsUI/CloudsParent/Clouds");
        playBack = SpriteOf(roots, buttons + "Level1_Room/Content/ToPlayBack");
        playUp = SpriteOf(roots, buttons + "Level1_Room/Content/ToPlayUp");
        hoverGlow = SpriteOf(roots, buttons + "Level1_Room/Content/Hover/Graphic");
        foxBack = SpriteOf(roots, buttons + "Level2_Foxy/Content/ToPlayBack");
        foxUp = SpriteOf(roots, buttons + "Level2_Foxy/Content/ToPlayUp");
        foxGlow = SpriteOf(roots, buttons + "Level2_Foxy/Content/Hover/Graphic");
        foxIcon = SpriteOf(roots, buttons + "Level2_Foxy/Content/Icon");
        PinWorldEntryFlow.LogElapsed("Map serialized sprite lookup", initializeStarted);
        secondUnlocked = PinWorldEntryFlow.IsSecondLevelUnlocked;
        foxSelected = false;
        SilenceScene(scene);
        reveal = Resources.Load<Texture2D>("PinWorldMapRevealLevel1");
        var shader = Shader.Find("PinWorld/MapView");
        if (shader != null && mapSprite != null)
        {
            mapMat = new Material(shader) { mainTexture = mapSprite.texture };
            mapMat.SetTexture("_RevealTex", reveal);
        }
        Debug.Log("[PinWorld Map] Ready: map=" + (mapSprite != null) + " clouds=" + (cloudSprite != null) + " reveal=" + (reveal != null) + " shader=" + (shader != null));
        PinWorldEntryFlow.LogElapsed("Map initialization", initializeStarted);
        stage = Stage.Map;
        stageStart = Time.unscaledTime;
        mapAlpha = 1f;
        selected = false;
        buttonT = 0f;
        // Draw the map once under the cover so texture upload / shader compile happen before the fade starts.
        yield return null;
        yield return null;
        PinWorldEntryFlow.LogElapsed("Map first rendered frames", started);
        yield return PinWorldFader.FadeOut(0.9f);
        busy = false;
        PinWorldEntryFlow.LogElapsed("Map visible/interactable", started);
    }

    private void Update()
    {
        if (stage == Stage.Map && selected) buttonT = Mathf.Min(1f, buttonT + PinWorldFader.Step(0.35f));
    }

    private Rect ToScreen(Rect r) { return new Rect(r.x * Screen.width, r.y * Screen.height, r.width * Screen.width, r.height * Screen.height); }

    private Rect ButtonRect(float scale)
    {
        float s = Screen.height * 0.075f * scale;
        return new Rect(ButtonPos.x * Screen.width - s * 0.5f, ButtonPos.y * Screen.height - s * 0.5f, s, s);
    }

    private void OnGUI()
    {
        if (stage == Stage.None) return;
        GUI.depth = -500;
        float W = Screen.width, H = Screen.height;
        var e = Event.current;
        if (stage == Stage.Map) DrawMap(W, H, e);
        else DrawCard(W, H);
    }

    private static void DrawSprite(Rect r, Sprite s, Material m = null)
    {
        if (s == null) return;
        var tr = s.textureRect;
        var tex = s.texture;
        var uv = new Rect(tr.x / tex.width, tr.y / tex.height, tr.width / tex.width, tr.height / tex.height);
        if (m != null && e_repaint) Graphics.DrawTexture(r, tex, uv, 0, 0, 0, 0, m);
        else GUI.DrawTextureWithTexCoords(r, tex, uv);
    }

    private static bool e_repaint { get { return Event.current.type == EventType.Repaint; } }

    private void DrawMap(float W, float H, Event e)
    {
        GUI.color = new Color(1f, 1f, 1f, mapAlpha);
        // Map image: cover the screen width with 2% zoom, centred (fitted to the original framing).
        float iw = W * 1.02f, ih = iw * 9f / 16f;
        if (ih < H * 1.02f) { ih = H * 1.02f; iw = ih * 16f / 9f; }
        var mapRect = new Rect((W - iw) * 0.5f, (H - ih) * 0.5f, iw, ih);
        if (mapSprite != null)
        {
            if (mapMat != null) DrawSprite(mapRect, mapSprite, mapMat);
            else DrawSprite(mapRect, mapSprite);
        }
        // Clouds frame (slow parallax drift like MapParallax).
        if (cloudSprite != null)
        {
            float t = Time.unscaledTime - stageStart;
            var drift = new Vector2(Mathf.Sin(t * 0.15f) * W * 0.004f, Mathf.Sin(t * 0.11f) * H * 0.004f);
            GUI.color = new Color(CloudTint.r, CloudTint.g, CloudTint.b, mapAlpha);
            DrawSprite(new Rect(-W * 0.17f + drift.x, -H * 0.2f + drift.y, W * 1.34f, H * 1.4f), cloudSprite);
        }

        var house = ToScreen(HouseRect);
        bool overHouse = !busy && house.Contains(e.mousePosition);
        if (!selected && overHouse && hoverGlow != null)
        {
            GUI.color = new Color(1f, 1f, 1f, 0.55f * mapAlpha);
            float g = H * 0.09f;
            DrawSprite(new Rect(ButtonPos.x * W - g * 0.5f, ButtonPos.y * H - g * 0.5f, g, g), hoverGlow);
        }
        if (selected)
        {
            float pop = buttonT < 0.7f ? Mathf.Lerp(0f, 1.15f, buttonT / 0.7f) : Mathf.Lerp(1.15f, 1f, (buttonT - 0.7f) / 0.3f);
            var br = ButtonRect(pop);
            hoverButton = !busy && ButtonRect(1f).Contains(e.mousePosition);
            if (hoverGlow != null)
            {
                GUI.color = new Color(1f, 1f, 1f, 0.8f * mapAlpha);
                var gr = new Rect(br.center.x - br.width * 0.75f, br.center.y - br.height * 0.75f, br.width * 1.5f, br.height * 1.5f);
                DrawSprite(gr, hoverGlow);
            }
            GUI.color = new Color(1f, 1f, 1f, mapAlpha);
            DrawSprite(br, hoverButton && playUp != null ? playUp : playBack);
            var label = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(H * 0.026f) };
            label.normal.textColor = new Color(1f, 1f, 1f, buttonT * mapAlpha);
            var shadow = new GUIStyle(label);
            shadow.normal.textColor = new Color(0.35f, 0.25f, 0.2f, 0.45f * buttonT * mapAlpha);
            var lr = new Rect(ButtonPos.x * W - W * 0.1f, ButtonPos.y * H - H * 0.095f, W * 0.2f, H * 0.05f);
            GUI.Label(new Rect(lr.x + 1, lr.y + 2, lr.width, lr.height), LevelName, shadow);
            GUI.Label(lr, LevelName, label);
        }
        if (secondUnlocked)
        {
            float pulse = 1f + 0.05f * Mathf.Sin((Time.unscaledTime - stageStart) * 3f);
            float size = H * 0.062f * pulse;
            var fr = new Rect(FoxButtonPos.x * W - size * 0.5f, FoxButtonPos.y * H - size * 0.5f, size, size);
            bool overFox = !busy && fr.Contains(e.mousePosition);
            if (foxGlow != null)
            {
                GUI.color = new Color(1f, 0.92f, 0.52f, mapAlpha * (overFox || foxSelected ? 1f : 0.7f));
                DrawSprite(new Rect(fr.x - size * 0.4f, fr.y - size * 0.4f, size * 1.8f, size * 1.8f), foxGlow);
            }
            GUI.color = new Color(1f, 1f, 1f, mapAlpha);
            DrawSprite(fr, overFox && foxUp != null ? foxUp : foxBack);
            DrawSprite(new Rect(fr.x + size * 0.12f, fr.y + size * 0.12f, size * 0.76f, size * 0.76f), foxIcon);
            if (foxSelected)
            {
                var label = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(H * 0.026f) };
                label.normal.textColor = Cream;
                GUI.Label(new Rect(fr.center.x - W * 0.1f, fr.y - H * 0.055f, W * 0.2f, H * 0.05f), "弗希", label);
            }
            if (overFox && e.type == EventType.MouseUp && e.button == 0)
            {
                e.Use();
                if (foxSelected) { busy = true; StartCoroutine(PlayFoxRoutine()); }
                else { foxSelected = true; selected = false; }
            }
        }
        GUI.color = Color.white;

        if (busy || e.type != EventType.MouseUp || e.button != 0) return;
        if (selected && hoverButton) { e.Use(); Play(); }
        else if (overHouse) { e.Use(); Select(); }
        else if (selected) { selected = false; buttonT = 0f; }
    }

    private IEnumerator PlayFoxRoutine()
    {
        PinWorldEntryFlow.Preload(PinWorldEntryFlow.SecondLevelPath);
        yield return PinWorldFader.To(Cream, 1f, 0.6f);
        stage = Stage.None;
        if (blankCam != null) blankCam.gameObject.SetActive(false);
        PinWorldEntryFlow.EnterSecondLevel();
        busy = false;
    }

    private void Select()
    {
        foxSelected = false;
        if (selected) return;
        selected = true;
        buttonT = 0f;
        Debug.Log("[PinWorld Map] Level1_Room selected.");
    }

    private void Play()
    {
        if (busy) return;
        busy = true;
        StartCoroutine(PlayRoutine());
    }

    // Map -> pink chapter card ("a MEMORY") -> first level.
    private IEnumerator PlayRoutine()
    {
        Debug.Log("[PinWorld Map] Play Level1_Room.");
        PinWorldEntryFlow.Preload(ChapterScene);
        yield return PinWorldFader.To(Pink, 1f, 0.7f);
        stage = Stage.None;
        yield return PinWorldEntryFlow.LoadSingle(ChapterScene);
        var scene = SceneManager.GetSceneByPath(ChapterScene);
        title = SpriteOf(scene.GetRootGameObjects(), "TransitionWithChapter/TitleContainer/TitleImage");
        SilenceScene(scene);
        blankCam.backgroundColor = Pink;
        // Hand the pink cover from the fader to the card in the same frame; both are IMGUI quads of the same
        // colour, so there is no visible step (the camera clear colour goes through a different colour path).
        stage = Stage.Card;
        cardBgAlpha = 1f;
        cardAlpha = 0f;
        PinWorldFader.Set(Pink, 0f);
        PinWorldEntryFlow.Preload(PinWorldEntryFlow.FirstLevelPath());
        for (float t = 0; t < 1f; t += PinWorldFader.Step(0.9f)) { cardAlpha = Mathf.SmoothStep(0f, 1f, t); yield return null; }
        cardAlpha = 1f;
        yield return new WaitForSecondsRealtime(1.6f);
        // Level was loading behind the card; activate it, then the card dissolves while the room camera flies in.
        PinWorldEntryFlow.EnterFirstLevel(this);
    }

    // Called by the entry flow once Level1 + HUD are loaded and the playable is attached.
    public IEnumerator DissolveCard(float seconds)
    {
        if (blankCam != null) blankCam.gameObject.SetActive(false);
        for (float t = 0; t < 1f; t += PinWorldFader.Step(seconds)) { cardAlpha = cardBgAlpha = 1f - Mathf.SmoothStep(0f, 1f, t); yield return null; }
        cardAlpha = cardBgAlpha = 0f;
        stage = Stage.None;
        busy = false;
    }

    private void DrawCard(float W, float H)
    {
        GUI.color = new Color(Pink.r, Pink.g, Pink.b, cardBgAlpha);
        GUI.DrawTexture(new Rect(0, 0, W, H), Texture2D.whiteTexture);
        GUI.color = new Color(1f, 1f, 1f, cardAlpha);
        if (title != null)
        {
            float tw = W * 0.53f, th = tw * title.rect.height / title.rect.width;
            DrawSprite(new Rect((W - tw) * 0.5f, H * 0.41f - th * 0.5f, tw, th), title);
        }
        var sub = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(H * 0.024f) };
        sub.normal.textColor = new Color(1f, 0.94f, 0.80f, cardAlpha);
        GUI.Label(new Rect(0, H * 0.62f, W, H * 0.05f), ChapterSubtitle, sub);
        var lab = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(H * 0.03f) };
        lab.normal.textColor = new Color(0.70f, 0.58f, 0.56f, cardAlpha);
        GUI.Label(new Rect(0, H * 0.94f, W, H * 0.05f), ChapterLabel, lab);
        GUI.color = Color.white;
    }

    public static string SimulatePlaySecond()
    {
        if (instance == null || instance.stage != Stage.Map) return "no map";
        if (!instance.secondUnlocked) return "locked";
        if (instance.busy) return "busy";
        instance.busy = true;
        instance.StartCoroutine(instance.PlayFoxRoutine());
        return "play Level2_Foxy";
    }
    public static string SimulateSelect() { if (instance == null || instance.stage != Stage.Map) return "no map"; instance.Select(); return "selected"; }
    public static string SimulatePlay() { if (instance == null || instance.stage != Stage.Map) return "no map"; instance.selected = true; instance.Play(); return "play"; }
    public static string State() { return instance == null ? "none" : instance.stage + " selected=" + instance.selected + " busy=" + instance.busy + " card=" + instance.cardAlpha.ToString("F2"); }
}
