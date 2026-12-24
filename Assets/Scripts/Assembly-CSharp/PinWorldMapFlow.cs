using System.Collections;
using System.Collections.Generic;
using Gameplay.Scenes;
using UI.Map;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Reuses the Map scene's sprites, anchors and GameLevelInfo bindings. The original MapView is stubbed.
public sealed class PinWorldMapFlow : MonoBehaviour
{
    private const string ChapterSubtitle = "序章：此刻，长大后的弗希正在追溯她最珍贵的回忆。";
    private static readonly Color Cream = new Color32(251, 235, 193, 255);
    private static readonly Rect HouseRect = new Rect(0.40f, 0.17f, 0.23f, 0.40f);
    private static readonly Vector2 HousePin = new Vector2(0.49f, 0.255f);

    private sealed class Pin
    {
        public GameLevelInfo level;
        public Vector2 position;
        public string label;
        public Sprite back, hover, glow, icon;
        public bool room, unlocked;
    }

    private static PinWorldMapFlow instance;
    private readonly List<Pin> pins = new List<Pin>();
    private Pin selected;
    private GameLevelInfo lakeNight;
    private bool starsUnlocked;
    private Sprite mapSprite, cloudSprite, title;
    private Material mapMat;
    private Camera blankCam;

    private enum Stage { None, Map, Card }
    private Stage stage;
    private Color cardColor;
    private string cardLabel, cardSubtitle;
    private float cardAlpha, cardBgAlpha, stageStart, selectedAt;

    public static void PreloadMap() { PinWorldEntryFlow.Preload(PinWorldEntryFlow.MapPath()); }
    public static void Begin() { PinWorldEntryFlow.ReturnToMap(); }

    internal static void Show(Scene scene)
    {
        if (instance == null)
        {
            var go = new GameObject("PinWorld Map Flow (reconstructed)");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<PinWorldMapFlow>();
        }
        instance.SetupMap(scene);
    }

    internal static void Hide()
    {
        if (instance == null) return;
        instance.stage = Stage.None;
        instance.selected = null;
        instance.pins.Clear();
        instance.mapSprite = instance.cloudSprite = instance.title = null;
        if (instance.mapMat != null) Destroy(instance.mapMat);
        instance.mapMat = null;
        if (instance.blankCam != null) instance.blankCam.gameObject.SetActive(false);
    }

    private static Transform Find(GameObject[] roots, string path)
    {
        int slash = path.IndexOf('/');
        string rootName = slash < 0 ? path : path.Substring(0, slash);
        foreach (var root in roots)
            if (root.name == rootName)
            {
                var result = slash < 0 ? root.transform : root.transform.Find(path.Substring(slash + 1));
                if (result != null) return result;
            }
        return null;
    }

    private static Sprite SpriteOf(Transform parent, string path)
    {
        var node = parent != null ? parent.Find(path) : null;
        var image = node != null ? node.GetComponent<Image>() : null;
        return image != null ? image.sprite : null;
    }

    private static Sprite SceneSprite(GameObject[] roots, string path)
    {
        var node = Find(roots, path);
        var image = node != null ? node.GetComponent<Image>() : null;
        return image != null ? image.sprite : null;
    }

    private void SilenceScene(Scene scene, Color background)
    {
        foreach (var root in scene.GetRootGameObjects()) root.SetActive(false);
        if (blankCam == null)
        {
            blankCam = new GameObject("PinWorld Overlay Camera").AddComponent<Camera>();
            DontDestroyOnLoad(blankCam.gameObject);
            blankCam.clearFlags = CameraClearFlags.SolidColor;
            blankCam.cullingMask = 0;
        }
        blankCam.backgroundColor = background;
        blankCam.gameObject.SetActive(true);
    }

    private void SetupMap(Scene scene)
    {
        Hide();
        var roots = scene.GetRootGameObjects();
        var buttons = Find(roots, "MainCamera/CanvasRoot/CanvasUI3d_MapView/LevelButtons");
        var views = new Dictionary<GameLevelInfo, MapButtonView>();
        if (buttons != null)
            foreach (var view in buttons.GetComponentsInChildren<MapButtonView>(true))
                if (view.m_gameLevelInfo != null && !views.ContainsKey(view.m_gameLevelInfo)) views.Add(view.m_gameLevelInfo, view);

        mapSprite = SceneSprite(roots, "MainCamera/CanvasRoot/Mask/ColoredMap");
        cloudSprite = SceneSprite(roots, "CloudsUI/CloudsParent/Clouds");
        lakeNight = null;
        var lakeDay = PinWorldEntryFlow.LakeDay;
        int index = 0;
        foreach (var level in PinWorldEntryFlow.CampaignLevels())
        {
            if (PinWorldEntryFlow.IsLakeNight(level) && lakeDay != null && pins.Exists(pin => pin.level == lakeDay))
            {
                lakeNight = level;
                continue;
            }
            views.TryGetValue(level, out var view);
            var rect = view != null ? view.transform as RectTransform : null;
            var anchor = rect != null ? (rect.anchorMin + rect.anchorMax) * 0.5f : new Vector2(0.14f + 0.18f * (index % 5), 0.24f - 0.075f * (index / 5));
            bool room = PinWorldEntryFlow.IsRoom(level);
            pins.Add(new Pin
            {
                level = level,
                room = room,
                unlocked = PinWorldEntryFlow.IsLevelUnlocked(level),
                position = room ? HousePin : new Vector2(anchor.x, 1f - anchor.y),
                label = LevelLabel(level),
                back = SpriteOf(rect, "Content/ToPlayBack"),
                hover = SpriteOf(rect, "Content/ToPlayUp"),
                glow = SpriteOf(rect, "Content/Hover/Graphic"),
                icon = SpriteOf(rect, "Content/Icon"),
            });
            index++;
        }
        starsUnlocked = PinWorldEntryFlow.EndingStarsUnlocked;
        SilenceScene(scene, Cream);
        var reveal = Resources.Load<Texture2D>("PinWorldMapRevealLevel1");
        var shader = Shader.Find("PinWorld/MapView");
        if (shader != null && mapSprite != null && reveal != null && !PinWorldEntryFlow.IsLevelCompleted("Level1_Room"))
        {
            mapMat = new Material(shader) { mainTexture = mapSprite.texture };
            mapMat.SetTexture("_RevealTex", reveal);
        }
        stage = Stage.Map;
        stageStart = Time.unscaledTime;
    }

    private static string LevelLabel(GameLevelInfo level)
    {
        if (PinWorldEntryFlow.IsRoom(level)) return "回忆";
        var label = level.name;
        int separator = label.IndexOf('_');
        return separator >= 0 ? label.Substring(separator + 1).Replace('_', ' ') : label;
    }

    private void OnGUI()
    {
        if (stage == Stage.None) return;
        GUI.depth = -500;
        if (stage == Stage.Map) DrawMap(Screen.width, Screen.height, Event.current);
        else DrawCard(Screen.width, Screen.height);
    }

    private static void DrawSprite(Rect rect, Sprite sprite, Material material = null)
    {
        if (sprite == null || Event.current.type != EventType.Repaint) return;
        // Sprite.rect also works for tightly packed sprites, whose textureRect getter throws.
        var source = sprite.packed && sprite.packingMode == SpritePackingMode.Tight ? sprite.rect : sprite.textureRect;
        var texture = sprite.texture;
        var uv = new Rect(source.x / texture.width, source.y / texture.height, source.width / texture.width, source.height / texture.height);
        if (material != null) Graphics.DrawTexture(rect, texture, uv, 0, 0, 0, 0, material);
        else GUI.DrawTextureWithTexCoords(rect, texture, uv);
    }

    private void DrawMap(float width, float height, Event e)
    {
        float imageWidth = Mathf.Max(width, height * 16f / 9f) * 1.02f;
        float imageHeight = imageWidth * 9f / 16f;
        var imageRect = new Rect((width - imageWidth) * 0.5f, (height - imageHeight) * 0.5f, imageWidth, imageHeight);
        DrawSprite(imageRect, mapSprite, mapMat);
        float t = Time.unscaledTime - stageStart;
        var drift = new Vector2(Mathf.Sin(t * 0.15f) * width * 0.004f, Mathf.Sin(t * 0.11f) * height * 0.004f);
        DrawSprite(new Rect(-width * 0.17f + drift.x, -height * 0.2f + drift.y, width * 1.34f, height * 1.4f), cloudSprite);

        float size = Mathf.Min(height * 0.067f, width * 0.065f);
        bool canClick = !PinWorldEntryFlow.IsLoading;
        var label = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.Max(10, Mathf.RoundToInt(size * 0.38f)) };
        label.normal.textColor = Cream;
        Pin hovered = null;
        Pin room = null;
        float nearest = float.PositiveInfinity;
        foreach (var pin in pins)
        {
            if (pin.room) room = pin;
            var center = new Vector2(
                Mathf.Clamp(imageRect.x + imageWidth * pin.position.x, size, width - size),
                Mathf.Clamp(imageRect.y + imageHeight * pin.position.y, size, height - size));
            bool isSelected = selected == pin;
            var rect = Centered(center, size);
            bool over = canClick && rect.Contains(e.mousePosition);
            float distance = (center - e.mousePosition).sqrMagnitude;
            if (over && pin.unlocked && distance < nearest) { hovered = pin; nearest = distance; }
            if (!pin.unlocked)
            {
                GUI.color = new Color(0.32f, 0.23f, 0.16f, 0.75f);
                GUI.Label(rect, "•", label);
                continue;
            }
            GUI.color = Color.white;
            if (!pin.room || isSelected || over)
            {
                if (over || isSelected) DrawSprite(Centered(center, size * 1.5f), pin.glow);
                float pop = isSelected ? Mathf.SmoothStep(0.8f, 1f, (Time.unscaledTime - selectedAt) / 0.25f) : 1f;
                var face = over && pin.hover != null ? pin.hover : pin.back;
                if (face != null) DrawSprite(Centered(center, size * pop), face);
                if (pin.icon != null) DrawSprite(Centered(center, size * 0.76f * pop), pin.icon);
                else if (face == null) GUI.Box(rect, "▶");
            }
            if (isSelected)
            {
                var textRect = new Rect(center.x - size * 1.9f, center.y - size, size * 3.8f, size * 0.46f);
                GUI.Box(textRect, GUIContent.none);
                GUI.Label(textRect, pin.label, label);
            }
        }
        GUI.color = Color.white;

        bool wasEnabled = GUI.enabled;
        GUI.enabled = wasEnabled && canClick;
        float buttonHeight = Mathf.Max(25, height * 0.045f);
        float buttonWidth = Mathf.Clamp(width * 0.14f, 82f, 180f);
        if (GUI.Button(new Rect(12f, height - buttonHeight - 12f, buttonWidth, buttonHeight), "返回大厅")) PinWorldEntryFlow.OpenMenu();
        if (selected != null && selected.level == PinWorldEntryFlow.LakeDay && lakeNight != null)
        {
            GUI.enabled = wasEnabled && canClick && PinWorldEntryFlow.IsLevelUnlocked(lakeNight);
            if (GUI.Button(new Rect(width - buttonWidth - 12f, height - buttonHeight - 12f, buttonWidth, buttonHeight), "湖畔 · 夜"))
                PinWorldEntryFlow.EnterLevel(lakeNight, this);
        }
        if (selected != null && selected.level == PinWorldEntryFlow.Ending && starsUnlocked)
        {
            GUI.enabled = wasEnabled && canClick;
            if (GUI.Button(new Rect(width - buttonWidth - 12f, height - buttonHeight - 12f, buttonWidth, buttonHeight), "星空"))
                PinWorldEntryFlow.EnterEndingStars();
        }
        GUI.enabled = wasEnabled;

        if (!canClick) return;
        if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape) { e.Use(); PinWorldEntryFlow.OpenMenu(); return; }
        if (e.type != EventType.MouseUp || e.button != 0) return;
        if (hovered != null)
        {
            e.Use();
            if (selected == hovered) PinWorldEntryFlow.EnterLevel(hovered.level, this);
            else Select(hovered);
        }
        else if (room != null && room.unlocked && new Rect(HouseRect.x * width, HouseRect.y * height, HouseRect.width * width, HouseRect.height * height).Contains(e.mousePosition))
        {
            e.Use();
            Select(room);
        }
        else selected = null;
    }

    private static Rect Centered(Vector2 center, float size) { return new Rect(center.x - size * 0.5f, center.y - size * 0.5f, size, size); }

    private void Select(Pin pin)
    {
        if (selected == pin) return;
        selected = pin;
        selectedAt = Time.unscaledTime;
    }

    internal IEnumerator ShowChapter(GameLevelInfo level, string levelPath)
    {
        string chapterPath = PinWorldEntryFlow.ScenePath(level.m_transitionScene);
        cardColor = level.m_transitionColor;
        cardLabel = LevelLabel(level);
        cardSubtitle = PinWorldEntryFlow.IsRoom(level) ? ChapterSubtitle : null;
        PinWorldEntryFlow.Preload(chapterPath);
        yield return PinWorldFader.To(cardColor, 1f, 0.7f);
        Hide();
        yield return PinWorldEntryFlow.LoadSingle(chapterPath);
        var scene = SceneManager.GetSceneByPath(chapterPath);
        title = SceneSprite(scene.GetRootGameObjects(), "TransitionWithChapter/TitleContainer/TitleImage");
        SilenceScene(scene, cardColor);
        stage = Stage.Card;
        cardBgAlpha = 1f;
        cardAlpha = 0f;
        PinWorldFader.Set(cardColor, 0f);
        PinWorldEntryFlow.Preload(levelPath);
        for (float t = 0; t < 1f; t += PinWorldFader.Step(0.9f)) { cardAlpha = Mathf.SmoothStep(0f, 1f, t); yield return null; }
        cardAlpha = 1f;
        yield return new WaitForSecondsRealtime(1.6f);
    }

    internal IEnumerator DissolveCard(float seconds)
    {
        if (blankCam != null) blankCam.gameObject.SetActive(false);
        for (float t = 0; t < 1f; t += PinWorldFader.Step(seconds)) { cardAlpha = cardBgAlpha = 1f - Mathf.SmoothStep(0f, 1f, t); yield return null; }
        cardAlpha = cardBgAlpha = 0f;
        Hide();
    }

    private void DrawCard(float width, float height)
    {
        GUI.color = new Color(cardColor.r, cardColor.g, cardColor.b, cardBgAlpha);
        GUI.DrawTexture(new Rect(0, 0, width, height), Texture2D.whiteTexture);
        GUI.color = new Color(1f, 1f, 1f, cardAlpha);
        if (title != null)
        {
            float titleWidth = width * 0.53f;
            float titleHeight = titleWidth * title.rect.height / title.rect.width;
            DrawSprite(new Rect((width - titleWidth) * 0.5f, height * 0.41f - titleHeight * 0.5f, titleWidth, titleHeight), title);
        }
        var label = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(height * 0.03f) };
        label.normal.textColor = Cream;
        if (cardSubtitle != null) GUI.Label(new Rect(0, height * 0.62f, width, height * 0.05f), cardSubtitle, label);
        GUI.Label(new Rect(0, title != null ? height * 0.94f : height * 0.39f, width, height * 0.05f), cardLabel, label);
        GUI.color = Color.white;
    }

    // Used by the migration smoke test to go through the same selection and load checks as the map buttons.
    public static string SimulatePlayAt(int index)
    {
        if (instance == null || instance.stage != Stage.Map) return "no map";
        if (PinWorldEntryFlow.IsLoading) return "busy";
        if (index < 0 || index >= instance.pins.Count) return "no level";
        var pin = instance.pins[index];
        if (!pin.unlocked) return "locked";
        instance.Select(pin);
        return PinWorldEntryFlow.EnterLevel(pin.level, instance) ? "play " + pin.level.name : "busy";
    }

#if UNITY_EDITOR
    public static string SimulatePlayScene(string sceneName)
    {
        if (instance == null || instance.stage != Stage.Map) return "no map";
        for (int i = 0; i < instance.pins.Count; i++)
        {
            var pin = instance.pins[i];
            if (MatchesScene(pin.level, sceneName)) return SimulatePlayAt(i);
        }
        if (sceneName == "Level13_LastScene_Stars")
        {
            if (!instance.starsUnlocked) return "stars locked";
            var ending = instance.pins.Find(pin => pin.level == PinWorldEntryFlow.Ending);
            if (ending == null) return "no ending pin";
            instance.Select(ending);
            return PinWorldEntryFlow.EnterEndingStars() ? "play " + sceneName : "busy";
        }
        if (MatchesScene(instance.lakeNight, sceneName))
        {
            var day = instance.pins.Find(pin => pin.level == PinWorldEntryFlow.LakeDay);
            if (day == null || !day.unlocked) return "day pin locked";
            instance.Select(day);
            return PinWorldEntryFlow.EnterLevel(instance.lakeNight, instance) ? "play " + sceneName : "night locked";
        }
        return "no level";
    }

    private static bool MatchesScene(GameLevelInfo level, string sceneName) =>
        PinWorldEntryFlow.TryLevelPath(level, out var path) && System.IO.Path.GetFileNameWithoutExtension(path) == sceneName;
#endif

    public static string SimulatePlaySecond() { return SimulatePlayAt(1); }
    public static string SimulatePlay() { return SimulatePlayAt(0); }
    public static string SimulateSelect()
    {
        if (instance == null || instance.stage != Stage.Map || instance.pins.Count == 0) return "no map";
        instance.Select(instance.pins[0]);
        return "selected";
    }
    public static string State() { return instance == null ? "none" : instance.stage + " selected=" + (instance.selected != null) + " busy=" + PinWorldEntryFlow.IsLoading + " card=" + instance.cardAlpha.ToString("F2"); }
}
