// 临时诊断工具：导出 UI 节点详情（含 inactive、sprite、缺失组件）。用完即删。
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public static class PinWorldUiDump
{
    static readonly string OutPath = "Temp/ui-dump.txt";

    public static string Right(string ratio)
    {
        float min = 0.55f;
        float.TryParse(ratio, System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out min);

        var sb = new StringBuilder();
        float cut = Screen.width * min;
        sb.AppendLine("# screen=" + Screen.width + "x" + Screen.height + " cutX=" + cut.ToString("F0"));

        Canvas[] canvases = UnityEngine.Object.FindObjectsOfType<Canvas>();
        Array.Sort(canvases, (a, b) => a.sortingOrder.CompareTo(b.sortingOrder));
        sb.AppendLine("# canvases=" + canvases.Length);

        var seen = new HashSet<int>();
        for (int i = 0; i < canvases.Length; i++)
        {
            Canvas c = canvases[i];
            if (c == null) continue;

            sb.AppendLine();
            sb.AppendLine("== Canvas '" + c.name + "' order=" + c.sortingOrder +
                          " mode=" + c.renderMode + " enabled=" + c.enabled +
                          " active=" + c.gameObject.activeInHierarchy);

            RectTransform[] all = c.GetComponentsInChildren<RectTransform>(true);
            for (int j = 0; j < all.Length; j++)
            {
                RectTransform rt = all[j];
                if (rt == null || !seen.Add(rt.GetInstanceID())) continue;

                Vector3 sp = RectTransformUtility.WorldToScreenPoint(null, rt.position);
                if (sp.x < cut) continue;

                sb.Append(rt.gameObject.activeInHierarchy ? "  " : "  (off) ")
                  .Append(Path_(rt))
                  .Append("  @x=").Append(sp.x.ToString("F0"))
                  .Append(" y=").Append(sp.y.ToString("F0"))
                  .Append(" w=").Append(rt.rect.width.ToString("F0"))
                  .Append(" h=").Append(rt.rect.height.ToString("F0"));
                sb.AppendLine();
                sb.Append("       ").AppendLine(Describe(rt.gameObject));
            }
        }

        Directory.CreateDirectory("Temp");
        File.WriteAllText(OutPath, sb.ToString(), new UTF8Encoding(false));
        return Path.GetFullPath(OutPath) + " (" + sb.ToString().Length + " chars)";
    }

    // 把屏幕画面缩成 ASCII 灰度图，方便在纯文本环境里判断右侧有什么。
    public static string Ascii(string size)
    {
        int cols = 120;
        int rows = 34;
        string[] parts = (size ?? "").Split('x');
        if (parts.Length == 2)
        {
            int.TryParse(parts[0], out cols);
            int.TryParse(parts[1], out rows);
        }
        if (cols < 20) cols = 120;
        if (rows < 8) rows = 34;

        var tex = ScreenCapture.CaptureScreenshotAsTexture();
        var rt = RenderTexture.GetTemporary(cols, rows, 0);
        Graphics.Blit(tex, rt);
        RenderTexture prev = RenderTexture.active;
        RenderTexture.active = rt;
        var small = new Texture2D(cols, rows, TextureFormat.RGBA32, false);
        small.ReadPixels(new Rect(0, 0, cols, rows), 0, 0);
        small.Apply();
        RenderTexture.active = prev;
        RenderTexture.ReleaseTemporary(rt);
        UnityEngine.Object.DestroyImmediate(tex);

        string ramp = " .:-=+*#%@";
        var sb = new StringBuilder();
        sb.AppendLine("# ascii " + cols + "x" + rows + " (screen " + Screen.width + "x" + Screen.height + ")");
        for (int y = rows - 1; y >= 0; y--)
        {
            float lineSum = 0f;
            for (int x = 0; x < cols; x++)
            {
                Color c = small.GetPixel(x, y);
                float lum = 0.299f * c.r + 0.587f * c.g + 0.114f * c.b;
                lineSum += lum;
                int idx = Mathf.Clamp((int)(lum * (ramp.Length - 1)), 0, ramp.Length - 1);
                sb.Append(ramp[idx]);
            }
            sb.Append("  |avg ").Append((lineSum / cols).ToString("F2")).AppendLine();
        }
        UnityEngine.Object.DestroyImmediate(small);

        Directory.CreateDirectory("Temp");
        File.WriteAllText("Temp/ascii.txt", sb.ToString(), new UTF8Encoding(false));
        return Path.GetFullPath("Temp/ascii.txt");
    }

    // 按名字找 GameObject，输出其组件与所有字段值（含私有序列化字段是否为 null）。
    public static string Inspect(string name)
    {
        var sb = new StringBuilder();
        GameObject[] all = Resources.FindObjectsOfTypeAll<GameObject>();
        var hits = new List<GameObject>();
        for (int i = 0; i < all.Length; i++)
        {
            if (all[i] == null || all[i].name != name) continue;
            if (all[i].scene.name == null) continue; // 只看场景对象
            hits.Add(all[i]);
        }

        sb.AppendLine("# Inspect '" + name + "' hits=" + hits.Count);
        for (int i = 0; i < hits.Count; i++)
        {
            GameObject go = hits[i];
            sb.AppendLine();
            sb.AppendLine("## " + Path_(go.transform) + "  active=" + go.activeInHierarchy);
            Component[] comps = go.GetComponents<Component>();
            for (int c = 0; c < comps.Length; c++)
            {
                if (comps[c] == null)
                {
                    sb.AppendLine("  - <MISSING SCRIPT>");
                    continue;
                }

                Type t = comps[c].GetType();
                if (t == typeof(RectTransform)) continue;
                sb.AppendLine("  - " + t.FullName);

                FieldInfo[] fields = t.GetFields(BindingFlags.Instance | BindingFlags.Public |
                                                 BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
                for (int f = 0; f < fields.Length; f++)
                {
                    string val;
                    try
                    {
                        object v = fields[f].GetValue(comps[c]);
                        if (v == null) val = "null";
                        else if (v is UnityEngine.Object) val = "<" + ((UnityEngine.Object)v).name + "> (" + v.GetType().Name + ")";
                        else val = v.ToString();
                    }
                    catch (Exception e) { val = "<err " + e.GetType().Name + ">"; }

                    sb.AppendLine("      " + fields[f].Name + " = " + val);
                }
            }

            // 子物体
            if (go.transform.childCount > 0)
            {
                sb.AppendLine("  children:");
                for (int c = 0; c < go.transform.childCount; c++)
                {
                    Transform ch = go.transform.GetChild(c);
                    sb.AppendLine("    * " + ch.name + " active=" + ch.gameObject.activeSelf +
                                  " comps=" + Describe(ch.gameObject));
                }
            }
        }

        Directory.CreateDirectory("Temp");
        File.WriteAllText("Temp/inspect.txt", sb.ToString(), new UTF8Encoding(false));
        return Path.GetFullPath("Temp/inspect.txt");
    }

    static string Path_(Transform t)
    {
        var parts = new List<string>();
        int guard = 0;
        while (t != null && guard++ < 12)
        {
            parts.Insert(0, t.name);
            t = t.parent;
        }
        return string.Join("/", parts.ToArray());
    }

    static string Describe(GameObject go)
    {
        var sb = new StringBuilder();
        Component[] comps = go.GetComponents<Component>();
        for (int i = 0; i < comps.Length; i++)
        {
            if (comps[i] == null)
            {
                sb.Append("MISSING ");
                continue;
            }

            Type t = comps[i].GetType();
            if (t == typeof(RectTransform) || t == typeof(CanvasRenderer)) continue;

            sb.Append(t.Name);
            if (comps[i] is Graphic)
            {
                Graphic g = (Graphic)comps[i];
                Color col = g.color;
                sb.Append("{sprite=").Append(g is Image && ((Image)g).sprite != null
                        ? ((Image)g).sprite.name : "null")
                  .Append(",color=").Append(ColorUtility.ToHtmlStringRGBA(col))
                  .Append(",enabled=").Append(g.enabled)
                  .Append(",raycast=").Append(g.raycastTarget)
                  .Append("}");
            }
            else if (t.Name.StartsWith("TextMeshPro"))
            {
                var p = t.GetProperty("text");
                sb.Append("{\"").Append(p != null ? (p.GetValue(comps[i], null) as string) : null).Append("\"}");
            }
            else if (t == typeof(CanvasGroup))
            {
                CanvasGroup cg = (CanvasGroup)comps[i];
                sb.Append("{alpha=").Append(cg.alpha.ToString("F2")).Append(",interactable=").Append(cg.interactable).Append("}");
            }
            sb.Append(' ');
        }
        return sb.ToString().Trim();
    }
}
