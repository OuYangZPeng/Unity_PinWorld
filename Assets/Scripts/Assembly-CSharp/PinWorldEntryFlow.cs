using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Configs;
using Gameplay.Scenes;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

// Minimal reconstructed entry flow. Does not replace Zenject or the game's progress system.
public sealed class PinWorldEntryFlow : MonoBehaviour
{
    private static PinWorldEntryFlow instance;
    private static AsyncOperation pending;
    private static string pendingPath;
    private static double pendingStarted;
    private const string FallbackLevel = "Assets/scenes/Levels/Level1_Room.unity";
    private const string FallbackHud = "Assets/scenes/HUD.unity";
    private const string FallbackMenu = "Assets/scenes/Chest.unity";
    private const string FallbackMap = PinWorldMapLayout.ScenePath;
    private const string DefaultTransition = "Assets/scenes/TransitionDefault.unity";
    private static readonly Color MapCover = new Color32(251, 235, 193, 255);
    private static readonly FieldInfo ScenePathField = typeof(SceneField).GetField("_scenePath", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    private GameLevelsList levels;
    private DemoBuildSettings demo;
    private bool loading;

    public static bool IsLoading => instance != null && instance.loading;

#if UNITY_EDITOR
    private static HashSet<string> isolatedProgress;
    private static string isolatedProbeUnlock;

    public static void SetIsolatedProbeUnlock(string sceneName)
    {
        if (isolatedProgress == null) throw new InvalidOperationException("Probe unlock requires isolated progress.");
        isolatedProbeUnlock = sceneName;
    }

    public static void BeginIsolatedProgress()
    {
        if (!Application.isBatchMode || !Application.isPlaying)
            throw new InvalidOperationException("Isolated progress requires batch-mode Play Mode.");
        isolatedProgress = new HashSet<string>(StringComparer.Ordinal);
        isolatedProbeUnlock = null;
    }

    private static bool IsProbeUnlocked(string path) => isolatedProgress != null &&
        isolatedProbeUnlock == Path.GetFileNameWithoutExtension(path);
#endif

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        instance = null;
        pending = null;
        pendingPath = null;
#if UNITY_EDITOR
        isolatedProgress = null;
        isolatedProbeUnlock = null;
#endif
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        Debug.Log("[PinWorld Entry] Coordinator ready: " + GetType().Assembly.FullName);
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    private void OnEnable() { SceneManager.sceneLoaded += OnSceneLoaded; }
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
#if UNITY_EDITOR
        if (instance == this) PinWorldSceneReadAhead.Stop();
#endif
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) { EnsureInput(); }

    private void EnsureInput()
    {
        // Project uses legacy input (activeInputHandler=0), not the Input System package.
        var systems = FindObjectsOfType<EventSystem>();
        var own = GetComponent<EventSystem>();
        if (systems.Length == 0)
        {
            own = gameObject.AddComponent<EventSystem>();
            gameObject.AddComponent<StandaloneInputModule>();
        }
        else if (own != null && systems.Length > 1)
        {
            // Prefer the persistent entry system; scene-local copies must not process a second click.
            foreach (var system in systems)
                if (system != own) system.gameObject.SetActive(false);
        }
        if (own != null) EventSystem.current = own;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public static void Configure(ProjectConfig config, DemoBuildSettings settings)
    {
        if (config == null || config.m_levels == null)
            throw new InvalidOperationException("Entry flow requires serialized ProjectConfig/GameLevelsList.");
        if (instance == null)
        {
            instance = new GameObject("PinWorld Entry Flow (reconstructed)").AddComponent<PinWorldEntryFlow>();
        }
        instance.levels = config.m_levels;
        instance.demo = settings;
        instance.EnsureInput();
    }

    public static string ScenePath(SceneField scene)
    {
        if (TryScenePath(scene, out var path)) return path;
        throw new InvalidOperationException("Scene unavailable in build settings: " + path);
    }

    internal static bool TryScenePath(SceneField scene, out string path)
    {
        // UnityCommon.dll's getter is an IL2CPP dummy; preserve its serialized field contract.
        path = scene == null ? null : ScenePathField?.GetValue(scene) as string;
        return !string.IsNullOrEmpty(path) && Application.CanStreamedLevelBeLoaded(path);
    }

    public static void Load(SceneField scene) { SceneManager.LoadSceneAsync(ScenePath(scene)); }

    // Starts loading a Single scene in the background while a transition animation still covers the screen.
    // Only one held-back activation may exist: Unity queues every later async load behind it.
    public static void Preload(string path)
    {
        if (pending != null)
        {
            if (pendingPath != path) Debug.LogWarning("[PinWorld Timing] Preload skipped: " + path + "; slot held by " + pendingPath);
            return;
        }
#if UNITY_EDITOR
        PinWorldSceneReadAhead.Stop();
#endif
        pendingStarted = Time.realtimeSinceStartupAsDouble;
        pending = SceneManager.LoadSceneAsync(path, LoadSceneMode.Single);
        if (pending == null) throw new InvalidOperationException("LoadSceneAsync returned null for " + path);
        pending.allowSceneActivation = false;
        pendingPath = path;
        LogElapsed("Preload started " + path, pendingStarted);
        EnsureCoordinator().StartCoroutine(TracePreload(pending, path, pendingStarted));
    }

    private static IEnumerator TracePreload(AsyncOperation op, string path, double started)
    {
        while (!op.isDone && op.progress < 0.9f) yield return null;
        LogElapsed("Preload ready for activation " + path, started);
    }

    public static void LogElapsed(string phase, double started)
    {
        Debug.Log("[PinWorld Timing] " + phase + " elapsed=" + (Time.realtimeSinceStartupAsDouble - started).ToString("F3") + "s frame=" + Time.frameCount);
    }

    public static void PreloadMenu() { Preload(EnsureCoordinator().MenuPath()); }

    // Activates a preloaded scene (or loads it now), then yields one more frame so the new scene's Awake/Start
    // spike lands before any fade resumes. Keep the slot owned until activation completes.
    public static IEnumerator LoadSingle(string path)
    {
        double started = Time.realtimeSinceStartupAsDouble;
        var op = pending;
        if (op != null && pendingPath != path)
        {
            LogElapsed("Draining pending " + pendingPath + " before " + path, started);
            op.allowSceneActivation = true;
            yield return op;
            pending = null;
            pendingPath = null;
            op = null;
        }
        if (op == null)
        {
            Preload(path);
            op = pending;
        }
        double loadStarted = pendingStarted;
        LogElapsed("Activation requested " + path + " progress=" + op.progress.ToString("F2"), loadStarted);
        PinWorldFader.Loading(true, op.progress / 0.9f);
        try
        {
            op.allowSceneActivation = true;
            while (!op.isDone)
            {
                PinWorldFader.Loading(true, op.progress / 0.9f);
                yield return null;
            }
            if (pending == op) { pending = null; pendingPath = null; }
            LogElapsed("Scene activated " + path, loadStarted);
            yield return null;
            LogElapsed("Scene first Start/frame " + path, started);
        }
        finally { PinWorldFader.Loading(false); }
    }

    internal static IEnumerable<GameLevelInfo> CampaignLevels()
    {
        if (instance == null || instance.levels == null || instance.levels.m_levels == null) yield break;
        var flow = instance;
        var configured = flow.levels.m_levels;
        var settings = flow.demo != null ? flow.demo.m_settings : null;
        int limit = configured.Length;
        if (flow.demo != null && flow.demo.m_isDemoBuild && settings != null && settings.m_availableLevelsCount > 0)
            limit = Mathf.Min(limit, settings.m_availableLevelsCount);
        for (int i = 0; i < limit; i++)
        {
            var level = configured[i];
            if (level == flow.levels.m_bootLevelInfo || level == flow.levels.m_bootLevelDemoInfo) continue;
            if (level == flow.levels.m_roomLevelInfo && settings != null && settings.m_disableAndSkipRoomLevel) continue;
            if (TryLevelPath(level, out _)) yield return level;
        }
    }

    internal static bool TryLevelPath(GameLevelInfo level, out string path)
    {
        return TryScenePath(level != null && level.m_levelInfo != null ? level.m_levelInfo.m_scene : null, out path);
    }

    internal static bool TryChapterPath(GameLevelInfo level, out string path)
    {
        return TryScenePath(level.m_transitionScene, out path) && path != DefaultTransition;
    }

    internal static bool IsRoom(GameLevelInfo level) => instance != null && instance.levels != null && level == instance.levels.m_roomLevelInfo;
    internal static bool IsLakeNight(GameLevelInfo level) => instance != null && instance.levels != null && level == instance.levels.m_lakeNightLevelInfo;
    internal static GameLevelInfo LakeDay => instance != null && instance.levels != null ? instance.levels.m_lakeLevelInfo : null;
    internal static GameLevelInfo Ending => instance != null && instance.levels != null ? instance.levels.m_lastSceneLevelInfo : null;

    public static bool IsLevelCompleted(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return false;
#if UNITY_EDITOR
        if (isolatedProgress != null) return isolatedProgress.Contains(sceneName);
#endif
        return PlayerPrefs.GetInt("PinWorld.Completed." + sceneName, 0) == 1;
    }

    public static void MarkLevelCompleted(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return;
#if UNITY_EDITOR
        if (isolatedProgress != null)
        {
            isolatedProgress.Add(sceneName);
            return;
        }
#endif
        PlayerPrefs.SetInt("PinWorld.Completed." + sceneName, 1);
        PlayerPrefs.Save();
    }

    public static bool IsLevelUnlocked(GameLevelInfo target)
    {
        bool precedingComplete = true;
        foreach (var level in CampaignLevels())
        {
            TryLevelPath(level, out var path);
            bool completed = IsLevelCompleted(Path.GetFileNameWithoutExtension(path));
#if UNITY_EDITOR
            if (level == target)
            {
                if (IsProbeUnlocked(path)) return true;
                if (target == LakeDay && TryLevelPath(instance.levels.m_lakeNightLevelInfo, out var nightPath) && IsProbeUnlocked(nightPath)) return true;
                if (target == Ending && TryEndingStarsPath(out var starsPath) && IsProbeUnlocked(starsPath)) return true;
            }
#endif
            if (level == target) return precedingComplete || completed;
            precedingComplete &= completed;
        }
        return false;
    }

    public static string FirstLevelPath()
    {
        foreach (var level in CampaignLevels())
            if (TryLevelPath(level, out var path)) return path;
        return FallbackLevel;
    }

    private string HudPath()
    {
        return TryScenePath(levels != null ? levels.m_hudScene : null, out var path) ? path : FallbackHud;
    }

    private string MenuPath()
    {
        var boot = levels != null ? levels.GetBootLevel(demo != null && demo.m_isDemoBuild) : null;
        return TryLevelPath(boot, out var path) ? path : FallbackMenu;
    }

    internal static string MapPath()
    {
        var config = instance != null ? instance.levels : null;
        return TryScenePath(config != null ? config.m_mapMenuScene : null, out var path) ? path : FallbackMap;
    }

    private bool Navigate(IEnumerator routine)
    {
        if (loading) return false;
        loading = true;
        Time.timeScale = 1f;
        StartCoroutine(NavigationRoutine(routine));
        return true;
    }

    private IEnumerator NavigationRoutine(IEnumerator routine)
    {
        try { yield return routine; }
        finally { loading = false; }
    }

    public static void OpenMenu()
    {
        var flow = EnsureCoordinator();
        flow.Navigate(flow.OpenMenuRoutine());
    }

    private IEnumerator OpenMenuRoutine()
    {
        string path = MenuPath();
        yield return null;
        Preload(path);
        yield return PinWorldFader.To(Color.black, 1f, 0.4f);
        PinWorldMapFlow.Hide();
        yield return LoadSingle(path);
        var scene = SceneManager.GetSceneByPath(path);
        foreach (var root in scene.GetRootGameObjects())
        {
            var menu = root.GetComponentInChildren<UI.HUD.MainMenuView>(true);
            if (menu == null) continue;
            menu.ActivateScreen();
            break;
        }
        PinWorldMainMenu.Attach(scene);
        yield return null;
        yield return PinWorldFader.FadeOut(0.6f);
    }

    public static void ContinueFromMenu() { ReturnToMap(); }

    public static bool ReturnToMap()
    {
        var flow = EnsureCoordinator();
        return flow.Navigate(flow.OpenMapRoutine());
    }

    private IEnumerator OpenMapRoutine()
    {
        string path = MapPath();
        Preload(path);
        if (PinWorldFader.Alpha < 0.99f) yield return PinWorldFader.To(MapCover, 1f, 0.35f);
        yield return LoadSingle(path);
        PinWorldMapFlow.Show(SceneManager.GetSceneByPath(path));
        yield return null;
        yield return PinWorldFader.FadeOut(0.4f);
#if UNITY_EDITOR
        PinWorldSceneReadAhead.StartNext();
#endif
    }

    public static void NewGame()
    {
        var flow = EnsureCoordinator();
        flow.Navigate(flow.LoadPlayableRoutine(FirstLevelPath(), MapCover));
    }

    public static void LoadLevel(GameLevelInfo level) { EnterLevel(level); }

    public static bool EnterLevel(GameLevelInfo level)
    {
        return EnterLevel(level, null);
    }

    internal static bool EnterLevel(GameLevelInfo level, PinWorldMapFlow map)
    {
        if (!IsLevelUnlocked(level) || !TryLevelPath(level, out var path)) return false;
        var flow = instance;
        return flow.Navigate(flow.LoadPlayableRoutine(path, level.m_transitionColor, level, map));
    }

    internal static bool EndingStarsUnlocked
    {
        get
        {
            if (!TryEndingStarsPath(out var starsPath)) return false;
#if UNITY_EDITOR
            if (IsProbeUnlocked(starsPath)) return true;
#endif
            return IsLevelUnlocked(Ending) && TryLevelPath(Ending, out var endingPath) && IsLevelCompleted(Path.GetFileNameWithoutExtension(endingPath));
        }
    }

    private static bool TryEndingStarsPath(out string path)
    {
        var info = instance != null && instance.levels != null ? instance.levels.m_endingStarsLevelInfo : null;
        return TryScenePath(info != null ? info.m_scene : null, out path);
    }

    public static bool EnterEndingStars()
    {
        if (!EndingStarsUnlocked || !TryEndingStarsPath(out var path)) return false;
        return instance.Navigate(instance.LoadPlayableRoutine(path, Ending.m_transitionColor));
    }

    public static bool RestartLevel()
    {
        if (instance == null) return false;
        string current = SceneManager.GetActiveScene().path;
        foreach (var level in CampaignLevels())
            if (TryLevelPath(level, out var path) && current == path)
                return instance.Navigate(instance.LoadPlayableRoutine(path, MapCover));
        if (TryEndingStarsPath(out var stars) && current == stars)
            return instance.Navigate(instance.LoadPlayableRoutine(stars, MapCover));
        return false;
    }

    private IEnumerator LoadPlayableRoutine(string path, Color cover, GameLevelInfo level = null, PinWorldMapFlow map = null)
    {
        bool chapter = map != null && TryChapterPath(level, out _);
        if (chapter)
            yield return map.ShowChapter(level, path);
        else
        {
            Preload(path);
            yield return PinWorldFader.To(cover, 1f, 0.5f);
            PinWorldMapFlow.Hide();
        }

        yield return LoadSingle(path);
        var scene = SceneManager.GetSceneByPath(path);
        var hud = HudPath();
        if (!SceneManager.GetSceneByPath(hud).isLoaded)
        {
            var loadHud = SceneManager.LoadSceneAsync(hud, LoadSceneMode.Additive);
            while (!loadHud.isDone)
            {
                PinWorldFader.Loading(true, loadHud.progress / 0.9f);
                yield return null;
            }
            PinWorldFader.Loading(false);
        }
        SceneManager.SetActiveScene(scene);
        PinWorldLevelPlayable.Attach(scene);
        if (PinWorldLevelPlayable.Instance != null)
        {
            double deadline = Time.realtimeSinceStartupAsDouble + 10.0;
            while (!PinWorldLevelPlayable.IsReady && Time.realtimeSinceStartupAsDouble < deadline) yield return null;
        }
        if (chapter) yield return map.DissolveCard(0.65f, IsRoom(level) && PinWorldLevelPlayable.IsReady);
        else yield return PinWorldFader.FadeOut(0.5f);
#if UNITY_EDITOR
        PinWorldSceneReadAhead.StartNext(path);
#endif
    }

    private static PinWorldEntryFlow EnsureCoordinator()
    {
        if (instance == null)
            instance = new GameObject("PinWorld Entry Flow (reconstructed)").AddComponent<PinWorldEntryFlow>();
        return instance;
    }
}
