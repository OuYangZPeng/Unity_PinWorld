// Editor-only bridge that lets an external MCP client drive this Unity Editor over a
// loopback TCP port. Requests are one line: `cmd=<name>&key=value&...` (URL-encoded).
// Responses are one JSON object per line: {"ok":true,"data":...} / {"ok":false,"error":"..."}.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class PinWorldMcpBridge
{
    public const int DefaultPort = 6400;

    const string PortKey = "PinWorldMcp.Port";
    const string SeqKey = "PinWorldMcp.LogSeq";
    const long MaxLogBytes = 8L * 1024 * 1024;

    static TcpListener _listener;
    static Thread _thread;
    static volatile bool _running;

    static readonly Queue<Job> Jobs = new Queue<Job>();
    static readonly object JobLock = new object();

    static readonly object LogLock = new object();
    static int _seq;

    sealed class Job
    {
        public string Request;
        public string Response;
        public readonly ManualResetEventSlim Done = new ManualResetEventSlim(false);
    }

    static PinWorldMcpBridge()
    {
        // SessionState 在编辑器重启后会清空，而 console.jsonl 里的旧行还在；
        // 取两者最大值，保证 seq 跨签到始终单调，客户端的 since 过滤才不会把历史当新增。
        _seq = Math.Max(SessionState.GetInt(SeqKey, 0), MaxSeqInLogFile());
        Application.logMessageReceivedThreaded += OnLogMessage;
        EditorApplication.update += Pump;
        EditorApplication.quitting += Shutdown;
        SnapshotScriptTicks();
        Start();
    }

    static int Port
    {
        get { return SessionState.GetInt(PortKey, DefaultPort); }
    }

    static string ProjectRoot
    {
        get { return Path.GetFullPath("."); }
    }

    static string LogDir
    {
        get { return Path.Combine(ProjectRoot, "Library/PinWorldMcp"); }
    }

    static string LogFile
    {
        get { return Path.Combine(LogDir, "console.jsonl"); }
    }

    // ---------------------------------------------------------------- server

    [MenuItem("Tools/PinWorld MCP/Restart Bridge")]
    static void MenuRestart()
    {
        Shutdown();
        Start();
    }

    [MenuItem("Tools/PinWorld MCP/Status")]
    static void MenuStatus()
    {
        Debug.Log("[PinWorldMCP] running=" + _running + " port=" + Port + " logSeq=" + _seq);
    }

    static void Start()
    {
        if (_running) return;
        try
        {
            _listener = new TcpListener(IPAddress.Loopback, Port);
            _listener.Start();
        }
        catch (Exception e)
        {
            Debug.LogWarning("[PinWorldMCP] 无法监听 127.0.0.1:" + Port + " -> " + e.Message);
            return;
        }

        _running = true;
        _thread = new Thread(AcceptLoop) { IsBackground = true, Name = "PinWorldMcpBridge" };
        _thread.Start();
        Debug.Log("[PinWorldMCP] listening on 127.0.0.1:" + Port);
    }

    static void Shutdown()
    {
        _running = false;
        try
        {
            if (_listener != null) _listener.Stop();
        }
        catch { }
        _listener = null;
    }

    static void AcceptLoop()
    {
        while (_running)
        {
            TcpClient client = null;
            try
            {
                client = _listener.AcceptTcpClient();
            }
            catch
            {
                break;
            }

            try
            {
                Serve(client);
            }
            catch (IOException)
            {
                // 域重载/客户端断开：正常情况，不写日志以免污染 Console
            }
            catch (ObjectDisposedException)
            {
            }
            catch (Exception e)
            {
                Debug.LogWarning("[PinWorldMCP] request failed: " + e.Message);
            }
            finally
            {
                try { client.Close(); } catch { }
            }
        }
    }

    static void Serve(TcpClient client)
    {
        client.NoDelay = true;
        using (NetworkStream stream = client.GetStream())
        using (var reader = new StreamReader(stream, new UTF8Encoding(false)))
        using (var writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true })
        {
            string line = reader.ReadLine();
            if (string.IsNullOrEmpty(line)) return;

            string response;
            try
            {
                response = Dispatch(line);
            }
            catch (Exception e)
            {
                response = Error(e.GetType().Name + ": " + e.Message);
            }
            if (string.IsNullOrEmpty(response)) response = Error("empty response from bridge");
            writer.WriteLine(response);
        }
    }

    static string Dispatch(string line)
    {
        var job = new Job { Request = line };
        lock (JobLock) Jobs.Enqueue(job);

        if (!job.Done.Wait(TimeSpan.FromSeconds(180)))
            return Error("主线程超时：编辑器可能正在编译或域重载，请重试");
        return job.Response;
    }

    static void Pump()
    {
        while (true)
        {
            Job job;
            lock (JobLock)
            {
                if (Jobs.Count == 0) return;
                job = Jobs.Dequeue();
            }

            try
            {
                job.Response = Handle(job.Request);
            }
            catch (Exception e)
            {
                job.Response = Error(e.GetType().Name + ": " + e.Message);
            }
            finally
            {
                job.Done.Set();
            }
        }
    }

    // ---------------------------------------------------------------- commands

    static string Handle(string line)
    {
        Dictionary<string, List<string>> q = ParseQuery(line);
        string cmd = Get(q, "cmd", "").ToLowerInvariant();

        switch (cmd)
        {
            case "ping":
                return Ok("{\"pong\":true,\"unityVersion\":" + Q(Application.unityVersion) + "}");
            case "status":
                return Ok(StatusData());
            case "console":
                return Ok(ConsoleData(q));
            case "consoleclear":
                return Ok(ClearLog());
            case "refresh":
                return Ok(RefreshData(q));
            case "menu":
                return Ok(MenuData(q));
            case "invoke":
                return Ok(InvokeData(q));
            case "play":
                EditorApplication.isPlaying = true;
                return Ok(StatusData());
            case "stop":
                EditorApplication.isPaused = false;
                EditorApplication.isPlaying = false;
                return Ok(StatusData());
            case "pause":
                EditorApplication.isPaused = ToBool(Get(q, "on", "1"));
                return Ok(StatusData());
            case "scene":
                return Ok(SceneData(q));
            case "hierarchy":
                return Ok(HierarchyData(q));
            case "screenshot":
                return Ok(ScreenshotData());
            case "logpath":
                return Ok("{\"path\":" + Q(LogFile) + ",\"exists\":" + B(File.Exists(LogFile)) + "}");
            default:
                return Error("unknown cmd: '" + cmd + "'");
        }
    }

    static string StatusData()
    {
        Scene scene = SceneManager.GetActiveScene();
        var sb = new StringBuilder("{");
        sb.Append("\"unityVersion\":").Append(Q(Application.unityVersion));
        sb.Append(",\"projectPath\":").Append(Q(ProjectRoot));
        sb.Append(",\"isCompiling\":").Append(B(EditorApplication.isCompiling));
        sb.Append(",\"isUpdating\":").Append(B(EditorApplication.isUpdating));
        sb.Append(",\"isPlaying\":").Append(B(EditorApplication.isPlaying));
        sb.Append(",\"isPaused\":").Append(B(EditorApplication.isPaused));
        sb.Append(",\"scenePath\":").Append(Q(scene.path));
        sb.Append(",\"sceneName\":").Append(Q(scene.name));
        sb.Append(",\"sceneDirty\":").Append(B(scene.isDirty));
        sb.Append(",\"logSeq\":").Append(_seq.ToString(CultureInfo.InvariantCulture));
        sb.Append(",\"port\":").Append(Port.ToString(CultureInfo.InvariantCulture));
        sb.Append(",\"scriptsMtime\":").Append(ScriptsMtime().ToString(CultureInfo.InvariantCulture));
        sb.Append("}");
        return sb.ToString();
    }

    // 脚本程序集最新写入时间，客户端据此判断「这次编译真的发生了」。
    static long ScriptsMtime()
    {
        try
        {
            string dir = Path.Combine(ProjectRoot, "Library/ScriptAssemblies");
            if (!Directory.Exists(dir)) return 0;

            long newest = 0;
            string[] files = Directory.GetFiles(dir, "*.dll");
            for (int i = 0; i < files.Length; i++)
            {
                long ticks = File.GetLastWriteTimeUtc(files[i]).Ticks;
                if (ticks > newest) newest = ticks;
            }
            return newest;
        }
        catch
        {
            return 0;
        }
    }

    static readonly Dictionary<string, long> FileTicks = new Dictionary<string, long>();

    // Auto Refresh 关闭时 AssetDatabase.Refresh() 不检测改动，所以自己做一份
    // 脚本文件的 mtime 快照，把变化的文件用 ForceSynchronousImport 逐个导入。
    static void SnapshotScriptTicks()
    {
        FileTicks.Clear();
        foreach (string path in EnumerateScriptFiles()) FileTicks[path] = SafeTicks(path);
    }

    static List<string> EnumerateScriptFiles()
    {
        var result = new List<string>();
        string assetsDir = Path.Combine(ProjectRoot, "Assets");
        if (!Directory.Exists(assetsDir)) return result;

        try
        {
            string[] patterns = { "*.cs", "*.asmdef" };
            for (int p = 0; p < patterns.Length; p++)
            {
                string[] files = Directory.GetFiles(assetsDir, patterns[p], SearchOption.AllDirectories);
                for (int i = 0; i < files.Length; i++)
                    result.Add(files[i].Substring(ProjectRoot.Length + 1).Replace('\\', '/'));
            }
        }
        catch
        {
        }
        return result;
    }

    static long SafeTicks(string relativePath)
    {
        try { return File.GetLastWriteTimeUtc(Path.Combine(ProjectRoot, relativePath)).Ticks; }
        catch { return 0; }
    }

    static string RefreshData(Dictionary<string, List<string>> q)
    {
        List<string> explicitPaths;
        q.TryGetValue("path", out explicitPaths);

        var imported = new List<string>();
        if (explicitPaths != null && explicitPaths.Count > 0)
        {
            for (int i = 0; i < explicitPaths.Count; i++)
            {
                if (explicitPaths[i].Length == 0) continue;
                AssetDatabase.ImportAsset(explicitPaths[i],
                    ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
                imported.Add(explicitPaths[i]);
                if (FileTicks.ContainsKey(explicitPaths[i])) FileTicks[explicitPaths[i]] = SafeTicks(explicitPaths[i]);
            }
        }
        else
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);

            List<string> files = EnumerateScriptFiles();
            for (int i = 0; i < files.Count; i++)
            {
                string path = files[i];
                long ticks = SafeTicks(path);
                long prev;
                bool known = FileTicks.TryGetValue(path, out prev);
                if (known && prev == ticks) continue;

                FileTicks[path] = ticks;
                // 启动时已为全部脚本建立基线，因此这里「未知」的文件就是新增文件，也要导入
                AssetDatabase.ImportAsset(path,
                    ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
                imported.Add(path);
            }

            var removed = new List<string>();
            foreach (KeyValuePair<string, long> pair in FileTicks)
            {
                if (!File.Exists(Path.Combine(ProjectRoot, pair.Key))) removed.Add(pair.Key);
            }
            for (int i = 0; i < removed.Count; i++) FileTicks.Remove(removed[i]);
        }

        StringBuilder sb = new StringBuilder("[");
        for (int i = 0; i < imported.Count; i++)
        {
            if (i > 0) sb.Append(',');
            sb.Append(Q(imported[i]));
        }
        sb.Append(']');

        return "{\"imported\":" + sb + ",\"importedCount\":" +
               imported.Count.ToString(CultureInfo.InvariantCulture) + "," +
               StatusData().Substring(1);
    }

    static string MenuData(Dictionary<string, List<string>> q)
    {
        string path = Get(q, "path", "");
        if (path.Length == 0) throw new ArgumentException("缺少 path 参数");
        bool ok = EditorApplication.ExecuteMenuItem(path);
        return "{\"menu\":" + Q(path) + ",\"executed\":" + B(ok) + "}";
    }

    static string SceneData(Dictionary<string, List<string>> q)
    {
        string path = Get(q, "path", "");
        if (path.Length == 0) return StatusData();
        if (EditorApplication.isPlaying)
            throw new InvalidOperationException("Play 模式下无法打开场景，请先 stop");

        if (!File.Exists(path) && !File.Exists(Path.Combine(ProjectRoot, path)))
            throw new FileNotFoundException("场景不存在: " + path);

        Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        return "{\"scenePath\":" + Q(scene.path) + ",\"sceneName\":" + Q(scene.name) + "}";
    }

    static string HierarchyData(Dictionary<string, List<string>> q)
    {
        int maxDepth = ToInt(Get(q, "depth", "3"), 3);
        int limit = ToInt(Get(q, "limit", "300"), 300);
        if (limit <= 0) limit = 300;

        StringBuilder sb = new StringBuilder("[");
        int n = 0;
        GameObject[] roots = SceneManager.GetActiveScene().GetRootGameObjects();
        for (int i = 0; i < roots.Length && n < limit; i++)
            Walk(roots[i].transform, "", 0, maxDepth, limit, sb, ref n);
        sb.Append("]");

        return "{\"scene\":" + Q(SceneManager.GetActiveScene().path) + ",\"roots\":" +
               roots.Length.ToString(CultureInfo.InvariantCulture) + ",\"count\":" +
               n.ToString(CultureInfo.InvariantCulture) + ",\"objects\":" + sb + "}";
    }

    static void Walk(Transform t, string parentPath, int depth, int maxDepth, int limit,
                     StringBuilder sb, ref int n)
    {
        if (n >= limit) return;

        string path = parentPath.Length == 0 ? t.name : parentPath + "/" + t.name;
        if (n > 0) sb.Append(',');

        sb.Append("{\"path\":").Append(Q(path));
        sb.Append(",\"depth\":").Append(depth.ToString(CultureInfo.InvariantCulture));
        sb.Append(",\"active\":").Append(B(t.gameObject.activeSelf));
        sb.Append(",\"components\":[");
        Component[] comps = t.GetComponents<Component>();
        bool first = true;
        for (int i = 0; i < comps.Length; i++)
        {
            string name = comps[i] == null ? "MissingScript" : comps[i].GetType().Name;
            if (!first) sb.Append(',');
            sb.Append(Q(name));
            first = false;
        }
        sb.Append("]}");
        n++;

        if (depth + 1 > maxDepth) return;
        for (int i = 0; i < t.childCount && n < limit; i++)
            Walk(t.GetChild(i), path, depth + 1, maxDepth, limit, sb, ref n);
    }

    static string InvokeData(Dictionary<string, List<string>> q)
    {
        string typeName = Get(q, "type", "");
        string methodName = Get(q, "method", "");
        List<string> args;
        if (!q.TryGetValue("a", out args) || args == null) args = new List<string>();

        Type type = FindType(typeName);
        if (type == null) throw new InvalidOperationException("找不到类型: " + typeName);

        MethodInfo target = null;
        foreach (MethodInfo m in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic |
                                                 BindingFlags.Static | BindingFlags.FlattenHierarchy))
        {
            if (m.Name != methodName) continue;
            if (m.GetParameters().Length != args.Count) continue;
            target = m;
            break;
        }
        if (target == null)
            throw new MissingMethodException("找不到静态方法 " + typeName + "." + methodName +
                                             " (参数个数 " + args.Count + ")");

        ParameterInfo[] ps = target.GetParameters();
        object[] values = new object[ps.Length];
        for (int i = 0; i < ps.Length; i++) values[i] = ConvertArg(args[i], ps[i].ParameterType);

        object result = target.Invoke(null, values);
        return "{\"type\":" + Q(type.FullName) + ",\"method\":" + Q(target.Name) +
               ",\"result\":" + JsonValue(result) + "}";
    }

    static Type FindType(string name)
    {
        if (string.IsNullOrEmpty(name)) return null;

        Type direct = Type.GetType(name);
        if (direct != null) return direct;

        Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
        for (int i = 0; i < assemblies.Length; i++)
        {
            Type t;
            try { t = assemblies[i].GetType(name); }
            catch { continue; }
            if (t != null) return t;
        }

        for (int i = 0; i < assemblies.Length; i++)
        {
            Type[] types;
            try { types = assemblies[i].GetTypes(); }
            catch { continue; }
            for (int j = 0; j < types.Length; j++)
            {
                if (types[j].Name == name || types[j].FullName == name) return types[j];
            }
        }
        return null;
    }

    static object ConvertArg(string raw, Type target)
    {
        if (target == typeof(string)) return raw;
        if (string.IsNullOrEmpty(raw)) return target.IsValueType ? Activator.CreateInstance(target) : null;

        if (target == typeof(bool))
            return raw == "1" || string.Equals(raw, "true", StringComparison.OrdinalIgnoreCase);
        if (target == typeof(int)) return int.Parse(raw, CultureInfo.InvariantCulture);
        if (target == typeof(float)) return float.Parse(raw, CultureInfo.InvariantCulture);
        if (target == typeof(double)) return double.Parse(raw, CultureInfo.InvariantCulture);
        if (target == typeof(long)) return long.Parse(raw, CultureInfo.InvariantCulture);
        if (target.IsEnum) return Enum.Parse(target, raw, true);
        if (typeof(UnityEngine.Object).IsAssignableFrom(target))
            return AssetDatabase.LoadAssetAtPath(raw, target);
        return Convert.ChangeType(raw, target, CultureInfo.InvariantCulture);
    }

    static string ScreenshotData()
    {
        if (!EditorApplication.isPlaying)
            throw new InvalidOperationException(
                "编辑模式无法截图（URP 下不能手动 Render 相机），请在 Play 模式调用");

        Texture2D tex = ScreenCapture.CaptureScreenshotAsTexture();
        if (tex == null) throw new InvalidOperationException("ScreenCapture 返回空");

        int width = tex.width;
        int height = tex.height;
        byte[] png = tex.EncodeToPNG();
        UnityEngine.Object.DestroyImmediate(tex);

        string dir = Path.Combine(ProjectRoot, "Temp/mcp-shots");
        Directory.CreateDirectory(dir);
        string file = Path.Combine(dir, "shot-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff") + ".png");
        File.WriteAllBytes(file, png);

        return "{\"path\":" + Q(file) + ",\"width\":" + width.ToString(CultureInfo.InvariantCulture) +
               ",\"height\":" + height.ToString(CultureInfo.InvariantCulture) + "}";
    }

    // ---------------------------------------------------------------- console log

    static void OnLogMessage(string condition, string stackTrace, LogType type)
    {
        try
        {
            int seq = Interlocked.Increment(ref _seq);
            lock (LogLock)
            {
                AppendLogLine("{\"seq\":" + seq.ToString(CultureInfo.InvariantCulture) +
                              ",\"type\":" + Q(type.ToString()) +
                              ",\"time\":" + Q(DateTime.Now.ToString("HH:mm:ss.fff")) +
                              ",\"msg\":" + Q(condition) +
                              ",\"stack\":" + Q(Truncate(stackTrace, 1500)) + "}");
            }

            SessionState.SetInt(SeqKey, seq);
        }
        catch
        {
            // never let logging break the editor
        }
    }

    // 每次追加都重新打开文件并定位到末尾：跨域重载时旧的句柄不会覆写新写入的内容。
    static void AppendLogLine(string line)
    {
        Directory.CreateDirectory(LogDir);
        if (File.Exists(LogFile) && new FileInfo(LogFile).Length > MaxLogBytes)
        {
            string backup = LogFile + ".old";
            if (File.Exists(backup)) File.Delete(backup);
            File.Move(LogFile, backup);
        }

        using (var fs = new FileStream(LogFile, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
        using (var writer = new StreamWriter(fs, new UTF8Encoding(false)))
        {
            writer.WriteLine(line);
        }
    }

    static string ConsoleData(Dictionary<string, List<string>> q)
    {
        int since = ToInt(Get(q, "since", "0"), 0);
        int limit = ToInt(Get(q, "limit", "50"), 50);
        string level = Get(q, "level", "all").ToLowerInvariant();
        if (limit <= 0) limit = 50;

        var picked = new List<string>();
        if (File.Exists(LogFile))
        {
            foreach (string line in ReadLinesShared(LogFile))
            {
                if (line.Length == 0) continue;
                if (line[0] != '{' || line[line.Length - 1] != '}')
                {
                    // 跳过早前版本写坏的半行，避免污染 JSON 响应
                    continue;
                }
                if (ExtractInt(line, "\"seq\":") <= since) continue;
                if (!LevelMatches(line, level)) continue;
                picked.Add(line);
                if (picked.Count > limit * 4) picked.RemoveRange(0, picked.Count - limit);
            }
        }
        if (picked.Count > limit) picked.RemoveRange(0, picked.Count - limit);

        StringBuilder sb = new StringBuilder("[");
        for (int i = 0; i < picked.Count; i++)
        {
            if (i > 0) sb.Append(',');
            sb.Append(picked[i]);
        }
        sb.Append(']');

        return "{\"since\":" + since.ToString(CultureInfo.InvariantCulture) +
               ",\"level\":" + Q(level) +
               ",\"count\":" + picked.Count.ToString(CultureInfo.InvariantCulture) +
               ",\"logSeq\":" + _seq.ToString(CultureInfo.InvariantCulture) +
               ",\"entries\":" + sb + "}";
    }

    static bool LevelMatches(string line, string level)
    {
        if (level == "all" || level.Length == 0) return true;
        if (level == "error")
            return line.IndexOf("\"type\":\"Error\"", StringComparison.Ordinal) >= 0 ||
                   line.IndexOf("\"type\":\"Exception\"", StringComparison.Ordinal) >= 0 ||
                   line.IndexOf("\"type\":\"Assert\"", StringComparison.Ordinal) >= 0;
        if (level == "warning")
            return line.IndexOf("\"type\":\"Warning\"", StringComparison.Ordinal) >= 0;
        if (level == "log")
            return line.IndexOf("\"type\":\"Error\"", StringComparison.Ordinal) < 0 &&
                   line.IndexOf("\"type\":\"Warning\"", StringComparison.Ordinal) < 0 &&
                   line.IndexOf("\"type\":\"Exception\"", StringComparison.Ordinal) < 0 &&
                   line.IndexOf("\"type\":\"Assert\"", StringComparison.Ordinal) < 0;
        return true;
    }

    static string ClearLog()
    {
        lock (LogLock)
        {
            try
            {
                if (File.Exists(LogFile)) File.Delete(LogFile);
            }
            catch { }
        }
        return "{\"cleared\":true,\"logSeq\":" + _seq.ToString(CultureInfo.InvariantCulture) + "}";
    }

    static int MaxSeqInLogFile()
    {
        try
        {
            if (!File.Exists(LogFile)) return 0;

            int max = 0;
            foreach (string line in ReadLinesShared(LogFile))
            {
                if (line.Length == 0 || line[0] != '{') continue;
                int seq = ExtractInt(line, "\"seq\":");
                if (seq > max) max = seq;
            }
            return max;
        }
        catch
        {
            return 0;
        }
    }

    static IEnumerable<string> ReadLinesShared(string path)
    {
        var lines = new List<string>();
        try
        {
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var reader = new StreamReader(fs, new UTF8Encoding(false)))
            {
                string line;
                while ((line = reader.ReadLine()) != null) lines.Add(line);
            }
        }
        catch { }
        return lines;
    }

    static int ExtractInt(string line, string key)
    {
        int at = line.IndexOf(key, StringComparison.Ordinal);
        if (at < 0) return 0;
        at += key.Length;
        int end = at;
        while (end < line.Length && (char.IsDigit(line[end]) || line[end] == '-')) end++;
        int value;
        return int.TryParse(line.Substring(at, end - at), NumberStyles.Integer,
            CultureInfo.InvariantCulture, out value) ? value : 0;
    }

    // ---------------------------------------------------------------- helpers

    static Dictionary<string, List<string>> ParseQuery(string line)
    {
        var dict = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        string[] pairs = line.Trim().Split('&');
        for (int i = 0; i < pairs.Length; i++)
        {
            string pair = pairs[i];
            if (pair.Length == 0) continue;

            int eq = pair.IndexOf('=');
            string key = eq < 0 ? pair : pair.Substring(0, eq);
            string value = eq < 0 ? "" : pair.Substring(eq + 1);
            key = Uri.UnescapeDataString(key);
            value = Uri.UnescapeDataString(value);

            List<string> list;
            if (!dict.TryGetValue(key, out list))
            {
                list = new List<string>();
                dict[key] = list;
            }
            list.Add(value);
        }
        return dict;
    }

    static string Get(Dictionary<string, List<string>> q, string key, string fallback)
    {
        List<string> list;
        if (q.TryGetValue(key, out list) && list.Count > 0) return list[0];
        return fallback;
    }

    static int ToInt(string raw, int fallback)
    {
        int v;
        return int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out v) ? v : fallback;
    }

    static bool ToBool(string raw)
    {
        return raw == "1" || string.Equals(raw, "true", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(raw, "yes", StringComparison.OrdinalIgnoreCase);
    }

    static string B(bool value)
    {
        return value ? "true" : "false";
    }

    static string Truncate(string s, int max)
    {
        if (string.IsNullOrEmpty(s)) return "";
        return s.Length <= max ? s : s.Substring(0, max) + "…";
    }

    static string Q(string s)
    {
        if (s == null) return "null";
        var sb = new StringBuilder(s.Length + 16);
        sb.Append('"');
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            switch (c)
            {
                case '"': sb.Append("\\\""); break;
                case '\\': sb.Append("\\\\"); break;
                case '\n': sb.Append("\\n"); break;
                case '\r': sb.Append("\\r"); break;
                case '\t': sb.Append("\\t"); break;
                case '\b': sb.Append("\\b"); break;
                case '\f': sb.Append("\\f"); break;
                default:
                    if (c < ' ') sb.Append("\\u").Append(((int)c).ToString("x4"));
                    else sb.Append(c);
                    break;
            }
        }
        sb.Append('"');
        return sb.ToString();
    }

    static string JsonValue(object value)
    {
        if (value == null) return "null";
        if (value is bool) return B((bool)value);
        if (value is string) return Q((string)value);
        if (value is float) return ((float)value).ToString("R", CultureInfo.InvariantCulture);
        if (value is double) return ((double)value).ToString("R", CultureInfo.InvariantCulture);
        if (value is UnityEngine.Object) return Q(((UnityEngine.Object)value).name);
        if (value is IConvertible) return Convert.ToString(value, CultureInfo.InvariantCulture);
        return Q(value.ToString());
    }

    static string Ok(string dataJson)
    {
        return "{\"ok\":true,\"data\":" + (dataJson ?? "null") + "}";
    }

    static string Error(string message)
    {
        return "{\"ok\":false,\"error\":" + Q(message) + "}";
    }
}
#endif
