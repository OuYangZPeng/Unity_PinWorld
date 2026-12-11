using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// 批量清理因插件 DLL 被删除/禁用而失效的脚本引用（Missing Script）。
///
/// 菜单：Tools/Cleanup/*
///   1. 扫描失效组件       —— 用 Unity 对象 API 实测，结果权威，不会把 uGUI/TMP 等 legacy GUID 误判
///   2. 清理 Prefab         —— 移除 prefab 中 Missing 的脚本组件并保存
///   3. 清理 Scene          —— 逐个打开场景、移除 Missing 组件并保存
///   4. 列出失效 .asset     —— 脚本失效后无法加载的 MonoBehaviour/ScriptableObject 资源
///   5. 移出失效 .asset     —— 移动到 项目根/_OrphanedAssets/<时间戳>/，不删除，可随时移回
///
/// 说明：
///   * Prefab/Scene 均通过 Unity 官方 API 修改（PrefabUtility / GameObjectUtility），不手改 YAML，
///     不会破坏 prefab 变体、嵌套 prefab 与 overrides；
///   * .asset 一旦 m_Script 失效就无法在 Inspector 中修复，只能移出工程或删除。
/// </summary>
public static class MissingScriptCleaner
{
    const string ReportFile = "Logs/MissingScriptReport.txt";
    const string OrphanReportFile = "Logs/OrphanedAssets.txt";
    const string QuarantineFolderName = "_OrphanedAssets";

    // ------------------------------------------------------------------ 1. 扫描

    [MenuItem("Tools/Cleanup/1. 扫描失效组件", false, 1)]
    public static void Scan()
    {
        var prefabPaths = FindAssetPaths(".prefab", "t:Prefab");
        var scenePaths = FindAssetPaths(".unity", "t:Scene");
        var assetPaths = FindAssetPaths(".asset", null);

        var sb = new StringBuilder();
        var hits = new List<(string path, int count)>();
        var orphans = new List<string>();
        int scanned = 0;

        try
        {
            // Prefab
            for (int i = 0; i < prefabPaths.Count; i++)
            {
                var path = prefabPaths[i];
                EditorUtility.DisplayProgressBar("扫描 Prefab", path, (float)i / Mathf.Max(1, prefabPaths.Count));
                scanned++;
                int n = CountMissingInPrefab(path);
                if (n > 0) hits.Add((path, n));
            }

            // Scene（Additive 打开，不修改，扫描后立即关闭）
            for (int i = 0; i < scenePaths.Count; i++)
            {
                var path = scenePaths[i];
                EditorUtility.DisplayProgressBar("扫描 Scene", path, (float)i / Mathf.Max(1, scenePaths.Count));
                scanned++;
                int n = CountMissingInScene(path);
                if (n > 0) hits.Add((path, n));
            }

            // Asset
            for (int i = 0; i < assetPaths.Count; i++)
            {
                var path = assetPaths[i];
                EditorUtility.DisplayProgressBar("扫描 .asset", path, (float)i / Mathf.Max(1, assetPaths.Count));
                scanned++;
                if (IsOrphanAsset(path)) orphans.Add(path);
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        hits.Sort((a, b) => b.count.CompareTo(a.count));
        orphans.Sort(StringComparer.Ordinal);

        sb.AppendLine("# 失效脚本引用扫描报告");
        sb.AppendLine($"# 生成时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine($"# 扫描文件: {scanned} 个（Prefab {prefabPaths.Count} / Scene {scenePaths.Count} / Asset {assetPaths.Count}）");
        sb.AppendLine($"# 含 Missing 组件的场景/预制体: {hits.Count} 个，合计 {hits.Sum(h => h.count)} 个组件");
        sb.AppendLine($"# 无法加载的 .asset: {orphans.Count} 个");
        sb.AppendLine();
        sb.AppendLine("## Prefab / Scene 明细（用菜单 2、3 清理）");
        foreach (var h in hits) sb.AppendLine($"{h.count,6}  {h.path}");
        sb.AppendLine();
        sb.AppendLine("## 失效 .asset 明细（用菜单 5 移出工程）");
        foreach (var o in orphans) sb.AppendLine($"{o}");

        WriteReport(ReportFile, sb);
        Debug.Log($"[MissingScriptCleaner] 扫描完成：{hits.Count} 个 Prefab/Scene、{hits.Sum(h => h.count)} 个 Missing 组件；" +
                  $"{orphans.Count} 个失效 .asset。报告: {Path.GetFullPath(ReportFile)}");
    }

    // ------------------------------------------------------------ 2. 清理 Prefab

    [MenuItem("Tools/Cleanup/2. 清理 Prefab 中的 Missing 组件", false, 2)]
    public static void CleanupPrefabs()
    {
        var paths = FindAssetPaths(".prefab", "t:Prefab");
        if (paths.Count == 0)
        {
            Debug.LogWarning("[MissingScriptCleaner] 未找到任何 Prefab。");
            return;
        }

        if (!EditorUtility.DisplayDialog("清理 Prefab",
                $"将检查 {paths.Count} 个 Prefab，并移除其中 Missing 的脚本组件。\n\n" +
                "建议先执行「1. 扫描失效组件」确认影响范围。", "开始清理", "取消"))
            return;

        var log = new StringBuilder();
        int touched, removedTotal;
        CleanPrefabsInternal(paths, log, out touched, out removedTotal);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        WriteReport("Logs/CleanupPrefabs.txt", log);
        Debug.Log($"[MissingScriptCleaner] Prefab 清理完成：{touched} 个文件，共移除 {removedTotal} 个 Missing 组件。明细: Logs/CleanupPrefabs.txt");
    }

    // ------------------------------------------------------------- 3. 清理 Scene

    [MenuItem("Tools/Cleanup/3. 清理 Scene 中的 Missing 组件", false, 3)]
    public static void CleanupScenes()
    {
        var paths = FindAssetPaths(".unity", "t:Scene");
        if (paths.Count == 0)
        {
            Debug.LogWarning("[MissingScriptCleaner] 未找到任何 Scene。");
            return;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        if (!EditorUtility.DisplayDialog("清理 Scene",
                $"将逐个打开并检查 {paths.Count} 个 Scene，移除其中 Missing 的脚本组件并保存。\n\n" +
                "过程中会切换当前打开的场景，请先确认工作已保存。", "开始清理", "取消"))
            return;

        var log = new StringBuilder();
        int touched, removedTotal;
        CleanScenesInternal(paths, log, out touched, out removedTotal, true);

        WriteReport("Logs/CleanupScenes.txt", log);
        Debug.Log($"[MissingScriptCleaner] Scene 清理完成：{touched} 个场景，共移除 {removedTotal} 个 Missing 组件。明细: Logs/CleanupScenes.txt");
    }

    // ------------------------------------------------------- 4. 失效 .asset 清单

    [MenuItem("Tools/Cleanup/4. 列出失效的 .asset 资源", false, 4)]
    public static void ListOrphanAssets()
    {
        var orphans = CollectOrphanAssets();
        var sb = new StringBuilder();
        sb.AppendLine("# 失效的 .asset 资源（脚本已失效，无法加载，等同空资源）");
        sb.AppendLine($"# 生成时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}    数量: {orphans.Count}");
        sb.AppendLine();
        foreach (var path in orphans) sb.AppendLine(path);

        WriteReport(OrphanReportFile, sb);
        Debug.Log($"[MissingScriptCleaner] 失效 .asset 共 {orphans.Count} 个。清单: {Path.GetFullPath(OrphanReportFile)}\n" +
                  "如需清理，可执行「5. 将失效的 .asset 移出工程」。");
    }

    // ------------------------------------------------------- 5. 移出失效 .asset

    [MenuItem("Tools/Cleanup/5. 将失效的 .asset 移出工程（可恢复）", false, 5)]
    public static void QuarantineOrphanAssets()
    {
        var orphans = CollectOrphanAssets();
        if (orphans.Count == 0)
        {
            Debug.Log("[MissingScriptCleaner] 没有发现失效的 .asset。");
            return;
        }

        if (!EditorUtility.DisplayDialog("移出失效 .asset",
                $"共 {orphans.Count} 个 .asset 的脚本已失效（无法加载，等同空资源）。\n\n" +
                $"它们将被移动到项目根目录的「{QuarantineFolderName}」中（不删除，可随时移回）。\n" +
                "请确认这些配置资源确实不再需要后继续。", "开始移动", "取消"))
            return;

        var log = new StringBuilder();
        int moved, failed;
        string destRoot;
        QuarantineInternal(orphans, log, out moved, out failed, out destRoot);

        AssetDatabase.Refresh();
        WriteReport("Logs/QuarantinedAssets.txt", log);
        Debug.Log($"[MissingScriptCleaner] 已移出 {moved} 个失效 .asset（失败 {failed}）。备份目录: {destRoot}\n明细: Logs/QuarantinedAssets.txt");
    }

    // --------------------------------------------------------------- 6. 批处理

    /// <summary>无弹窗一键流程：清理 Prefab → 清理 Scene → 移出失效 .asset（批处理/命令行用）。</summary>
    [MenuItem("Tools/Cleanup/6. 一键清理（无弹窗）", false, 6)]
    public static void RunAll()
    {
        var started = DateTime.Now;
        var summary = new StringBuilder();
        summary.AppendLine($"# 一键清理 {started:yyyy-MM-dd HH:mm:ss}");

        // Prefab
        var prefabPaths = FindAssetPaths(".prefab", "t:Prefab");
        var prefabLog = new StringBuilder();
        int pfTouched, pfRemoved;
        CleanPrefabsInternal(prefabPaths, prefabLog, out pfTouched, out pfRemoved);
        AssetDatabase.SaveAssets();
        WriteReport("Logs/CleanupPrefabs.txt", prefabLog);
        summary.AppendLine($"Prefab: 处理 {prefabPaths.Count} 个，修改 {pfTouched} 个，移除组件 {pfRemoved} 个");

        // Scene
        var scenePaths = FindAssetPaths(".unity", "t:Scene");
        var sceneLog = new StringBuilder();
        int scTouched, scRemoved;
        CleanScenesInternal(scenePaths, sceneLog, out scTouched, out scRemoved, true);
        WriteReport("Logs/CleanupScenes.txt", sceneLog);
        summary.AppendLine($"Scene: 处理 {scenePaths.Count} 个，修改 {scTouched} 个，移除组件 {scRemoved} 个");

        // 失效 .asset
        var orphans = CollectOrphanAssets();
        var quarantineLog = new StringBuilder();
        int moved = 0, failed = 0;
        string destRoot = null;
        if (orphans.Count > 0)
            QuarantineInternal(orphans, quarantineLog, out moved, out failed, out destRoot);
        AssetDatabase.Refresh();
        WriteReport("Logs/QuarantinedAssets.txt", quarantineLog);
        WriteReport(OrphanReportFile, quarantineLog);
        summary.AppendLine($"失效 .asset: 共 {orphans.Count} 个，移出 {moved} 个，失败 {failed} 个");
        if (!string.IsNullOrEmpty(destRoot)) summary.AppendLine($"备份目录: {destRoot}");
        summary.AppendLine($"耗时: {(DateTime.Now - started).TotalSeconds:F1}s");

        WriteReport("Logs/CleanupSummary.txt", summary);
        Debug.Log("[MissingScriptCleaner] 一键清理完成\n" + summary);
    }

    // ------------------------------------------------------------------ 内部实现

    static void CleanPrefabsInternal(List<string> paths, StringBuilder log, out int touched, out int removedTotal)
    {
        touched = 0;
        removedTotal = 0;
        try
        {
            for (int i = 0; i < paths.Count; i++)
            {
                var path = paths[i];
                EditorUtility.DisplayProgressBar("清理 Prefab", path, (float)i / Mathf.Max(1, paths.Count));

                GameObject root = null;
                try
                {
                    root = PrefabUtility.LoadPrefabContents(path);
                    int removed = RemoveMissingComponents(root);
                    if (removed > 0)
                    {
                        PrefabUtility.SaveAsPrefabAsset(root, path);
                        touched++;
                        removedTotal += removed;
                        log.AppendLine($"{path}\t移除 {removed}");
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"[MissingScriptCleaner] 处理 Prefab 失败: {path}\n{e}");
                }
                finally
                {
                    if (root != null) PrefabUtility.UnloadPrefabContents(root);
                }
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }

    static void CleanScenesInternal(List<string> paths, StringBuilder log, out int touched, out int removedTotal,
                                    bool restorePrevious)
    {
        touched = 0;
        removedTotal = 0;
        var previousScene = EditorSceneManager.GetActiveScene().path;

        try
        {
            for (int i = 0; i < paths.Count; i++)
            {
                var path = paths[i];
                EditorUtility.DisplayProgressBar("清理 Scene", path, (float)i / Mathf.Max(1, paths.Count));

                try
                {
                    var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                    int removed = 0;
                    foreach (var go in scene.GetRootGameObjects())
                        removed += RemoveMissingComponents(go);

                    if (removed > 0)
                    {
                        EditorSceneManager.MarkSceneDirty(scene);
                        EditorSceneManager.SaveScene(scene);
                        touched++;
                        removedTotal += removed;
                        log.AppendLine($"{path}\t移除 {removed}");
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"[MissingScriptCleaner] 处理 Scene 失败: {path}\n{e}");
                }
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
            if (restorePrevious && !string.IsNullOrEmpty(previousScene) && File.Exists(previousScene))
            {
                try { EditorSceneManager.OpenScene(previousScene, OpenSceneMode.Single); }
                catch { /* 恢复失败忽略 */ }
            }
        }
    }

    static void QuarantineInternal(List<string> orphans, StringBuilder log, out int moved, out int failed, out string destRoot)
    {
        moved = 0;
        failed = 0;
        var projectRoot = Path.GetDirectoryName(Application.dataPath);
        var stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        destRoot = Path.Combine(projectRoot, QuarantineFolderName, stamp);

        try
        {
            for (int i = 0; i < orphans.Count; i++)
            {
                var path = orphans[i];
                EditorUtility.DisplayProgressBar("移出失效 .asset", path, (float)i / Mathf.Max(1, orphans.Count));

                try
                {
                    var rel = path.Substring("Assets/".Length);
                    var dest = Path.Combine(destRoot, rel);
                    var destDir = Path.GetDirectoryName(dest);
                    if (!string.IsNullOrEmpty(destDir)) Directory.CreateDirectory(destDir);

                    File.Move(path, dest);
                    var meta = path + ".meta";
                    if (File.Exists(meta)) File.Move(meta, dest + ".meta");

                    moved++;
                    log.AppendLine($"{path} -> {dest}");
                }
                catch (Exception e)
                {
                    failed++;
                    Debug.LogError($"[MissingScriptCleaner] 移动失败: {path}\n{e}");
                }
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }

    static List<string> FindAssetPaths(string extension, string typeFilter)
    {
        IEnumerable<string> paths;
        if (typeFilter == null)
        {
            // 无法用类型过滤器查（失效资源没有类型），直接遍历文件
            paths = Directory.GetFiles("Assets", "*" + extension, SearchOption.AllDirectories)
                             .Select(p => p.Replace('\\', '/'))
                             .Where(p => !p.EndsWith(".meta", StringComparison.OrdinalIgnoreCase));
        }
        else
        {
            paths = AssetDatabase.FindAssets(typeFilter, new[] { "Assets" })
                                 .Select(AssetDatabase.GUIDToAssetPath)
                                 .Where(p => p.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase));
        }

        return paths
            .Where(p => p.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
            .Distinct()
            .OrderBy(p => p, StringComparer.Ordinal)
            .ToList();
    }

    static int CountMissingInPrefab(string path)
    {
        GameObject root = null;
        try
        {
            root = PrefabUtility.LoadPrefabContents(path);
            return CountMissingComponents(root);
        }
        catch (Exception e)
        {
            Debug.LogError($"[MissingScriptCleaner] 读取 Prefab 失败: {path}\n{e}");
            return 0;
        }
        finally
        {
            if (root != null) PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static int CountMissingInScene(string path)
    {
        UnityEngine.SceneManagement.Scene scene = default;
        try
        {
            scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            int n = 0;
            foreach (var go in scene.GetRootGameObjects())
                n += CountMissingComponents(go);
            return n;
        }
        catch (Exception e)
        {
            Debug.LogError($"[MissingScriptCleaner] 读取 Scene 失败: {path}\n{e}");
            return 0;
        }
        finally
        {
            if (scene.IsValid() && scene.isLoaded)
            {
                try { EditorSceneManager.CloseScene(scene, true); }
                catch { /* 关闭失败忽略 */ }
            }
        }
    }

    static bool IsOrphanAsset(string path)
    {
        try
        {
            // 只有带 m_Script 的资源才会有脚本失效问题；先看文本，避免无谓地加载模型/贴图等资源
            if (!FileContainsScriptRef(path)) return false;
            // 脚本失效的 MonoBehaviour/ScriptableObject 资源无法作为主资源加载
            return AssetDatabase.LoadMainAssetAtPath(path) == null;
        }
        catch
        {
            return false;
        }
    }

    static bool FileContainsScriptRef(string path)
    {
        try
        {
            using (var reader = new StreamReader(path, Encoding.UTF8, true))
            {
                var buffer = new char[4096];
                int read = reader.Read(buffer, 0, buffer.Length);
                return new string(buffer, 0, read).Contains("m_Script:");
            }
        }
        catch
        {
            return false;
        }
    }

    static List<string> CollectOrphanAssets()
    {
        var result = new List<string>();
        var paths = FindAssetPaths(".asset", null);
        try
        {
            for (int i = 0; i < paths.Count; i++)
            {
                EditorUtility.DisplayProgressBar("检查 .asset", paths[i], (float)i / Mathf.Max(1, paths.Count));
                if (IsOrphanAsset(paths[i])) result.Add(paths[i]);
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
        result.Sort(StringComparer.Ordinal);
        return result;
    }

    static int CountMissingComponents(GameObject root)
    {
        if (root == null) return 0;
        int n = 0;
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
            n += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
        return n;
    }

    /// <summary>递归移除 GameObject 上所有 Missing 的 MonoBehaviour，返回移除数量。</summary>
    static int RemoveMissingComponents(GameObject root)
    {
        if (root == null) return 0;
        int removed = 0;
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
        {
            var go = t.gameObject;
            if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go) > 0)
                removed += GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);
        }
        return removed;
    }

    static void WriteReport(string path, StringBuilder content)
    {
        try
        {
            var dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(path, content.ToString(), Encoding.UTF8);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[MissingScriptCleaner] 写报告失败: {path} ({e.Message})");
        }
    }
}
