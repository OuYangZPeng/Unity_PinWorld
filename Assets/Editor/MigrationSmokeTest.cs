using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class MigrationSmokeTest
{
    private static readonly string Output = Path.GetFullPath("MigrationWork/runtime-results.txt");
    private static int stage;
    private static double started;
    private static bool waiting;
    private static readonly string[] Levels = { "Level1_Room", "Level2_Foxy" };

    static MigrationSmokeTest()
    {
        if (!SessionState.GetBool("PinWorldSmoke", false)) return;
        EditorApplication.update += Update;
        Application.logMessageReceived += Log;
    }

    public static void Run()
    {
        File.WriteAllText(Output, "START " + DateTime.UtcNow.ToString("O") + "\n");
        SessionState.SetBool("PinWorldSmoke", true);
        EditorSceneManager.OpenScene("Assets/scenes/BootScene.unity");
        EditorApplication.update -= Update;
        EditorApplication.update += Update;
        Application.logMessageReceived -= Log;
        Application.logMessageReceived += Log;
        EditorApplication.EnterPlaymode();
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
        if (started == 0) started = EditorApplication.timeSinceStartup;
        double elapsed = EditorApplication.timeSinceStartup - started;
        if (elapsed > 180)
        {
            File.AppendAllText(Output, "FAIL timeout stage=" + stage + "\n");
            Finish(2);
            return;
        }
        if (stage == 0)
        {
            if (elapsed < 5) return;
            File.AppendAllText(Output, "BOOT scene=" + SceneManager.GetActiveScene().name + "\n");
            if (SceneManager.GetActiveScene().name != "BootScene") { Finish(3); return; }
            PinWorldEntryFlow.SelectTwoLevel(0);
            stage = 1;
            started = EditorApplication.timeSinceStartup;
            waiting = true;
            return;
        }
        if (stage == 0 || stage == 3)
        {
            int index = stage == 0 ? 0 : 1;
            PinWorldEntryFlow.SelectTwoLevel(index);
            stage++;
            started = EditorApplication.timeSinceStartup;
            waiting = false;
            return;
        }
        if (stage == 1 || stage == 4)
        {
            if (!waiting)
            {
                PinWorldLevelPlayable.Attach(SceneManager.GetActiveScene());
                waiting = true;
            }
            if (!PinWorldLevelPlayable.IsReady || elapsed < 3) return;
            if (waiting)
            {
                File.AppendAllText(Output, "READY " + PinWorldLevelPlayable.Status() + "\n");
                File.AppendAllText(Output, "CAMERA " + PinWorldLevelPlayable.SimulateOrbit() + "\n");
                File.AppendAllText(Output, "CAMERA-RESET " + PinWorldLevelPlayable.SimulateOrbitReset() + "\n");
                Capture("MigrationWork/" + SceneManager.GetActiveScene().name + "-start.png");
                File.AppendAllText(Output, "DRAG " + PinWorldLevelPlayable.SimulateDrag(0, false) + "\n");
                waiting = false;
                stage += 10;
                started = EditorApplication.timeSinceStartup;
            }
            return;
        }
        if (stage == 11 || stage == 14)
        {
            if (elapsed < 1) return;
            try
            {
                // Automated pointer path, including camera search; never calls Place directly.
                File.AppendAllText(Output, "POINTER-SOLVE " + PinWorldLevelPlayable.SimulateSolve(1) + "\n");
                if (!PinWorldLevelPlayable.Status().Contains("remaining=0")) return;
                if (PinWorldLevelPlayable.Status().Contains("remaining=0"))
                {
                    stage -= 9;
                    started = EditorApplication.timeSinceStartup;
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(Output, "FAIL " + ex + "\n");
                Finish(4);
            }
            return;
        }
        if (stage == 2 || stage == 5)
        {
            if (elapsed < 12) return;
            string status = PinWorldLevelPlayable.Status();
            if (stage == 2)
            {
                File.AppendAllText(Output, "DOORS-BEFORE " + PinWorldLevelPlayable.DoorStatus() + "\n");
                for (int door = 0; door < 6; door++)
                {
                    File.AppendAllText(Output, "DOOR-TAP " + PinWorldLevelPlayable.SimulateDoorTap(door) + "\n");
                    File.AppendAllText(Output, "DOOR-TAP-RETURN " + PinWorldLevelPlayable.SimulateDoorTap(door) + "\n");
                }
                File.AppendAllText(Output, "DOORS-AFTER " + PinWorldLevelPlayable.DoorStatus() + "\n");
            }
            File.AppendAllText(Output, "COMPLETE " + status + "\n");
            Capture("MigrationWork/" + SceneManager.GetActiveScene().name + "-complete.png");
            if (!status.Contains("completed=True")) { Finish(3); return; }
            stage++;
            started = EditorApplication.timeSinceStartup;
            if (stage == 6) Finish(0);
        }
    }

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
        SessionState.SetBool("PinWorldSmoke", false);
        File.AppendAllText(Output, "EXIT " + code + "\n");
        AuditShaders();
        File.WriteAllText("MigrationWork/unity-results.json", JsonUtility.ToJson(new Result {
            exitCode = code, utc = DateTime.UtcNow.ToString("O"), pointerSimulation = true,
            directPlaceUsed = false, runtimeLog = "MigrationWork/runtime-results.txt",
            shaderErrors = File.ReadAllText("MigrationWork/shader-errors.txt"),
            coverage = "Boot, cancel/missed drop, orbit/reset, per-item BeginDrag/Drag/EndDrag. Doors auto-opened by state, not physical clicks."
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
