using UnityEditor;
using UnityEngine;

namespace PinWorld.Demo.EditorTools
{
    /// <summary>
    /// Play 模式下的自测探针：通过 MCP 的 unity_invoke 调用，走真实的拖拽/对准代码路径。
    /// </summary>
    public static class PinWorldDemoSmokeTest
    {
        static PinWorldDemoLevelBase FindLevel()
        {
            if (!EditorApplication.isPlaying) return null;
            return Object.FindObjectOfType<PinWorldDemoLevelBase>();
        }

        public static string Step()
        {
            var level = FindLevel();
            return level == null ? "not playing (or no level in scene)" : level.DebugSolveStep();
        }

        public static string Advance(string seconds)
        {
            var level = FindLevel();
            if (level == null) return "not playing";

            float s = 6f;
            float.TryParse(seconds, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out s);
            return level.DebugAdvance(s);
        }

        public static string State()
        {
            var level = FindLevel();
            return level == null ? "not playing" : level.DebugState();
        }

        public static string Solve(string steps)
        {
            var level = FindLevel();
            if (level == null) return "not playing";

            int n = 8;
            int.TryParse(steps, out n);
            for (int i = 0; i < Mathf.Max(1, n); i++)
            {
                level.DebugSolveStep();
                level.DebugAdvance(3f);
                if (level.IsComplete) break;
            }
            return level.DebugState();
        }

        public static string HubState()
        {
            if (!EditorApplication.isPlaying) return "not playing";
            var hub = Object.FindObjectOfType<PinWorldDemoHub>();
            return hub == null ? "hub not found" : hub.DebugState();
        }

        /// <summary>用真实拖拽管线把第 index 件物件拖进对应凹槽。</summary>
        public static string DragPiece(string index)
        {
            var chain = Object.FindObjectOfType<PinWorldDemoColorChain>();
            if (chain == null) return "chain level not loaded";

            int i = 0;
            int.TryParse(index, out i);
            if (i < 0 || i >= chain.pieces.Length) return "bad index";

            Vector3 grab = chain.viewCamera.WorldToScreenPoint(chain.pieces[i].position + Vector3.up * 0.25f);
            if (!chain.BeginDrag(grab)) return "BeginDrag failed (raycast miss) at " + grab;

            Vector3 from = chain.pieces[i].position;
            Vector3 to = chain.sockets[i].position + Vector3.up * 0.05f;
            for (int s = 1; s <= 8; s++)
                chain.MoveDrag(chain.viewCamera.WorldToScreenPoint(Vector3.Lerp(from, to, s / 8f)));

            chain.EndDrag();
            return chain.DebugState();
        }

        /// <summary>用真实拖拽管线把第 index 扇帘子拉开。</summary>
        public static string DragCurtain(string index)
        {
            var shutter = Object.FindObjectOfType<PinWorldDemoShutter>();
            if (shutter == null) return "shutter level not loaded";

            int i = 0;
            int.TryParse(index, out i);
            if (i < 0 || i >= shutter.curtains.Length) return "bad index";

            Vector3 grab = shutter.viewCamera.WorldToScreenPoint(shutter.curtains[i].position);
            if (!shutter.BeginDrag(grab)) return "BeginDrag failed (raycast miss) at " + grab;

            Vector3 from = shutter.curtains[i].position;
            Vector3 to = from + shutter.slideAxis.normalized * shutter.travel;
            for (int s = 1; s <= 10; s++)
                shutter.MoveDrag(shutter.viewCamera.WorldToScreenPoint(Vector3.Lerp(from, to, s / 10f)));

            shutter.EndDrag();
            return shutter.DebugState();
        }

        /// <summary>用真实拖拽管线抓住镜台横向拖动，验证“转角度”这条路径。</summary>
        public static string DragMirror(string screenDx)
        {
            var lp = Object.FindObjectOfType<PinWorldDemoLightPath>();
            if (lp == null) return "giza level not loaded";

            Vector3 grab = lp.viewCamera.WorldToScreenPoint(lp.mirrorPivot.position + Vector3.up * 0.4f);
            if (!lp.BeginDrag(grab)) return "BeginDrag failed (raycast miss) at " + grab;

            float dx = 500f;
            float.TryParse(screenDx, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out dx);

            for (int s = 1; s <= 12; s++)
                lp.MoveDrag(grab + new Vector3(dx * s / 12f, 0f, 0f));

            lp.EndDrag();
            return lp.DebugState();
        }

        public static string Load(string sceneName)
        {
            PinWorldDemoFlow.Load(sceneName);
            return "loading " + sceneName;
        }

        public static string ResetProgress()
        {
            PinWorldDemoLevels.ResetProgress();
            return "progress reset";
        }
    }
}
