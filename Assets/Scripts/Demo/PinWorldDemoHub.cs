using System.Collections.Generic;
using UnityEngine;

namespace PinWorld.Demo
{
    /// <summary>
    /// 地球 hub：程序化大陆、可旋转地球、钉子悬停/点击进入景点、进度与重置。
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PinWorldDemoHub : MonoBehaviour
    {
        public Camera viewCamera;
        public Transform earth;
        public float earthRadius = 3.6f;
        public float spinSpeed = 2.2f;
        public float dragSpeed = 0.32f;
        public float minDistance = 7f;
        public float maxDistance = 16f;

        [Header("地球配色（灰 -> 彩）")]
        public Color ocean = new Color(0.12f, 0.32f, 0.55f);
        public Color land = new Color(0.38f, 0.52f, 0.33f);
        public Color ice = new Color(0.90f, 0.93f, 0.96f);
        public Color greyOcean = new Color(0.27f, 0.29f, 0.33f);
        public Color greyLand = new Color(0.44f, 0.45f, 0.48f);
        public Color greyIce = new Color(0.62f, 0.63f, 0.66f);

        [Header("钉子")]
        public Color pinReady = new Color(0.98f, 0.86f, 0.52f);
        public Color pinLocked = new Color(0.45f, 0.46f, 0.50f);

        sealed class PinView
        {
            public DemoLevelInfo info;
            public Transform root;
            public Transform body;
            public Renderer bodyRenderer;
            public Renderer haloRenderer;
            public float hover;
        }

        readonly List<PinView> _pins = new List<PinView>();
        Renderer _earthRenderer;
        Texture2D _texture;

        Vector3 _pressPos;
        bool _pressed;
        bool _dragged;
        float _distance = 11f;
        PinView _hover;
        string _toast;
        float _toastUntil;

        void Awake()
        {
            PinWorldDemoFlow.Ensure();
            if (viewCamera == null) viewCamera = Camera.main;
            if (earth == null)
            {
                var go = GameObject.Find("Earth");
                if (go != null) earth = go.transform;
            }
            if (earth != null) _earthRenderer = earth.GetComponent<Renderer>();

            BuildPins();
            RefreshEarth();
            RefreshPins();
        }

        float LocalFromWorld(float worldSize)
        {
            if (earth == null) return worldSize;
            return worldSize / Mathf.Max(0.0001f, earth.lossyScale.x);
        }

        void BuildPins()
        {
            if (earth == null) return;

            for (int i = 0; i < PinWorldDemoLevels.All.Length; i++)
            {
                var info = PinWorldDemoLevels.All[i];
                Vector3 dir = info.pin.normalized;

                var root = new GameObject("Pin_" + info.id).transform;
                root.SetParent(earth, false);
                root.localPosition = dir * (0.5f * 1.015f);
                root.localRotation = Quaternion.FromToRotation(Vector3.up, dir);

                var body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                body.name = "Body";
                body.transform.SetParent(root, false);
                body.transform.localPosition = new Vector3(0f, 0.02f, 0f);
                body.transform.localScale = Vector3.one * LocalFromWorld(0.30f);
                Object.Destroy(body.GetComponent<Collider>());

                var halo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                halo.name = "Halo";
                halo.transform.SetParent(root, false);
                halo.transform.localScale = new Vector3(LocalFromWorld(0.62f), LocalFromWorld(0.012f), LocalFromWorld(0.62f));
                Object.Destroy(halo.GetComponent<Collider>());

                var col = root.gameObject.AddComponent<SphereCollider>();
                col.radius = LocalFromWorld(0.55f);

                _pins.Add(new PinView
                {
                    info = info,
                    root = root,
                    body = body.transform,
                    bodyRenderer = body.GetComponent<Renderer>(),
                    haloRenderer = halo.GetComponent<Renderer>(),
                });
            }
        }

        // ---------- 地球贴图 ----------

        void RefreshEarth()
        {
            if (_earthRenderer == null) return;

            Texture2D tex = BuildEarthTexture(Mathf.Clamp01(PinWorldDemoLevels.ColorRatio));
            if (_texture != null) Destroy(_texture);
            _texture = tex;

            var m = _earthRenderer.material;
            if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", _texture);
            if (m.HasProperty("_Color")) m.color = Color.white;
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.18f);
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", 0.18f);
        }

        Texture2D BuildEarthTexture(float ratio)
        {
            const int w = 256, h = 128;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                name = "EarthProcedural",
            };

            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                float v = y / (float)(h - 1);
                float lat = Mathf.Abs(v * 2f - 1f);
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)w;
                    float n = (Fbm(u * 5.5f + 11.3f, v * 2.8f + 4.1f) +
                               0.4f * Fbm(u * 13f + 3.7f, v * 6.3f + 8.2f)) / 1.4f;

                    Color c;
                    if (lat > 0.87f) c = ice;
                    else if (n > 0.53f) c = Color.Lerp(land, land * 0.72f, Mathf.Clamp01((n - 0.53f) * 5f));
                    else c = Color.Lerp(ocean * 0.82f, ocean, Mathf.Clamp01((n - 0.28f) * 4f));

                    Color g = lat > 0.87f
                        ? greyIce
                        : Color.Lerp(greyOcean, greyLand, Mathf.Clamp01((n - 0.36f) * 3.4f));

                    px[y * w + x] = Color.Lerp(g, c, ratio);
                }
            }

            tex.SetPixels32(px);
            tex.Apply(false, false);
            return tex;
        }

        static float Hash(int x, int y)
        {
            float h = Mathf.Sin(x * 127.1f + y * 311.7f) * 43758.5453f;
            return h - Mathf.Floor(h);
        }

        static float ValueNoise(float x, float y)
        {
            int xi = Mathf.FloorToInt(x), yi = Mathf.FloorToInt(y);
            float xf = x - xi, yf = y - yi;
            float u = xf * xf * (3f - 2f * xf);
            float v = yf * yf * (3f - 2f * yf);
            float a = Hash(xi, yi), b = Hash(xi + 1, yi);
            float c = Hash(xi, yi + 1), d = Hash(xi + 1, yi + 1);
            return Mathf.Lerp(Mathf.Lerp(a, b, u), Mathf.Lerp(c, d, u), v);
        }

        static float Fbm(float x, float y)
        {
            float sum = 0f, amp = 0.5f, f = 1f;
            for (int i = 0; i < 4; i++)
            {
                sum += amp * ValueNoise(x * f, y * f);
                f *= 2f;
                amp *= 0.5f;
            }
            return sum / 0.9375f;
        }

        // ---------- 交互 ----------

        void Update()
        {
            HandleDrag();
            UpdateHover();
            UpdatePins();

            if (viewCamera != null)
            {
                viewCamera.transform.position = new Vector3(0f, 0.6f, -_distance);
                viewCamera.transform.LookAt(new Vector3(0f, 0.6f, 0f));
                PinWorldDemoView.Letterbox(viewCamera);
            }

            if (Input.GetKeyDown(KeyCode.Alpha1)) EnterLevel(PinWorldDemoLevels.All[0]);
        }

        void HandleDrag()
        {
            if (earth == null || viewCamera == null) return;

            if (Input.GetMouseButtonDown(0))
            {
                _pressed = true;
                _dragged = false;
                _pressPos = Input.mousePosition;
            }

            if (_pressed && Input.GetMouseButton(0))
            {
                Vector3 delta = Input.mousePosition - _pressPos;
                if (!_dragged && delta.magnitude > 6f) _dragged = true;

                if (_dragged)
                {
                    earth.Rotate(Vector3.up, -delta.x * dragSpeed, Space.World);
                    earth.Rotate(viewCamera.transform.right, delta.y * dragSpeed, Space.World);
                    _pressPos = Input.mousePosition;
                }
            }
            else if (!_pressed)
            {
                earth.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
            }

            if (Input.GetMouseButtonUp(0))
            {
                bool click = _pressed && !_dragged;
                _pressed = false;
                _dragged = false;
                if (click) Click();
            }

            float scroll = Input.mouseScrollDelta.y;
            if (Mathf.Abs(scroll) > 0.01f)
                _distance = Mathf.Clamp(_distance - scroll * 1.1f, minDistance, maxDistance);
        }

        void UpdateHover()
        {
            if (_dragged || viewCamera == null) return;
            Ray ray = viewCamera.ScreenPointToRay(Input.mousePosition);
            _hover = null;
            if (Physics.Raycast(ray, out RaycastHit hit, 200f))
                _hover = PinByTransform(hit.transform);
        }

        void UpdatePins()
        {
            for (int i = 0; i < _pins.Count; i++)
            {
                var pin = _pins[i];
                float target = pin == _hover ? 1f : 0f;
                pin.hover = Mathf.MoveTowards(pin.hover, target, Time.deltaTime * 6f);

                Color c = PinColor(pin.info);
                PinWorldDemoTint.Set(pin.bodyRenderer, Color.Lerp(c, Color.white, pin.hover * 0.4f), 0.25f + pin.hover * 0.8f);
                PinWorldDemoTint.Set(pin.haloRenderer, c, 0.12f + pin.hover * 0.6f);
                pin.body.localScale = Vector3.one * (LocalFromWorld(0.30f) * (1f + pin.hover * 0.45f));
            }
        }

        Color PinColor(DemoLevelInfo info)
        {
            if (!info.playable) return pinLocked;
            return PinWorldDemoLevels.IsCompleted(info.id) ? info.color : pinReady;
        }

        void Click()
        {
            if (_hover == null) return;
            EnterLevel(_hover.info);
        }

        void EnterLevel(DemoLevelInfo info)
        {
            if (info == null) return;
            if (!info.playable)
            {
                Toast("「" + info.title + "」还在筹备中");
                return;
            }
            PinWorldDemoFlow.Load(info.scene);
        }

        void RefreshPins()
        {
            for (int i = 0; i < _pins.Count; i++) _pins[i].hover = 0f;
        }

        PinView PinByTransform(Transform t)
        {
            for (int i = 0; i < _pins.Count; i++)
            {
                if (_pins[i].root == null) continue;
                if (t == _pins[i].root || t.IsChildOf(_pins[i].root)) return _pins[i];
            }
            return null;
        }

        void Toast(string message)
        {
            _toast = message;
            _toastUntil = Time.unscaledTime + 2.4f;
        }

        // ---------- HUD ----------

        void OnGUI()
        {
            float s = Mathf.Clamp(Screen.height / 720f, 0.62f, 2.5f);
            var old = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));
            float vw = Screen.width / s;

            DrawPanel(vw);
            DrawToast(vw);

            GUI.matrix = old;
            DrawLabels();
        }

        void DrawPanel(float vw)
        {
            float w = Mathf.Min(400f, vw - 28f);
            var area = new Rect(14f, 14f, w, 300f);
            GUI.Box(area, GUIContent.none);

            var title = new GUIStyle(GUI.skin.label) { fontSize = 21, fontStyle = FontStyle.Bold };
            var body = new GUIStyle(GUI.skin.label) { fontSize = 13 };
            var small = new GUIStyle(GUI.skin.label) { fontSize = 11 };

            GUILayout.BeginArea(new Rect(area.x + 12f, area.y + 8f, w - 24f, area.height - 16f));
            GUILayout.Label("PinWorld · 地球", title);
            GUILayout.Label("颜色恢复 " + PinWorldDemoLevels.CompletedCount + " / " + PinWorldDemoLevels.PlayableCount, body);

            Rect bar = GUILayoutUtility.GetRect(w - 30f, 10f);
            GUI.Box(bar, GUIContent.none);
            var prev = GUI.color;
            GUI.color = Color.Lerp(pinReady, ocean, 0.55f);
            GUI.DrawTexture(new Rect(bar.x + 2f, bar.y + 2f,
                (bar.width - 4f) * PinWorldDemoLevels.ColorRatio, bar.height - 4f), Texture2D.whiteTexture);
            GUI.color = prev;

            GUILayout.Space(8f);
            for (int i = 0; i < PinWorldDemoLevels.All.Length; i++)
            {
                var info = PinWorldDemoLevels.All[i];
                GUILayout.BeginHorizontal();
                GUI.color = PinColor(info);
                GUI.DrawTexture(GUILayoutUtility.GetRect(14f, 14f), Texture2D.whiteTexture);
                GUI.color = Color.white;
                GUILayout.Space(6f);
                GUILayout.Label(info.title, body, GUILayout.Width(w - 150f));

                bool done = PinWorldDemoLevels.IsCompleted(info.id);
                string label = !info.playable ? "未开放" : done ? "重玩" : "进入";
                if (GUILayout.Button(label, GUILayout.Width(70f), GUILayout.Height(22f)))
                    EnterLevel(info);
                GUILayout.EndHorizontal();
            }

            GUILayout.Space(6f);
            GUILayout.Label("拖动旋转地球 · 滚轮缩放 · 点击发亮的钉子进入 · 按 1 直接进富士山", small);
            GUILayout.Space(4f);
            if (GUILayout.Button("重置进度", GUILayout.Height(26f)))
            {
                PinWorldDemoLevels.ResetProgress();
                RefreshEarth();
                RefreshPins();
                Toast("进度已重置");
            }
            GUILayout.EndArea();
        }

        void DrawLabels()
        {
            if (viewCamera == null) return;
            var style = new GUIStyle(GUI.skin.label) { fontSize = 12, alignment = TextAnchor.MiddleCenter };
            style.normal.textColor = Color.white;

            for (int i = 0; i < _pins.Count; i++)
            {
                var pin = _pins[i];
                if (pin.root == null) continue;

                Vector3 world = pin.root.position;
                Vector3 sp = viewCamera.WorldToScreenPoint(world);
                if (sp.z <= 0f) continue;

                // 被地球挡住的钉子不显示标签
                Vector3 camPos = viewCamera.transform.position;
                float dist = Vector3.Distance(camPos, world);
                if (Physics.Raycast(camPos, (world - camPos).normalized, out RaycastHit hit, dist + 0.5f))
                {
                    if (hit.distance < dist - 0.05f && earth != null && hit.transform == earth) continue;
                }

                var rect = new Rect(sp.x - 90f, Screen.height - sp.y + 14f, 180f, 20f);
                string text = pin.info.title;
                if (PinWorldDemoLevels.IsCompleted(pin.info.id)) text += " ✓";
                GUI.Label(rect, text, style);
            }
        }

        void DrawToast(float vw)
        {
            if (string.IsNullOrEmpty(_toast) || Time.unscaledTime > _toastUntil) return;
            float w = Mathf.Min(460f, vw - 40f);
            var style = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, fontSize = 13 };
            GUI.Box(new Rect((vw - w) * 0.5f, 64f, w, 32f), _toast, style);
        }

        public string DebugState()
        {
            string s = "pins=" + _pins.Count +
                       " completed=" + PinWorldDemoLevels.CompletedCount + "/" + PinWorldDemoLevels.PlayableCount +
                       " ratio=" + PinWorldDemoLevels.ColorRatio.ToString("F2");
            for (int i = 0; i < _pins.Count; i++)
            {
                var pin = _pins[i];
                s += " | " + pin.info.id + " playable=" + pin.info.playable +
                     " world=" + pin.root.position.ToString("F2");
            }
            return s;
        }
    }
}
