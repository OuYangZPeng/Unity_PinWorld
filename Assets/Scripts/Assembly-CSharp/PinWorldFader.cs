using System.Collections;
using UnityEngine;

// Full-screen colour overlay that survives scene loads (reconstructed transitions between Chest, Map, chapter card and levels).
public sealed class PinWorldFader : MonoBehaviour
{
    private static PinWorldFader instance;
    private Color color = Color.black;
    private float alpha;
    private Texture2D glow;
    private Vector2 glowCenter = new Vector2(0.5f, 0.5f);
    private float glowAlpha, glowSize = 1f;
    private Color glowColor = new Color(1f, 0.85f, 0.35f);

    public static PinWorldFader Instance
    {
        get
        {
            if (instance == null)
            {
                var go = new GameObject("PinWorld Fader (reconstructed)");
                DontDestroyOnLoad(go);
                instance = go.AddComponent<PinWorldFader>();
            }
            return instance;
        }
    }

    public static float Alpha { get { return instance == null ? 0f : instance.alpha; } }

    private bool loading;
    private double loadingStarted;
    private int loadingPercent = -1;
    private string loadingLabel;
    private GUIStyle loadingStyle;

    // Low FPS must not turn a short transition into a minute-long animation.
    public static float Step(float seconds) { return Time.unscaledDeltaTime / Mathf.Max(0.01f, seconds); }

    public static void Loading(bool visible, float progress = 0f)
    {
        var f = Instance;
        if (visible && !f.loading) f.loadingStarted = Time.realtimeSinceStartupAsDouble;
        f.loading = visible;
        int percent = Mathf.RoundToInt(Mathf.Clamp01(progress) * 100f);
        if (!visible || percent == f.loadingPercent) return;
        f.loadingPercent = percent;
        f.loadingLabel = percent < 100 ? "Loading... " + percent + "%" : "Loading...";
    }

    public static void Set(Color c, float a) { var f = Instance; f.color = c; f.alpha = a; }

    public static IEnumerator To(Color c, float target, float seconds)
    {
        var f = Instance;
        var fromC = f.color;
        float fromA = f.alpha;
        if (fromA <= 0.001f) fromC = c;
        double started = Time.realtimeSinceStartupAsDouble;
        double duration = Mathf.Max(0.01f, seconds);
        while (Time.realtimeSinceStartupAsDouble - started < duration)
        {
            float t = (float)((Time.realtimeSinceStartupAsDouble - started) / duration);
            float s = Mathf.SmoothStep(0f, 1f, t);
            f.color = Color.Lerp(fromC, c, s);
            f.alpha = Mathf.Lerp(fromA, target, s);
            yield return null;
        }
        f.color = c;
        f.alpha = target;
        PinWorldEntryFlow.LogElapsed("Fade complete target=" + target.ToString("F2") + " duration=" + seconds.ToString("F3") + "s", started);
    }

    public static IEnumerator FadeOut(float seconds)
    {
        if (instance == null) yield break;
        yield return To(instance.color, 0f, seconds);
    }

    // Soft radial bloom (e.g. the light pouring out of the opened chest); centre in viewport coords (y up).
    public static void Glow(Vector2 viewportCenter, float size, float a, Color c)
    {
        var f = Instance;
        f.glowCenter = viewportCenter;
        f.glowSize = size;
        f.glowAlpha = a;
        f.glowColor = c;
    }

    private void Awake()
    {
        const int n = 128;
        glow = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        var px = new Color32[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01(1f - d);
                a = a * a * (3f - 2f * a);
                px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255));
            }
        glow.SetPixels32(px);
        glow.Apply();
    }

    private void OnGUI()
    {
        GUI.depth = -1000;
        float W = Screen.width, H = Screen.height;
        if (glowAlpha > 0.001f)
        {
            float s = glowSize * Mathf.Max(W, H);
            var c = new Vector2(glowCenter.x * W, (1f - glowCenter.y) * H);
            GUI.color = new Color(glowColor.r, glowColor.g, glowColor.b, glowAlpha);
            GUI.DrawTexture(new Rect(c.x - s * 0.5f, c.y - s * 0.5f, s, s), glow);
        }
        if (alpha > 0.001f)
        {
            GUI.color = new Color(color.r, color.g, color.b, alpha);
            GUI.DrawTexture(new Rect(0, 0, W, H), Texture2D.whiteTexture);
        }
        GUI.color = Color.white;
        if (loading && Time.realtimeSinceStartupAsDouble - loadingStarted > 0.35)
        {
            GUI.color = new Color(0f, 0f, 0f, 0.65f);
            var r = new Rect(W * 0.40f, H * 0.82f, W * 0.20f, H * 0.065f);
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = Color.white;
            if (loadingStyle == null)
            {
                loadingStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
                loadingStyle.normal.textColor = Color.white;
            }
            loadingStyle.fontSize = Mathf.RoundToInt(H * 0.022f);
            GUI.Label(r, loadingLabel, loadingStyle);
        }
        GUI.color = Color.white;
    }
}
