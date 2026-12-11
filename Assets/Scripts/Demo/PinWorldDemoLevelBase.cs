using UnityEngine;
using UnityEngine.SceneManagement;

namespace PinWorld.Demo
{
    /// <summary>
    /// 把相机视口强制成 16:9（多余部分留黑边）。
    /// 这样无论编辑器 Game 视图被拉成什么形状，画面都不会被压扁/裁成细条。
    /// </summary>
    public static class PinWorldDemoView
    {
        public const float TargetAspect = 16f / 9f;

        public static void Letterbox(Camera cam)
        {
            if (cam == null) return;
            float aspect = (float)Screen.width / Mathf.Max(1, Screen.height);
            if (aspect > TargetAspect)
            {
                float w = TargetAspect / aspect;
                cam.rect = new Rect((1f - w) * 0.5f, 0f, w, 1f);
            }
            else if (aspect < TargetAspect)
            {
                float h = aspect / TargetAspect;
                cam.rect = new Rect(0f, (1f - h) * 0.5f, 1f, h);
            }
            else
            {
                cam.rect = new Rect(0f, 0f, 1f, 1f);
            }
        }
    }

    /// <summary>统一给 demo 里的物体染色（Standard 与 URP 材质都兼容）。</summary>
    public static class PinWorldDemoTint
    {
        public static void Set(Transform t, Color c, float glow)
        {
            if (t == null) return;
            var r = t.GetComponent<Renderer>();
            if (r != null) Set(r, c, glow);
        }

        public static void Set(Renderer r, Color c, float glow)
        {
            if (r == null) return;
            var m = r.material;
            if (m.HasProperty("_Color")) m.color = c;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_EmissionColor"))
            {
                if (glow > 0f) m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", c * Mathf.Max(0f, glow));
            }
        }
    }

    /// <summary>
    /// 三个景点关共用的外壳：相机轨道、世界从灰到彩、HUD、明信片结算、Esc 返回、自测接口。
    /// 子类只需实现“本关机制”：OnLevelReady / OnLevelUpdate / Progress / Objective。
    /// </summary>
    [DisallowMultipleComponent]
    public abstract class PinWorldDemoLevelBase : MonoBehaviour
    {
        public Camera viewCamera;
        public Renderer ground;
        public Light sun;

        [Header("世界配色（灰 -> 彩）")]
        public Color grey = new Color(0.52f, 0.52f, 0.55f);
        public Color worldWarm = new Color(0.74f, 0.66f, 0.52f);
        public Color skyGrey = new Color(0.80f, 0.82f, 0.85f);
        public Color skyBlue = new Color(0.60f, 0.79f, 0.95f);

        [Header("相机")]
        public Vector3 pivot = new Vector3(0f, 0.8f, 4f);
        public float orbitSpeed = 0.22f;
        public float zoomSpeed = 3.5f;
        public float minDistance = 7f;
        public float maxDistance = 30f;

        public bool IsComplete { get; private set; }
        protected DemoLevelInfo Level { get; private set; }

        /// <summary>本关完成度 0..1，决定世界从灰到彩的进度。</summary>
        protected abstract float Progress { get; }
        protected abstract string Objective { get; }
        protected virtual string CounterText { get { return string.Empty; } }
        protected virtual string Hint { get { return Level != null ? Level.hint : string.Empty; } }
        protected virtual bool IsDragging { get { return false; } }
        protected virtual Color Accent { get { return Level != null ? Level.color : Color.white; } }

        protected float _yaw;
        protected float _pitch = 34f;
        protected float _distance = 16f;

        string _toast;
        float _toastUntil;
        float _completeAt = -1f;

        void Awake()
        {
            PinWorldDemoFlow.Ensure();
            if (viewCamera == null) viewCamera = Camera.main;
            if (ground == null)
            {
                var g = GameObject.Find("Ground");
                if (g != null) ground = g.GetComponent<Renderer>();
            }
            if (sun == null) sun = FindObjectOfType<Light>();

            Level = PinWorldDemoLevels.ByScene(SceneManager.GetActiveScene().name);
            SetupCamera();

            OnLevelReady();
            ApplyWorldColor(Progress);
        }

        void SetupCamera()
        {
            if (viewCamera == null) return;
            Vector3 dir = viewCamera.transform.position - pivot;
            _distance = Mathf.Clamp(dir.magnitude, minDistance, maxDistance);
            // 相机位置 = pivot + rot * (0,0,-distance)，所以 yaw 要按 -dir 求解，否则相机会转到景物背面。
            _yaw = Mathf.Atan2(-dir.x, -dir.z) * Mathf.Rad2Deg;
            _pitch = Mathf.Asin(Mathf.Clamp(dir.y / Mathf.Max(0.01f, dir.magnitude), -1f, 1f)) * Mathf.Rad2Deg;
            UpdateCameraTransform();
        }

        protected void UpdateCameraTransform()
        {
            if (viewCamera == null) return;
            Quaternion rot = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 pos = pivot + rot * new Vector3(0f, 0f, -_distance);
            viewCamera.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(pivot - pos, Vector3.up));
        }

        protected virtual void OnLevelReady() { }
        protected virtual void OnLevelUpdate(float dt) { }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                PinWorldDemoFlow.Load(PinWorldDemoLevels.HubScene);
                return;
            }

            if (!IsDragging && (Input.GetMouseButton(1) || Input.GetMouseButton(2)))
            {
                _yaw += Input.GetAxis("Mouse X") * orbitSpeed * 100f;
                _pitch -= Input.GetAxis("Mouse Y") * orbitSpeed * 100f;
                _pitch = Mathf.Clamp(_pitch, 14f, 74f);
            }

            float scroll = Input.mouseScrollDelta.y;
            if (Mathf.Abs(scroll) > 0.01f)
                _distance = Mathf.Clamp(_distance - scroll * zoomSpeed, minDistance, maxDistance);

            OnLevelUpdate(Time.deltaTime);
            ApplyWorldColor(Progress);
            UpdateCameraTransform();
            PinWorldDemoView.Letterbox(viewCamera);
        }

        // ---------- 世界染色 ----------

        protected void ApplyWorldColor(float t)
        {
            t = Mathf.Clamp01(t);
            if (ground != null) PinWorldDemoTint.Set(ground, Color.Lerp(grey, worldWarm, t), 0f);
            if (viewCamera != null) viewCamera.backgroundColor = Color.Lerp(skyGrey, skyBlue, t);
            RenderSettings.ambientLight = Color.Lerp(new Color(0.46f, 0.47f, 0.50f), new Color(0.58f, 0.55f, 0.48f), t);
            if (sun != null) sun.color = Color.Lerp(new Color(0.94f, 0.95f, 1f), new Color(1f, 0.93f, 0.80f), t);
        }

        // ---------- 完成与流转 ----------

        protected void CompleteLevel()
        {
            if (IsComplete) return;
            IsComplete = true;
            _completeAt = Time.unscaledTime;
            if (Level != null) PinWorldDemoLevels.MarkCompleted(Level.id);
            Debug.Log("[PinWorld Demo] 完成关卡：" + (Level != null ? Level.title : name));
        }

        protected DemoLevelInfo NextLevel()
        {
            if (Level == null) return null;
            for (int i = 0; i < PinWorldDemoLevels.All.Length; i++)
            {
                var l = PinWorldDemoLevels.All[i];
                if (!l.playable || l == Level) continue;
                if (!PinWorldDemoLevels.IsCompleted(l.id)) return l;
            }
            return null;
        }

        protected void Toast(string message, float seconds = 2.4f)
        {
            if (string.IsNullOrEmpty(message)) return;
            _toast = message;
            _toastUntil = Time.unscaledTime + seconds;
        }

        protected void LoadLevel(string sceneName)
        {
            PinWorldDemoFlow.Load(sceneName);
        }

        // ---------- HUD ----------

        void OnGUI()
        {
            float s = Mathf.Clamp(Screen.height / 720f, 0.62f, 2.5f);
            var oldMatrix = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));
            float vw = Screen.width / s;
            float vh = Screen.height / s;

            DrawHud(vw, vh);
            DrawToast(vw);
            if (IsComplete && Time.unscaledTime - _completeAt > 0.9f) DrawPostcard(vw, vh);

            GUI.matrix = oldMatrix;
        }

        void DrawHud(float vw, float vh)
        {
            float w = Mathf.Min(420f, vw - 28f);
            var area = new Rect(14f, 14f, w, 236f);
            GUI.Box(area, GUIContent.none);

            var title = new GUIStyle(GUI.skin.label) { fontSize = 19, fontStyle = FontStyle.Bold };
            var body = new GUIStyle(GUI.skin.label) { fontSize = 13 };
            var small = new GUIStyle(GUI.skin.label) { fontSize = 12 };

            GUILayout.BeginArea(new Rect(area.x + 12f, area.y + 8f, w - 24f, area.height - 16f));
            GUILayout.Label(Level != null ? Level.title : "PinWorld Demo", title);
            GUILayout.Label(Objective, body);

            GUILayout.Space(6f);
            Rect bar = GUILayoutUtility.GetRect(w - 28f, 11f);
            GUI.Box(bar, GUIContent.none);
            var prev = GUI.color;
            GUI.color = Accent;
            GUI.DrawTexture(new Rect(bar.x + 2f, bar.y + 2f, (bar.width - 4f) * Mathf.Clamp01(Progress), bar.height - 4f),
                Texture2D.whiteTexture);
            GUI.color = prev;

            GUILayout.Space(4f);
            GUILayout.Label("复原 " + Mathf.RoundToInt(Mathf.Clamp01(Progress) * 100f) + "%" +
                            (string.IsNullOrEmpty(CounterText) ? string.Empty : "　" + CounterText), body);
            GUILayout.Space(4f);
            GUILayout.Label(Hint, small);
            DrawLevelGUI(w - 24f);
            GUILayout.EndArea();

            var tip = new GUIStyle(GUI.skin.label) { fontSize = 11 };
            tip.normal.textColor = new Color(1f, 1f, 1f, 0.7f);
            GUI.Label(new Rect(16f, vh - 30f, 600f, 20f),
                "右键拖动转视角 · 滚轮缩放 · Esc 回到地球", tip);
        }

        protected virtual void DrawLevelGUI(float width) { }

        void DrawToast(float vw)
        {
            if (string.IsNullOrEmpty(_toast) || Time.unscaledTime > _toastUntil) return;
            float w = Mathf.Min(520f, vw - 40f);
            var style = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, fontSize = 14 };
            GUI.Box(new Rect((vw - w) * 0.5f, 64f, w, 34f), _toast, style);
        }

        void DrawPostcard(float vw, float vh)
        {
            GUI.color = new Color(0f, 0f, 0f, 0.45f);
            GUI.DrawTexture(new Rect(0f, 0f, vw, vh), Texture2D.whiteTexture);
            GUI.color = Color.white;

            float w = Mathf.Min(520f, vw - 40f), h = 300f;
            var rect = new Rect((vw - w) * 0.5f, Mathf.Max(40f, (vh - h) * 0.5f), w, h);
            GUI.Box(rect, GUIContent.none);

            var title = new GUIStyle(GUI.skin.label)
            {
                fontSize = 22,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
            };
            var wrap = new GUIStyle(GUI.skin.label) { fontSize = 14, wordWrap = true };

            GUILayout.BeginArea(new Rect(rect.x + 26f, rect.y + 20f, w - 52f, h - 40f));
            GUILayout.Label("这一片世界回到彩色了", title);
            GUILayout.Label(Level != null ? Level.subtitle : string.Empty, wrap);
            GUILayout.Space(12f);
            GUILayout.Label(Level != null ? Level.postcard : string.Empty, wrap);
            GUILayout.Space(14f);

            var next = NextLevel();
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("返回地球", GUILayout.Height(34f))) LoadLevel(PinWorldDemoLevels.HubScene);
            if (next != null && GUILayout.Button("下一站 · " + next.title, GUILayout.Height(34f))) LoadLevel(next.scene);
            GUILayout.EndHorizontal();
            if (GUILayout.Button("再玩一次", GUILayout.Height(28f))) LoadLevel(SceneManager.GetActiveScene().name);
            GUILayout.EndArea();
        }

        // ---------- 自动化验证接口 ----------

        public virtual string DebugState()
        {
            return "level=" + (Level != null ? Level.id : "-") +
                   " progress=" + Mathf.RoundToInt(Mathf.Clamp01(Progress) * 100f) + "%" +
                   " complete=" + IsComplete +
                   " screen=" + Screen.width + "x" + Screen.height;
        }

        public virtual string DebugAdvance(float seconds)
        {
            int steps = Mathf.Clamp(Mathf.RoundToInt(seconds / 0.02f), 1, 3000);
            for (int i = 0; i < steps; i++) OnLevelUpdate(0.02f);
            ApplyWorldColor(Progress);
            return "advanced " + seconds.ToString("F1") + "s | " + DebugState();
        }

        /// <summary>推进一步本关机制（子类实现）。</summary>
        public virtual string DebugSolveStep() { return "no mechanic"; }
    }
}
