using System;
using System.Collections;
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
    private GameLevelsList levels;
    private DemoBuildSettings demo;
    private bool loading;
    private bool twoLevelMenu;

    public static void ShowTwoLevelMenu()
    {
        var flow = EnsureCoordinator();
        flow.twoLevelMenu = true;
        Time.timeScale = 1f;
        flow.EnsureInput();
        Debug.Log("[PinWorld Entry] Two-level selector ready: Room / Foxy. No third-level entry.");
    }

    public static void SelectTwoLevel(int index)
    {
        if (index != 0 && index != 1) throw new ArgumentOutOfRangeException(nameof(index));
        var flow = EnsureCoordinator();
        if (flow.loading) return;
        flow.twoLevelMenu = false;
        flow.StartCoroutine(flow.LoadPlayableRoutine(index == 0 ? FallbackLevel : SecondLevelPath));
    }

    private void OnGUI()
    {
        if (!twoLevelMenu || loading) return;
        float width = Mathf.Min(480f, Screen.width - 32f);
        var rect = new Rect((Screen.width - width) * 0.5f, Mathf.Max(16f, (Screen.height - 240f) * 0.5f), width, 240f);
        GUI.Box(rect, "PinWorld - Two Levels");
        if (GUI.Button(new Rect(rect.x + 24, rect.y + 50, width - 48, 64), "1 - Room")) SelectTwoLevel(0);
        if (GUI.Button(new Rect(rect.x + 24, rect.y + 134, width - 48, 64), "2 - Foxy")) SelectTwoLevel(1);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState() { instance = null; pending = null; pendingPath = null; }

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
    private void OnDisable() { SceneManager.sceneLoaded -= OnSceneLoaded; }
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
        // UnityCommon.dll's getter is an IL2CPP dummy; preserve its serialized field contract.
        if (scene == null) throw new InvalidOperationException("Missing serialized SceneField.");
        var field = typeof(SceneField).GetField("_scenePath", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        var path = field == null ? null : field.GetValue(scene) as string;
        if (string.IsNullOrEmpty(path) || !Application.CanStreamedLevelBeLoaded(path))
            throw new InvalidOperationException("Scene unavailable in build settings: " + path);
        return path;
    }

    public static void Load(SceneField scene) { SceneManager.LoadScene(ScenePath(scene)); }

    // Starts loading a Single scene in the background while a transition animation still covers the screen.
    // Only one held-back activation may exist: Unity queues every later async load behind it.
    public static void Preload(string path)
    {
        if (pending != null)
        {
            if (pendingPath != path) Debug.LogWarning("[PinWorld Timing] Preload skipped: " + path + "; slot held by " + pendingPath);
            return;
        }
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

    public static string FirstLevelPath()
    {
        var flow = EnsureCoordinator();
        try
        {
            return ScenePath(flow.levels.m_roomLevelInfo.m_levelInfo.m_scene);
        }
        catch (Exception error)
        {
            Debug.LogWarning("[PinWorld Entry] Invalid first-level config, using confirmed BuildSettings fallback " + FallbackLevel + ": " + error.Message);
            return FallbackLevel;
        }
    }

    private string HudPath()
    {
        try
        {
            return ScenePath(levels.m_hudScene);
        }
        catch (Exception error)
        {
            Debug.LogWarning("[PinWorld Entry] Invalid HUD config, using confirmed BuildSettings fallback " + FallbackHud + ": " + error.Message);
            return FallbackHud;
        }
    }

    private string MenuPath()
    {
        if (levels == null) return FallbackMenu;
        var boot = levels.GetBootLevel(demo != null && demo.m_isDemoBuild);
        if (boot == null || boot.m_levelInfo == null) throw new InvalidOperationException("Boot level not configured.");
        return ScenePath(boot.m_levelInfo.m_scene);
    }

    public static void OpenMenu()
    {
        var flow = EnsureCoordinator();
        if (!flow.loading) SceneManager.LoadScene("Assets/scenes/BootScene.unity");
    }

    private IEnumerator OpenMenuRoutine()
    {
        loading = true;
        double started = Time.realtimeSinceStartupAsDouble;
        LogElapsed("Brightness Continue -> menu", started);
        try
        {
            var path = MenuPath();
            Time.timeScale = 1f;
            // Render immediate click feedback before starting a cold load if brightness did not preload it.
            yield return null;
            Preload(path);
            yield return PinWorldFader.To(Color.black, 1f, 0.4f);
            LogElapsed("Menu cover complete", started);
            yield return LoadSingle(path);
            double initializeStarted = Time.realtimeSinceStartupAsDouble;
            var menu = FindObjectOfType<UI.HUD.MainMenuView>(true);
            if (menu == null) throw new InvalidOperationException("Boot scene has no serialized MainMenuView.");
            menu.ActivateScreen();
            PinWorldMainMenu.Attach(menu.gameObject.scene);
            yield return null; // PinWorldMainMenu.Start places the camera and builds the backdrop
            Debug.Log("[PinWorld Entry] Main menu ready (reconstructed flow).");
            LogElapsed("Menu initialization", initializeStarted);
            LogElapsed("Brightness Continue -> menu ready", started);
            yield return PinWorldFader.FadeOut(0.6f);
            LogElapsed("Brightness Continue -> menu visible", started);
        }
        finally { loading = false; }
    }

    // Main menu "继续" after the chest-open transition: map -> chapter card -> first level.
    public static void ContinueFromMenu() { PinWorldMapFlow.Begin(); }

    // Chapter card is still covering the screen; load the room behind it, then dissolve into the intro fly-in.
    public static void EnterFirstLevel(PinWorldMapFlow card)
    {
        var flow = EnsureCoordinator();
        if (!flow.loading) flow.StartCoroutine(flow.EnterFirstLevelRoutine(card));
    }

    private IEnumerator EnterFirstLevelRoutine(PinWorldMapFlow card)
    {
        yield return LoadNewGameRoutine();
        float wait = 0f;
        while (!PinWorldLevelPlayable.IsReady && wait < 10f) { wait += Time.unscaledDeltaTime; yield return null; }
        yield return null; // first rendered frame of the room absorbs the shader/upload spike behind the card
        PinWorldLevelPlayable.PrimeIntro();
        PinWorldLevelPlayable.PlayIntro(3.0f);
        if (card != null) yield return card.DissolveCard(1.2f);
    }

    public static void NewGame()
    {
        var flow = EnsureCoordinator();
        Debug.Log("[PinWorld Entry] NewGame invoked. Coordinator=" + flow.name + " configured=" + (flow.levels != null) + " loading=" + flow.loading);
        if (!flow.loading) flow.StartCoroutine(flow.LoadNewGameRoutine());
    }

    public const string SecondLevelPath = "Assets/scenes/Levels/Level2_Foxy.unity";

    public static bool IsLevelCompleted(string sceneName)
    {
        return PlayerPrefs.GetInt("PinWorld.Completed." + sceneName, 0) == 1;
    }

    public static bool IsSecondLevelUnlocked { get { return IsLevelCompleted("Level1_Room"); } }

    public static void MarkLevelCompleted(string sceneName)
    {
        PlayerPrefs.SetInt("PinWorld.Completed." + sceneName, 1);
        PlayerPrefs.Save();
    }

    public static void EnterSecondLevel()
    {
        if (!IsSecondLevelUnlocked) return;
        var flow = EnsureCoordinator();
        if (!flow.loading) flow.StartCoroutine(flow.LoadPlayableRoutine(SecondLevelPath));
    }

    private IEnumerator LoadNewGameRoutine()
    {
        yield return LoadPlayableRoutine(FirstLevelPath());
    }

    private IEnumerator LoadPlayableRoutine(string path)
    {
        loading = true;
        Time.timeScale = 1f;
        Debug.Log("[PinWorld Entry] Loading playable: " + path);
        var hud = HudPath();
        try
        {
            yield return LoadSingle(path);
            var scene = SceneManager.GetSceneByPath(path);
            if (!scene.IsValid() || !scene.isLoaded) throw new InvalidOperationException("Loaded scene is invalid: " + path);
            SceneManager.SetActiveScene(scene);
            if (!SceneManager.GetSceneByPath(hud).isLoaded)
                yield return SceneManager.LoadSceneAsync(hud, LoadSceneMode.Additive);
            var hudScene = SceneManager.GetSceneByPath(hud);
            if (hudScene.IsValid() && hudScene.isLoaded) Debug.Log("[PinWorld Entry] HUD loaded additive: " + hud);
            SceneManager.SetActiveScene(scene);
            Debug.Log("[PinWorld Entry] First level + HUD loaded. Active scene: " + SceneManager.GetActiveScene().name);
            PinWorldLevelPlayable.Attach(scene);
            if (PinWorldFader.Alpha > 0f) StartCoroutine(PinWorldFader.FadeOut(0.8f));
        }
        finally
        {
            loading = false;
        }
    }

    public static void LoadLevel(GameLevelInfo level)
    {
        RequireInstance();
        if (!instance.loading) instance.StartCoroutine(instance.LoadLevelRoutine(level));
    }

    private IEnumerator LoadLevelRoutine(GameLevelInfo level)
    {
        if (level == null || level.m_levelInfo == null) throw new InvalidOperationException("First level not configured.");
        var path = ScenePath(level.m_levelInfo.m_scene);
        var hud = ScenePath(levels.m_hudScene);
        loading = true;
        Time.timeScale = 1f;
        yield return SceneManager.LoadSceneAsync(path, LoadSceneMode.Single);
        var scene = SceneManager.GetSceneByPath(path);
        SceneManager.SetActiveScene(scene);
        if (!SceneManager.GetSceneByPath(hud).isLoaded)
            yield return SceneManager.LoadSceneAsync(hud, LoadSceneMode.Additive);
        SceneManager.SetActiveScene(scene);
        loading = false;
        Debug.Log("[PinWorld Entry] First level + HUD loaded. Gameplay reconstruction is separate; no save files erased.");
    }

    private static PinWorldEntryFlow EnsureCoordinator()
    {
        if (instance == null)
        {
            instance = new GameObject("PinWorld Entry Flow (reconstructed)").AddComponent<PinWorldEntryFlow>();
        }
        if (instance.levels == null)
        {
            // Continue can enter Chest directly without BootSceneInitializer. NewGameRoutine
            // has confirmed BuildSettings paths and can load Level1/HUD without level data.
            Debug.LogWarning("[PinWorld Entry] Coordinator has no GameLevelsList; using confirmed first-level/HUD fallback.");
        }
        return instance;
    }

    private static void RequireInstance()
    {
        if (instance == null || instance.levels == null)
            throw new InvalidOperationException("Start from LogoScreen/BootScene to initialize entry data.");
    }
}
