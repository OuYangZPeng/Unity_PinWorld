using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Playables;

[InitializeOnLoad]
public static class MigrationSmokeTest
{
    private static string Output = Path.GetFullPath("MigrationWork/runtime-results.txt");
    private enum Stage { Chest, Map, Ready, Solve, Complete, Returned, ProbeMap, Cutscene }
    private static Dictionary<UnityEngine.Playables.PlayableDirector, double> cutsceneTimes;
    private static bool resumedChest;
    private static bool remainingRun, probeUnlocked, probeCompleted;
    private static int probeEnd, blockedCount;
    private static string[] probeLevels;
    private static bool campaignRun;
    private static readonly string[] Remaining = {
        "Level4_Attic", "Level5_Ben", "Level6_Fight", "Level7_BackPack", "Level8_Travel", "Level9_Ship",
        "Level10_Lake", "Level10_Lake_Night", "Level11_Toogether", "Level13_LastScene", "Level13_LastScene_Stars"
    };
    private static Stage stage;
    private static int levelIndex;
    private static double started;
    private static double previousFrame, longestFrame, readyWaitStarted;
    private static int sampledFrame;
    private static bool progressIsolated;
    private static readonly string[] Levels = { "Level1_Room", "Level2_Foxy", "Level3_Village" };

    static MigrationSmokeTest()
    {
        if (SessionState.GetBool("PinWorldAnimationProbe", false))
            EditorApplication.playModeStateChanged += RunAnimationBindingsInPlayMode;
        if (!SessionState.GetBool("PinWorldSmoke", false)) return;
        if (SessionState.GetBool("PinWorldSmokeRemaining", false)) Output = RemainingOutput();
        EditorApplication.update += Update;
        Application.logMessageReceived += Log;
    }

    public static void Run()
    {
        StartRun(false);
    }

    public static void RunRemaining()
    {
        StartRun(true);
    }

    private static void StartRun(bool runRemaining)
    {
        if (!Application.isBatchMode) throw new InvalidOperationException("Run this smoke test in batch mode.");
        SessionState.SetBool("PinWorldSmokeRemaining", runRemaining);
        Directory.CreateDirectory(Path.GetDirectoryName(Output));
        if (runRemaining) Output = RemainingOutput();
        File.WriteAllText(Output, "START " + DateTime.UtcNow.ToString("O") + "\n");
        SessionState.SetBool("PinWorldSmoke", true);
        EditorSceneManager.OpenScene("Assets/scenes/BootScene.unity");
        EditorApplication.update -= Update;
        EditorApplication.update += Update;
        Application.logMessageReceived -= Log;
        Application.logMessageReceived += Log;
        EditorApplication.EnterPlaymode();
    }

    public static void RunAnimationBindings()
    {
        const string attic = "Assets/scenes/Levels/Level4_Attic.unity";
        const string room = "Assets/scenes/Levels/Level1_Room.unity";
        try
        {
            int bindingCount = 0;
            AuditReboundTimelines();
            foreach (string path in Directory.GetFiles("Assets/scenes/Levels", "*.unity").OrderBy(path => path))
            {
                if (path.Contains("Cooking")) continue;
                var scene = EditorSceneManager.OpenScene(path);
                var receivers = scene.GetRootGameObjects().SelectMany(root =>
                    root.GetComponentsInChildren<PinWorldAnimationEvents>(true)).ToArray();
                foreach (var receiver in receivers)
                {
                    var events = new SerializedObject(receiver).FindProperty("_eventInfos");
                    for (int e = 0; e < events.arraySize; e++)
                    {
                        var calls = events.GetArrayElementAtIndex(e).FindPropertyRelative("m_action.m_PersistentCalls.m_Calls");
                        for (int c = 0; c < calls.arraySize; c++)
                        {
                            var call = calls.GetArrayElementAtIndex(c);
                            var target = call.FindPropertyRelative("m_Target").objectReferenceValue;
                            var method = call.FindPropertyRelative("m_MethodName").stringValue;
                            Require(target != null && target.GetType().GetMethods().Any(m => m.Name == method),
                                scene.name + " unresolved event: " + receiver.name + "." + method);
                            if (call.FindPropertyRelative("m_Mode").enumValueIndex == 2)
                                Require(call.FindPropertyRelative("m_Arguments.m_ObjectArgument").objectReferenceValue != null,
                                    scene.name + " unresolved object argument: " + receiver.name + "." + method);
                            bindingCount++;
                        }
                    }
                }
            }
            Require(bindingCount > 0, "No repaired bindings imported");
            Debug.Log("[Animation smoke] Resolved persistent calls: " + bindingCount);
            EditorSceneManager.OpenScene(attic);
            EditorApplication.playModeStateChanged += RunAnimationBindingsInPlayMode;
            SessionState.SetBool("PinWorldAnimationProbe", true);
            SessionState.SetString("PinWorldAnimationProbeRoom", room);
            EditorApplication.EnterPlaymode();
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            EditorApplication.Exit(4);
        }
    }

    private static void AuditReboundTimelines()
    {
        int timelineCount = 0;
        foreach (var path in Directory.GetFiles("Assets/MonoBehaviour", "*.playable"))
        {
            var timeline = AssetDatabase.LoadAssetAtPath<UnityEngine.Timeline.TimelineAsset>(path);
            Require(timeline != null && timeline.GetRootTracks().Any(), "Timeline failed to import: " + path);
            foreach (var track in timeline.GetOutputTracks())
            {
                foreach (var clip in track.GetClips())
                    Require(clip.asset != null, "Timeline clip failed to import: " + path + " / " + clip.displayName);
            }
            timelineCount++;
        }
        var dollyClip = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/AnimationClip/Recorded_0.anim");
        Require(dollyClip != null && AnimationUtility.GetCurveBindings(dollyClip).Any(binding =>
            binding.type == typeof(Cinemachine.CinemachineTrackedDolly) && binding.propertyName == "m_PathPosition"),
            "Recorded_0 dolly binding failed to import");
        Debug.Log("[Animation smoke] Imported Timeline assets: " + timelineCount + "; verified dolly path-position binding");
    }

    private static void RunAnimationBindingsInPlayMode(PlayModeStateChange change)
    {
        if (change != PlayModeStateChange.EnteredPlayMode) return;
        EditorApplication.playModeStateChanged -= RunAnimationBindingsInPlayMode;
        try
        {
            var receivers = SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(root =>
                root.GetComponentsInChildren<PinWorldAnimationEvents>(true)).ToArray();
            foreach (var pair in new[] { ("DisabledPanIcon", "DisabledPanIconAnim"), ("TakeIT_Splash", "TakeIT_Splash") })
            {
                var receiver = receivers.First(item => item.name == pair.Item1);
                // Preserve the scene's persistent target while freeing the hierarchy for sampling.
                receiver.transform.SetParent(null, true);
                receiver.gameObject.SetActive(true);
                PlayEventClip(receiver.GetComponent<Animator>(), pair.Item2);
                Require(!receiver.gameObject.activeSelf, pair.Item1 + " did not deactivate");
                Debug.Log("[Animation smoke] " + pair.Item1 + " deactivated by clip");
            }
            var lightReceiver = receivers.First(item => item.name == "LightSwitcher" &&
                item.GetComponent<Animator>() != null);
            var switcher = lightReceiver.GetComponent<Gameplay.Scenes.Attic.AtticLightSwitcher>();
            var state = new SerializedObject(switcher);
            var glow = (GameObject)state.FindProperty("_glowObjects").GetArrayElementAtIndex(0).objectReferenceValue;
            var material = state.FindProperty("_objectMaterialInfos").GetArrayElementAtIndex(0);
            var renderer = (Renderer)material.FindPropertyRelative("m_renderer").objectReferenceValue;
            var on = (Material)material.FindPropertyRelative("m_materialOn").GetArrayElementAtIndex(0).objectReferenceValue;
            var off = renderer.sharedMaterial;
            lightReceiver.transform.SetParent(null, true);
            lightReceiver.gameObject.SetActive(true);
            var animator = lightReceiver.GetComponent<Animator>();
            PlayEventClip(animator, "A_Switcher_on");
            Require(glow.activeSelf && renderer.sharedMaterial == on, "SwitchOn did not apply glow/material");
            PlayEventClip(animator, "A_Switcher_off");
            Require(!glow.activeSelf && renderer.sharedMaterial == off, "SwitchOff did not restore glow/material");
            Debug.Log("[Animation smoke] LightSwitcher clips changed glow and restored original material");

            SceneManager.sceneLoaded += RunDrawerBinding;
            EditorSceneManager.LoadSceneAsyncInPlayMode(SessionState.GetString("PinWorldAnimationProbeRoom", ""),
                new LoadSceneParameters(LoadSceneMode.Single));
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            EditorApplication.Exit(4);
        }
    }

    private static void RunDrawerBinding(Scene room, LoadSceneMode mode)
    {
        if (room.path != SessionState.GetString("PinWorldAnimationProbeRoom", "")) return;
        SceneManager.sceneLoaded -= RunDrawerBinding;
        SessionState.EraseBool("PinWorldAnimationProbe");
        try
        {
            var door = room.GetRootGameObjects().SelectMany(root =>
                root.GetComponentsInChildren<PinWorldAnimationEvents>(true)).First(item => item.name == "Drawer_Anim");
            var events = (Array)typeof(PinWorldAnimationEvents).GetField("_eventInfos",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(door);
            var open = events.Cast<object>().First(info => (string)info.GetType().GetField("m_name").GetValue(info) == "Open");
            var action = (UnityEngine.Events.UnityEvent)open.GetType().GetField("m_action").GetValue(open);
            int calls = 0;
            action.AddListener(() => calls++);
            door.transform.SetParent(null, true);
            door.gameObject.SetActive(true);
            PlayEventClip(door.GetComponent<Animator>(), "Drawer_open");
            Require(calls == 1, "Drawer_open dispatched " + calls + " times");
            Debug.Log("[Animation smoke] Drawer_open dispatched exactly once");
            Debug.Log("[Animation smoke] PASS");
            EditorApplication.Exit(0);
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            EditorApplication.Exit(4);
        }
    }

    private static void PlayEventClip(Animator animator, string name)
    {
        var clip = animator.runtimeAnimatorController.animationClips.First(item => item.name == name);
        animator.enabled = true;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        var graph = UnityEngine.Playables.PlayableGraph.Create("Migration animation smoke");
        try
        {
            graph.SetTimeUpdateMode(UnityEngine.Playables.DirectorUpdateMode.Manual);
            var source = UnityEngine.Animations.AnimationClipPlayable.Create(graph, clip);
            var output = UnityEngine.Animations.AnimationPlayableOutput.Create(graph, "Probe", animator);
            output.SetSourcePlayable(source);
            graph.Play();
            graph.Evaluate(0);
            graph.Evaluate(clip.length + 0.02f);
        }
        finally { graph.Destroy(); }
    }

    public static void AuditShaders()
    {
        var output = new System.Text.StringBuilder();
        foreach (string guid in AssetDatabase.FindAssets("t:Shader"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(path);
            if (shader == null) { output.AppendLine("NULL " + path); continue; }
            foreach (var message in ShaderUtil.GetShaderMessages(shader))
                if (message.severity.ToString() == "Error") output.AppendLine(path + ":" + message.line + " " + message.message);
        }
        File.WriteAllText("MigrationWork/shader-errors.txt", output.ToString());
    }

    private static void Log(string message, string stack, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception || message.StartsWith("[PinWorld"))
            File.AppendAllText(Output, type + " " + message + "\n" + (type == LogType.Exception ? stack + "\n" : ""));
    }

    private static void Update()
    {
        if (!EditorApplication.isPlaying) return;
        try
        {
            if (!progressIsolated)
            {
                PinWorldEntryFlow.BeginIsolatedProgress();
                progressIsolated = true;
                remainingRun = SessionState.GetBool("PinWorldSmokeRemaining", false);
                if (remainingRun)
                {
                    campaignRun = Array.IndexOf(Environment.GetCommandLineArgs(), "-migrationCampaign") >= 0;
                    probeLevels = campaignRun ? Levels.Concat(Remaining).ToArray() : Remaining;
                    levelIndex = ReadIndex("-migrationFrom", 0);
                    probeEnd = ReadIndex("-migrationTo", probeLevels.Length - 1);
                    Require(levelIndex >= 0 && levelIndex <= probeEnd && probeEnd < probeLevels.Length, "Invalid probe range");
                }
                Advance(Stage.Chest);
                Record("PROGRESS isolated (starts empty)");
            }
            if (sampledFrame != Time.frameCount)
            {
                double now = EditorApplication.timeSinceStartup;
                longestFrame = Math.Max(longestFrame, now - previousFrame);
                previousFrame = now;
                sampledFrame = Time.frameCount;
            }
            if (remainingRun) StepRemaining(); else Step();
        }
        catch (Exception ex)
        {
            Record("FAIL stage=" + stage + " scene=" + SceneManager.GetActiveScene().name + " " + ex);
            Finish(4);
        }
    }

    private static void Step()
    {
        string scene = SceneManager.GetActiveScene().name;
        double elapsed = EditorApplication.timeSinceStartup - started;
        Require(elapsed < 180, "Timed out: " + PinWorldLevelPlayable.Status());
        if (PinWorldEntryFlow.IsLoading) return;

        switch (stage)
        {
            case Stage.Chest:
                if (scene != "Chest" || PinWorldMainMenu.Instance == null) return;
                Record("CHEST " + PinWorldMainMenu.SimulateContinue());
                Advance(Stage.Map);
                break;
            case Stage.Map:
                if (scene != "Map") return;
                // Check every future chapter before selecting the currently unlocked one.
                for (int i = levelIndex + 1; i < Levels.Length; i++)
                {
                    string locked = PinWorldMapFlow.SimulatePlayAt(i);
                    Record("MAP " + Levels[i] + " " + locked);
                    Require(locked == "locked", "Expected locked pin: " + Levels[i]);
                }
                Require(!PinWorldEntryFlow.IsLevelCompleted(Levels[levelIndex]), "Unexpected prior completion");
                string result = PinWorldMapFlow.SimulatePlayAt(levelIndex);
                Record("MAP " + result);
                Require(result == "play " + Levels[levelIndex], "Could not enter " + Levels[levelIndex]);
                Advance(Stage.Ready);
                break;
            case Stage.Ready:
                if (scene != Levels[levelIndex] || !PinWorldLevelPlayable.IsReady) return;
                string ready = PinWorldLevelPlayable.Status();
                Require(!ready.Contains("remaining=0 "), "No playable placements: " + ready);
                if (!PinWorldLevelPlayable.AcceptsPlacementInput) return;
                Record("READY " + ready);
                Record("CAMERA " + PinWorldLevelPlayable.SimulateOrbit());
                Record("CAMERA-RESET " + PinWorldLevelPlayable.SimulateOrbitReset());
                Capture("MigrationWork/" + scene + "-start.png");
                Record("DRAG " + PinWorldLevelPlayable.SimulateDrag(0, false));
                Advance(Stage.Solve);
                break;
            case Stage.Solve:
                if (elapsed < 0.5) return; // Allow the initial missed drop to return to its slot.
                if (Time.frameCount == lastSolveFrame) return;
                lastSolveFrame = Time.frameCount;
                string solved = PinWorldLevelPlayable.SimulateSolve(1);
                Record("POINTER-SOLVE " + solved);
                if (solved.Contains("remaining=0 ")) Advance(Stage.Complete);
                break;
            case Stage.Complete:
                var playable = PinWorldLevelPlayable.Instance;
                if (playable == null || !playable.CanReturnFromCompletion) return;
                string complete = PinWorldLevelPlayable.Status();
                Require(scene == Levels[levelIndex] && complete.Contains("remaining=0 ") && complete.Contains("completed=True ") &&
                    PinWorldEntryFlow.IsLevelCompleted(scene), "Completion state missing: " + complete);
                Record("COMPLETE " + complete);
                Capture("MigrationWork/" + scene + "-complete.png");
                if (levelIndex == 0)
                {
                    Record("DOORS-BEFORE " + PinWorldLevelPlayable.DoorStatus());
                    for (int door = 0; door < 6; door++)
                    {
                        Record("DOOR-TAP " + PinWorldLevelPlayable.SimulateDoorTap(door));
                        Record("DOOR-TAP-RETURN " + PinWorldLevelPlayable.SimulateDoorTap(door));
                    }
                    Record("DOORS-AFTER " + PinWorldLevelPlayable.DoorStatus());
                    // Room's completion screen returns to Chest. Continue there to reach the next pin.
                    playable.ReturnToMenu();
                    levelIndex++;
                    Advance(Stage.Chest);
                    break;
                }
                playable.ReturnFromCompletion();
                Advance(Stage.Returned);
                break;
            case Stage.Returned:
                if (scene != "Map") return;
                Require(PinWorldLevelPlayable.Instance == null && PinWorldEntryFlow.IsLevelCompleted(Levels[levelIndex]),
                    "Map return did not retain completion");
                Record("RETURNED " + Levels[levelIndex] + " -> Map, completion retained");
                if (++levelIndex == Levels.Length) Finish(0);
                else Advance(Stage.Map);
                break;
        }
    }

    private static string RemainingOutput()
    {
        var args = Environment.GetCommandLineArgs();
        int index = Array.IndexOf(args, "-migrationResults");
        return Path.GetFullPath(index < 0 ? "MigrationWork/remaining-results.txt" : args[index + 1]);
    }

    private static int ReadIndex(string flag, int fallback)
    {
        var args = Environment.GetCommandLineArgs();
        int index = Array.IndexOf(args, flag);
        return index < 0 ? fallback : int.Parse(args[index + 1]);
    }

    private static void StepRemaining()
    {
        string target = probeLevels[levelIndex];
        string scene = SceneManager.GetActiveScene().name;
        double elapsed = EditorApplication.timeSinceStartup - started;
        if (PinWorldEntryFlow.IsLoading)
        {
            Require(elapsed < 150, "Navigation timed out for " + target + " in " + scene);
            return;
        }
        if (stage == Stage.Ready)
        {
            if (readyWaitStarted == 0) readyWaitStarted = EditorApplication.timeSinceStartup;
            elapsed = EditorApplication.timeSinceStartup - readyWaitStarted;
        }
        switch (stage)
        {
            case Stage.Chest:
                if (scene != "Chest" || PinWorldMainMenu.Instance == null) break;
                Record("CHEST " + PinWorldMainMenu.SimulateContinue());
                Advance(Stage.Map);
                return;
            case Stage.Map:
            case Stage.ProbeMap:
                if (scene != "Map") break;
                string entry = PinWorldMapFlow.SimulatePlayScene(target);
                Record("ENTRY " + target + " " + (probeUnlocked ? "isolated " : "natural ") + entry);
                if (entry.StartsWith("play ", StringComparison.Ordinal)) { Advance(Stage.Ready); return; }
                if (!campaignRun && !probeUnlocked && entry.EndsWith("locked", StringComparison.Ordinal))
                {
                    probeUnlocked = true;
                    PinWorldEntryFlow.SetIsolatedProbeUnlock(target);
                    Require(PinWorldEntryFlow.ReturnToMap(), "Could not refresh map for isolated entry");
                    Advance(Stage.ProbeMap);
                    return;
                }
                FinishProbe("entry blocked: " + entry);
                return;
            case Stage.Ready:
                if (scene != target || !PinWorldLevelPlayable.IsReady) break;
                string status = PinWorldLevelPlayable.Status();
                if (!PinWorldLevelPlayable.AcceptsPlacementInput && !status.Contains("entries=0 ") && elapsed < 30) break;
                Record("READY " + status);
                if (PinWorldLevelPlayable.StarsFinale != null)
                {
                    Advance(Stage.Cutscene);
                    return;
                }
                if (!PinWorldLevelPlayable.AcceptsPlacementInput)
                {
                    cutsceneTimes = new Dictionary<UnityEngine.Playables.PlayableDirector, double>();
                    foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
                        foreach (var director in root.GetComponentsInChildren<UnityEngine.Playables.PlayableDirector>(true))
                        {
                            Record("DIRECTOR " + director.name + " parent=" + director.transform.parent?.name +
                                " active=" + director.isActiveAndEnabled + " asset=" + director.playableAsset +
                                " state=" + director.state + " duration=" + director.duration);
                            if (director.isActiveAndEnabled && director.playableAsset != null && director.duration > 0)
                                cutsceneTimes.Add(director, director.time);
                        }
                    if (cutsceneTimes.Count > 0) Advance(Stage.Cutscene);
                    else FinishProbe("no placement input or playable cutscene");
                    return;
                }
                Advance(Stage.Solve);
                return;
            case Stage.Cutscene:
                var finale = PinWorldLevelPlayable.StarsFinale;
                if (finale != null)
                {
                    if (PinWorldLevelPlayable.Instance.CanReturnFromCompletion)
                    {
                        Require(finale.PresentedLines == 5 && finale.CameraRaised && finale.ThanksVisible,
                            "Stars completion without all authored subtitles, camera motion and thanks screen");
                        Record("FINALE Stars subtitles=" + finale.PresentedLines + " cameraRaised=" + finale.CameraRaised + " thanks=" + finale.ThanksVisible);
                        Advance(Stage.Complete);
                    }
                    else if (elapsed > 125) FinishProbe("Stars finale did not finish");
                    return;
                }
                if (cutsceneTimes.All(pair => pair.Key.time > pair.Value + 0.05 ||
                    (pair.Key.state == UnityEngine.Playables.PlayState.Paused && pair.Key.time >= pair.Key.duration - 0.05)))
                {
                    foreach (var director in cutsceneTimes.Keys) Record("CUTSCENE " + director.name + " time=" + director.time + " duration=" + director.duration);
                    FinishProbe("authored timeline advanced; original gameplay/ending completion not restored");
                    return;
                }
                if (elapsed > 8) { FinishProbe("playable cutscene did not advance"); return; }
                break;
            case Stage.Solve:
                if (Time.frameCount == lastSolveFrame) return;
                lastSolveFrame = Time.frameCount;
                try
                {
                    string solved = PinWorldLevelPlayable.SimulateSolve(1);
                    Record("POINTER-SOLVE " + solved);
                    if (solved.Contains("remaining=0 ")) Advance(Stage.Complete);
                }
                catch (InvalidOperationException ex)
                {
                    Record("SOLVE-DETAIL " + PinWorldLevelPlayable.Diagnose());
                    FinishProbe(ex.Message);
                }
                return;
            case Stage.Complete:
                var playable = PinWorldLevelPlayable.Instance;
                if (playable == null || !playable.CanReturnFromCompletion) break;
                Require(scene == target && PinWorldEntryFlow.IsLevelCompleted(target), "Completion record missing for " + target);
                probeCompleted = true;
                Record("COMPLETE " + PinWorldLevelPlayable.Status());
                if (target == "Level1_Room") playable.ReturnToMenu();
                else playable.ReturnFromCompletion();
                Advance(Stage.Returned);
                return;
            case Stage.Returned:
                if (target == "Level1_Room" && scene == "Chest" && !resumedChest && PinWorldMainMenu.Instance != null)
                {
                    resumedChest = true;
                    Record("CHEST " + PinWorldMainMenu.SimulateContinue());
                    return;
                }
                if (scene != "Map") break;
                Require(PinWorldLevelPlayable.Instance == null && PinWorldEntryFlow.IsLevelCompleted(target) == probeCompleted,
                    "Unexpected progress on return for " + target);
                Record("RETURNED " + target + " completed=" + probeCompleted);
                if (++levelIndex > probeEnd) Finish(blockedCount == 0 ? 0 : 2);
                else
                {
                    probeCompleted = probeUnlocked = false;
                    Advance(Stage.Map);
                }
                return;
        }
        if (elapsed > 30 && stage == Stage.Ready) FinishProbe("ready timeout in " + scene);
        else Require(elapsed < 60, "Timed out for " + target + " stage=" + stage + " scene=" + scene);
    }

    private static void FinishProbe(string reason)
    {
        string target = probeLevels[levelIndex];
        Record("BLOCKED " + target + " " + reason + " | " + PinWorldLevelPlayable.Status());
        blockedCount++;
        Require(!PinWorldEntryFlow.IsLevelCompleted(target), "Blocked probe wrote completion: " + target);
        Require(PinWorldEntryFlow.ReturnToMap(), "Could not return after probe");
        Advance(Stage.Returned);
    }

    private static int lastSolveFrame = -1;

    private static void Advance(Stage next)
    {
        RecordTransition();
        stage = next;
        readyWaitStarted = 0;
        sampledFrame = Time.frameCount;
        started = previousFrame = EditorApplication.timeSinceStartup;
        longestFrame = 0;
    }

    private static void RecordTransition()
    {
        if (stage != Stage.Map && stage != Stage.Ready && stage != Stage.Returned && stage != Stage.ProbeMap) return;
        Record($"TRANSITION {stage} {SceneManager.GetActiveScene().name} elapsed={EditorApplication.timeSinceStartup - started:F3}s maxFrame={longestFrame * 1000:F1}ms");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private static void Record(string message) { File.AppendAllText(Output, message + "\n"); }

    // Explicit camera render works in batch mode; CaptureScreenshot requires a presented GameView.
    private static void Capture(string path)
    {
        var camera = Camera.main;
        if (camera == null) throw new InvalidOperationException("Screenshot camera missing");
        var previous = camera.targetTexture;
        var active = RenderTexture.active;
        var target = RenderTexture.GetTemporary(1280, 720, 24);
        var image = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        try
        {
            camera.targetTexture = target;
            camera.Render();
            RenderTexture.active = target;
            image.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            image.Apply();
            File.WriteAllBytes(path, image.EncodeToPNG());
        }
        finally
        {
            camera.targetTexture = previous;
            RenderTexture.active = active;
            RenderTexture.ReleaseTemporary(target);
            UnityEngine.Object.DestroyImmediate(image);
        }
    }

    private static void Finish(int code)
    {
        RecordTransition();
        SessionState.SetBool("PinWorldSmoke", false);
        File.AppendAllText(Output, "EXIT " + code + "\n");
        if (remainingRun)
        {
            EditorApplication.Exit(code);
            return;
        }
        AuditShaders();
        File.WriteAllText("MigrationWork/unity-results.json", JsonUtility.ToJson(new Result {
            exitCode = code, utc = DateTime.UtcNow.ToString("O"), pointerSimulation = true,
            directPlaceUsed = false, runtimeLog = "MigrationWork/runtime-results.txt",
            shaderErrors = File.ReadAllText("MigrationWork/shader-errors.txt"),
            coverage = "Chest, Map unlock checks, Room/Foxy/Village pointer placement, Village completion and return to Map. Campaign progress isolated in memory. Room solve may auto-open doors."
        }, true));
        EditorApplication.Exit(code);
    }

    [Serializable] private class Result
    {
        public int exitCode;
        public string utc, runtimeLog, shaderErrors, coverage;
        public bool pointerSimulation, directPlaceUsed;
    }
}
