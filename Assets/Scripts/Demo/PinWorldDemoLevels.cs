using UnityEngine;

namespace PinWorld.Demo
{
    /// <summary>一个演示关卡的静态配置（M0 用代码注册表，M1 再换 ScriptableObject）。</summary>
    public sealed class DemoLevelInfo
    {
        public string id;
        public string title;
        public string subtitle;
        public string scene;
        public Vector3 pin;      // 单位球上的朝向
        public Color color;
        public bool playable;
        public string postcard;
        public string hint;
    }

    /// <summary>关卡注册表 + 进度存档。</summary>
    public static class PinWorldDemoLevels
    {
        public const string HubScene = "Demo_Hub_Earth";
        public const string FujiScene = "Demo_ColorChain_Graybox";
        public const string SantoriniScene = "Demo_Santorini_Shutter";
        public const string GizaScene = "Demo_Giza_Light";

        /// <summary>兼容旧引用。</summary>
        public const string LevelScene = FujiScene;

        public static readonly DemoLevelInfo[] All =
        {
            new DemoLevelInfo
            {
                id = "fuji",
                title = "富士山 · 五重塔",
                subtitle = "三条颜色链在山脚汇合",
                scene = FujiScene,
                pin = new Vector3(0.62f, 0.42f, -0.66f),
                color = new Color(0.93f, 0.47f, 0.27f),
                playable = true,
                postcard = "明信片：山脚的小屋重新亮了灯，风铃在山谷里响了一下。",
                hint = "把物件拖进同色凹槽，颜料会顺着水道流向塔顶。",
            },
            new DemoLevelInfo
            {
                id = "santorini",
                title = "圣托里尼 · 白墙蓝顶",
                subtitle = "白墙后面藏着整片爱琴海",
                scene = SantoriniScene,
                pin = new Vector3(-0.66f, 0.30f, -0.69f),
                color = new Color(0.24f, 0.55f, 0.90f),
                playable = true,
                postcard = "明信片：掀开布帘，海的颜色一下涌进小巷。",
                hint = "按住帘子往右拖，让颜色从墙后漏出来。",
            },
            new DemoLevelInfo
            {
                id = "giza",
                title = "吉萨 · 金字塔",
                subtitle = "让正午的光穿过石缝",
                scene = GizaScene,
                pin = new Vector3(0.04f, -0.56f, -0.83f),
                color = new Color(0.95f, 0.74f, 0.30f),
                playable = true,
                postcard = "明信片：石缝里的光把整片沙子染成金色。",
                hint = "拖动镜台转动镜面，把光折进墓室的门。",
            },
        };

        static string Key(string id) => "PinWorld.Demo.Completed." + id;

        public static bool IsCompleted(string id) => PlayerPrefs.GetInt(Key(id), 0) == 1;

        public static void MarkCompleted(string id)
        {
            if (string.IsNullOrEmpty(id)) return;
            PlayerPrefs.SetInt(Key(id), 1);
            PlayerPrefs.Save();
        }

        public static int PlayableCount
        {
            get
            {
                int n = 0;
                for (int i = 0; i < All.Length; i++) if (All[i].playable) n++;
                return n;
            }
        }

        public static int CompletedCount
        {
            get
            {
                int n = 0;
                for (int i = 0; i < All.Length; i++) if (All[i].playable && IsCompleted(All[i].id)) n++;
                return n;
            }
        }

        public static float ColorRatio => PlayableCount == 0 ? 0f : (float)CompletedCount / PlayableCount;

        public static DemoLevelInfo ByScene(string sceneName)
        {
            for (int i = 0; i < All.Length; i++)
                if (!string.IsNullOrEmpty(All[i].scene) && All[i].scene == sceneName) return All[i];
            return null;
        }

        public static DemoLevelInfo ById(string id)
        {
            for (int i = 0; i < All.Length; i++)
                if (All[i].id == id) return All[i];
            return null;
        }

        public static void ResetProgress()
        {
            for (int i = 0; i < All.Length; i++) PlayerPrefs.DeleteKey(Key(All[i].id));
            PlayerPrefs.Save();
        }
    }
}
