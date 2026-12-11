// 临时诊断：检查 prefab/场景里 UI 组件是否能正确解析。用完即删。
using System.Text;
using UnityEditor;
using UnityEngine;

public static class UiRefCheck
{
    // 检查当前打开的场景：统计 missing，并单独报告 MonkHudIndicator 的引用
    public static string Scene()
    {
        var sb = new StringBuilder();
        int total = 0, missing = 0;
        var names = new StringBuilder();
        foreach (GameObject root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                Component[] comps = t.GetComponents<Component>();
                for (int i = 0; i < comps.Length; i++)
                {
                    total++;
                    if (comps[i] == null)
                    {
                        missing++;
                        if (names.Length < 1200) names.Append(t.name).Append("; ");
                        continue;
                    }

                    var view = comps[i] as UI.HUD.MonkHudIndicatorView;
                    if (view != null)
                    {
                        var so = new SerializedObject(view);
                        sb.Append("[MonkHud] ")
                          .Append("collectedImage=").Append(so.FindProperty("_collectedImage").objectReferenceValue)
                          .Append(" notCollected=").Append(so.FindProperty("_notCollectedImage").objectReferenceValue)
                          .Append(" monk=").Append(so.FindProperty("_collectableMonk").objectReferenceValue)
                          .AppendLine();
                    }
                }
            }
        }
        return "scene total=" + total + " missing=" + missing + "\n" + sb + names;
    }

    public static string Check(string path)
    {
        GameObject root;
        try { root = PrefabUtility.LoadPrefabContents(path); }
        catch (System.Exception e) { return "load fail: " + e.Message; }

        var sb = new StringBuilder();
        int total = 0, missing = 0, images = 0;
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
        {
            Component[] comps = t.GetComponents<Component>();
            for (int i = 0; i < comps.Length; i++)
            {
                total++;
                if (comps[i] == null)
                {
                    missing++;
                    sb.Append(t.name).Append("; ");
                    continue;
                }

                var img = comps[i] as UnityEngine.UI.Image;
                if (img != null)
                {
                    images++;
                    sb.Append(t.name).Append("=Image(").Append(img.sprite == null ? "noSprite" : img.sprite.name)
                      .Append(") ");
                }
            }
        }

        PrefabUtility.UnloadPrefabContents(root);
        return "total=" + total + " missing=" + missing + " image=" + images + " | " + sb;
    }
}
