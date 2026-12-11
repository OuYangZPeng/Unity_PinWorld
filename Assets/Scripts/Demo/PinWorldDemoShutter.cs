using UnityEngine;

namespace PinWorld.Demo
{
    /// <summary>
    /// 圣托里尼关：把三扇百叶/布帘拉到一边，颜色从墙后漏出来；
    /// 三扇全开，整面白墙与蓝顶亮起来，海出现在远处。机制与“拖物件入槽”完全不同。
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PinWorldDemoShutter : PinWorldDemoLevelBase
    {
        [Header("关卡数据（由场景构建器写入）")]
        public Transform[] curtains = new Transform[0];   // 可拉的帘子
        public Renderer[] reveals = new Renderer[0];      // 帘子后面的彩色窗
        public Renderer[] wallRenderers = new Renderer[0];// 白墙
        public Renderer[] domeRenderers = new Renderer[0];// 蓝顶
        public Renderer[] seaRenderers = new Renderer[0]; // 远处海面

        [Header("参数")]
        public Vector3 slideAxis = new Vector3(1f, 0f, 0f);
        public float travel = 1.9f;
        public float snapTime = 7f;
        public Color wallGrey = new Color(0.66f, 0.66f, 0.68f);
        public Color wallWhite = new Color(0.97f, 0.96f, 0.93f);
        public Color domeBlue = new Color(0.20f, 0.46f, 0.78f);
        public Color seaBlue = new Color(0.26f, 0.62f, 0.78f);
        public Color[] palette =
        {
            new Color(0.24f, 0.55f, 0.90f),
            new Color(0.32f, 0.72f, 0.80f),
            new Color(0.93f, 0.62f, 0.40f),
        };

        float[] _reveal = new float[0];
        float[] _target = new float[0];
        Vector3[] _closed = new Vector3[0];

        int _drag = -1;
        int _hover = -1;
        float _startReveal;
        Vector3 _pressPoint;

        int OpenCount
        {
            get
            {
                int n = 0;
                for (int i = 0; i < _reveal.Length; i++) if (_reveal[i] > 0.9f) n++;
                return n;
            }
        }

        protected override float Progress
        {
            get
            {
                if (curtains.Length == 0) return 0f;
                float sum = 0f;
                for (int i = 0; i < _reveal.Length; i++) sum += _reveal[i];
                return Mathf.Clamp01(sum / curtains.Length);
            }
        }

        protected override string Objective
        {
            get { return "把三扇帘子拉到一边，让墙后的颜色漏出来"; }
        }

        protected override string CounterText
        {
            get { return "帘子 " + OpenCount + "/" + curtains.Length; }
        }

        protected override string Hint
        {
            get
            {
                if (_drag >= 0) return "继续往右拉，帘子会滑到墙边";
                if (OpenCount > 0 && OpenCount < curtains.Length) return "还有 " + (curtains.Length - OpenCount) + " 扇帘子";
                return "左键按住帘子向右拖 · 右键转视角 · Esc 返回地球";
            }
        }

        protected override bool IsDragging { get { return _drag >= 0; } }

        protected override void OnLevelReady()
        {
            _reveal = new float[curtains.Length];
            _target = new float[curtains.Length];
            _closed = new Vector3[curtains.Length];
            for (int i = 0; i < curtains.Length; i++)
                if (curtains[i] != null) _closed[i] = curtains[i].localPosition;

            Paint(0f);
        }

        void Paint(float openness)
        {
            for (int i = 0; i < reveals.Length; i++)
            {
                if (reveals[i] == null) continue;
                float r = i < _reveal.Length ? _reveal[i] : 0f;
                Color c = palette.Length > 0 ? palette[i % palette.Length] : Color.cyan;
                PinWorldDemoTint.Set(reveals[i], Color.Lerp(wallGrey, c, r), 0.25f + 0.55f * r);
            }

            for (int i = 0; i < wallRenderers.Length; i++)
                if (wallRenderers[i] != null)
                    PinWorldDemoTint.Set(wallRenderers[i],
                        Color.Lerp(wallGrey, wallWhite, openness), 0.05f);

            for (int i = 0; i < domeRenderers.Length; i++)
                if (domeRenderers[i] != null)
                    PinWorldDemoTint.Set(domeRenderers[i],
                        Color.Lerp(wallGrey, domeBlue, openness), 0.1f);

            for (int i = 0; i < seaRenderers.Length; i++)
                if (seaRenderers[i] != null)
                    PinWorldDemoTint.Set(seaRenderers[i],
                        Color.Lerp(wallGrey, seaBlue, openness), 0.2f * openness);
        }

        protected override void OnLevelUpdate(float dt)
        {
            HandleInput();

            for (int i = 0; i < _reveal.Length; i++)
            {
                if (i == _drag) continue;
                _reveal[i] = Mathf.MoveTowards(_reveal[i], _target[i], dt * snapTime);
                ApplyCurtain(i);
            }
            if (_drag >= 0) ApplyCurtain(_drag);

            Paint(Progress);

            if (curtains.Length > 0 && OpenCount >= curtains.Length) CompleteLevel();
        }

        void ApplyCurtain(int i)
        {
            if (i < 0 || i >= curtains.Length || curtains[i] == null) return;
            curtains[i].localPosition = _closed[i] + slideAxis.normalized * (travel * _reveal[i]);
        }

        void HandleInput()
        {
            if (Input.GetMouseButtonDown(0)) BeginDrag(Input.mousePosition);
            else if (_drag >= 0 && Input.GetMouseButton(0)) MoveDrag(Input.mousePosition);
            else if (_drag >= 0 && Input.GetMouseButtonUp(0)) EndDrag();

            if (_drag < 0 && viewCamera != null)
            {
                int idx = PickCurtain(Input.mousePosition);
                if (idx != _hover) { _hover = idx; }
            }
        }

        public bool BeginDrag(Vector3 screenPos)
        {
            int idx = PickCurtain(screenPos);
            if (idx < 0) return false;

            _drag = idx;
            _startReveal = _reveal[idx];

            Ray ray = viewCamera.ScreenPointToRay(screenPos);
            var plane = new Plane(-viewCamera.transform.forward, curtains[idx].position);
            _pressPoint = plane.Raycast(ray, out float enter) ? ray.GetPoint(enter) : curtains[idx].position;
            return true;
        }

        public void MoveDrag(Vector3 screenPos)
        {
            if (_drag < 0 || viewCamera == null) return;
            Ray ray = viewCamera.ScreenPointToRay(screenPos);
            var plane = new Plane(-viewCamera.transform.forward, curtains[_drag].position);
            if (!plane.Raycast(ray, out float enter)) return;

            Vector3 delta = ray.GetPoint(enter) - _pressPoint;
            float amount = Vector3.Dot(delta, slideAxis.normalized) / Mathf.Max(0.01f, travel);
            _reveal[_drag] = Mathf.Clamp01(_startReveal + amount);
            ApplyCurtain(_drag);
        }

        public void EndDrag()
        {
            if (_drag < 0) return;
            int idx = _drag;
            _drag = -1;
            _target[idx] = _reveal[idx] > 0.5f ? 1f : 0f;
            if (_target[idx] > 0.5f) Toast("帘子后面有颜色", 1.4f);
            else Toast("再往右拉一点", 1.4f);
        }

        int PickCurtain(Vector3 screenPos)
        {
            if (viewCamera == null) return -1;
            Ray ray = viewCamera.ScreenPointToRay(screenPos);
            if (!Physics.Raycast(ray, out RaycastHit hit, 200f)) return -1;
            for (int i = 0; i < curtains.Length; i++)
            {
                if (curtains[i] == null) continue;
                if (hit.transform == curtains[i] || hit.transform.IsChildOf(curtains[i])) return i;
            }
            return -1;
        }

        protected override void DrawLevelGUI(float width)
        {
            var style = new GUIStyle(GUI.skin.label) { fontSize = 12 };
            GUILayout.Space(4f);
            GUILayout.BeginHorizontal();
            for (int i = 0; i < _reveal.Length; i++)
            {
                var prev = GUI.color;
                GUI.color = Color.Lerp(wallGrey, palette.Length > 0 ? palette[i % palette.Length] : Color.cyan, _reveal[i]);
                GUI.DrawTexture(GUILayoutUtility.GetRect(40f, 14f), Texture2D.whiteTexture);
                GUI.color = prev;
                GUILayout.Space(6f);
            }
            GUILayout.Label("三扇帘子全部拉开后，白墙会亮起来", style);
            GUILayout.EndHorizontal();
        }

        public override string DebugState()
        {
            string reveal = string.Empty;
            for (int i = 0; i < _reveal.Length; i++) reveal += "," + _reveal[i].ToString("F2");
            return base.DebugState() + " open=" + OpenCount + "/" + curtains.Length + " reveal=[" + reveal.TrimStart(',') + "]";
        }

        public override string DebugSolveStep()
        {
            for (int i = 0; i < _reveal.Length; i++)
            {
                if (_reveal[i] > 0.9f) continue;
                _target[i] = 1f;
                _reveal[i] = 1f;
                ApplyCurtain(i);
                return "opened curtain " + i;
            }
            return "all open";
        }
    }
}
