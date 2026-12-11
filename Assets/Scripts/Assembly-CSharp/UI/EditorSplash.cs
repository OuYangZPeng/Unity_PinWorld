using UnityEngine;

// BootScene 的默认背景图。
// 编辑模式（未运行时）铺 iupiup，Play 运行时铺 DDYYDS，避免运行时背景变成黑色。
// 只负责画背景，不参与任何游戏逻辑；离开 BootScene 后随场景一起销毁。
[ExecuteAlways]
public class EditorSplash : MonoBehaviour
{
    private const string EditorSplashPath = "PinWorldRes/iupiup";
    private const string RuntimeSplashPath = "PinWorldRes/DDYYDS";

    private Texture2D splash;
    private bool splashIsRuntime;

    private void OnEnable()
    {
        splash = null;
    }

    private void OnGUI()
    {
        Texture2D tex = Resolve();
        if (tex == null) return;
        GUI.depth = -1000;
        GUI.color = Color.white;
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), tex, ScaleMode.ScaleAndCrop);
    }

    private Texture2D Resolve()
    {
        bool runtime = Application.isPlaying;
        if (splash != null && splashIsRuntime == runtime) return splash;
        splashIsRuntime = runtime;
        splash = Resources.Load<Texture2D>(runtime ? RuntimeSplashPath : EditorSplashPath);
        return splash;
    }
}
