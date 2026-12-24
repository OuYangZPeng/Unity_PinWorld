#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

internal static class PinWorldSceneReadAhead
{
    private static CancellationTokenSource current;
    private static string warmedScene;

    public static void Stop()
    {
        if (current == null) return;
        current.Cancel();
        current.Dispose();
        current = null;
    }

    public static void StartNext(string currentPath = null)
    {
        bool next = currentPath == null;
        foreach (var level in PinWorldEntryFlow.CampaignLevels())
        {
            if (!PinWorldEntryFlow.TryLevelPath(level, out var path)) continue;
            if (!next) { next = path == currentPath; continue; }
            if (PinWorldEntryFlow.IsLevelCompleted(Path.GetFileNameWithoutExtension(path))) continue;
            if (path != warmedScene) Start(path);
            return;
        }
    }

    private static async void Start(string scenePath)
    {
        Stop();
        current = new CancellationTokenSource();
        var token = current.Token;
        var root = Path.GetDirectoryName(Application.dataPath);
        try
        {
            var guids = await Task.Run(() => SceneReferences(Path.Combine(root, scenePath), token));
            if (token.IsCancellationRequested) return;
            var files = new List<string>(guids.Count);
            double slice = EditorApplication.timeSinceStartup;
            foreach (var guid in guids)
            {
                string asset = AssetDatabase.GUIDToAssetPath(guid);
                if (asset.StartsWith("Assets/", StringComparison.Ordinal))
                {
                    string ext = Path.GetExtension(asset);
                    if (ext == ".asset" || ext == ".mat" || ext == ".controller") files.Add(Path.Combine(root, asset));
                }
                if (EditorApplication.timeSinceStartup - slice < 0.001) continue;
                await Task.Yield();
                if (token.IsCancellationRequested) return;
                slice = EditorApplication.timeSinceStartup;
            }
            int count = await Task.Run(() => ReadPages(files, token));
            if (token.IsCancellationRequested) return;
            warmedScene = scenePath;
            Debug.Log($"[PinWorld Timing] Read ahead {Path.GetFileNameWithoutExtension(scenePath)}: {count} files");
        }
        catch (IOException) { /* Assets can be moved or reimported during Play Mode. */ }
        catch (UnauthorizedAccessException) { /* The normal Unity loader remains authoritative. */ }
    }

    private static HashSet<string> SceneReferences(string path, CancellationToken token)
    {
        const string prefix = ", guid: ";
        const int width = 32;
        var guids = new HashSet<string>(StringComparer.Ordinal);
        using var reader = File.OpenText(path);
        var buffer = new char[64 * 1024];
        int carry = 0;
        while (!token.IsCancellationRequested)
        {
            int length = reader.ReadBlock(buffer, carry, buffer.Length - carry) + carry;
            if (length == carry) break;
            int pos = 0;
            while (pos + prefix.Length + width <= length)
            {
                int match = buffer.AsSpan(pos, length - pos).IndexOf(prefix.AsSpan());
                if (match < 0) break;
                pos += match + prefix.Length;
                if (pos + width > length) break;
                guids.Add(new string(buffer, pos, width));
                pos += width;
            }
            carry = Math.Min(length, prefix.Length + width - 1);
            Array.Copy(buffer, length - carry, buffer, 0, carry);
        }
        return guids;
    }

    private static int ReadPages(List<string> files, CancellationToken token)
    {
        var buffer = new byte[64 * 1024];
        int count = 0;
        foreach (var path in files)
        {
            if (token.IsCancellationRequested) break;
            using var input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            input.Read(buffer, 0, buffer.Length);
            count++;
        }
        return count;
    }
}
#endif
