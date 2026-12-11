using UnityEngine;

namespace PinWorld.Demo
{
    /// <summary>
    /// 吉萨关：拖动镜台旋转镜面，把光束折进墓室的门；对准后光一点点积满，
    /// 石门与墓室内部被照亮。机制是“转角度对准”，不是拖物件入槽。
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PinWorldDemoLightPath : PinWorldDemoLevelBase
    {
        [Header("关卡数据（由场景构建器写入）")]
        public Transform lightSource;
        public Transform mirrorPivot;
        public Transform doorTarget;
        public Renderer doorRenderer;
        public Renderer[] tombRenderers = new Renderer[0];
        public Renderer sunStone;

        [Header("参数")]
        public float startYaw = -40f;
        public float degreesPerPixel = 0.25f;
        public float doorRadius = 0.85f;
        public float chargeTime = 2.2f;
        public float loseSpeed = 1.6f;
        public Color beamColor = new Color(1f, 0.93f, 0.62f);
        public Color beamCalm = new Color(0.72f, 0.78f, 0.82f);
        public Color gold = new Color(0.95f, 0.74f, 0.30f);
        public Color stoneGrey = new Color(0.55f, 0.53f, 0.50f);

        float _yaw;
        float _charge;
        float _miss;
        bool _aligned;

        Transform _beamA;
        Transform _beamB;

        int _drag = -1;
        float _startYaw;
        Vector3 _pressScreen;

        protected override float Progress
        {
            get { return Mathf.Clamp01(0.2f * (_aligned ? 1f : 0f) + 0.8f * _charge); }
        }

        protected override string Objective
        {
            get { return "拖动镜台转动镜面，把光折进墓室的门"; }
        }

        protected override string CounterText
        {
            get { return _aligned ? "对准了 · 光照 " + Mathf.RoundToInt(_charge * 100f) + "%" : "还没对准（偏差 " + _miss.ToString("F1") + "）"; }
        }

        protected override string Hint
        {
            get
            {
                if (_drag >= 0) return "左右拖动，光束会跟着转";
                if (_aligned) return "别松手太早，让光在墓室里积满";
                return "左键按住镜台左右拖 · 右键转视角 · Esc 返回地球";
            }
        }

        protected override bool IsDragging { get { return _drag >= 0; } }

        protected override void OnLevelReady()
        {
            _yaw = startYaw;
            BuildBeams();
            ApplyMirror();
            Paint(0f);
        }

        void BuildBeams()
        {
            _beamA = MakeBeam("Beam_In");
            _beamB = MakeBeam("Beam_Out");
        }

        Transform MakeBeam(string name)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            Destroy(go.GetComponent<Collider>());
            PinWorldDemoTint.Set(go.transform, beamCalm, 0.6f);
            return go.transform;
        }

        void ApplyMirror()
        {
            if (mirrorPivot != null) mirrorPivot.localRotation = Quaternion.Euler(0f, _yaw, 0f);
        }

        protected override void OnLevelUpdate(float dt)
        {
            HandleInput();
            ApplyMirror();
            EvaluateBeam();
            UpdateCharge(dt);
            UpdateBeams();
            Paint(_charge);
            if (_charge >= 0.999f) CompleteLevel();
        }

        void HandleInput()
        {
            if (Input.GetMouseButtonDown(0)) BeginDrag(Input.mousePosition);
            else if (_drag >= 0 && Input.GetMouseButton(0)) MoveDrag(Input.mousePosition);
            else if (_drag >= 0 && Input.GetMouseButtonUp(0)) EndDrag();
        }

        public bool BeginDrag(Vector3 screenPos)
        {
            if (viewCamera == null || mirrorPivot == null) return false;
            Ray ray = viewCamera.ScreenPointToRay(screenPos);
            if (!Physics.Raycast(ray, out RaycastHit hit, 200f)) return false;
            if (hit.transform != mirrorPivot && !hit.transform.IsChildOf(mirrorPivot)) return false;

            _drag = 0;
            _startYaw = _yaw;
            _pressScreen = screenPos;
            return true;
        }

        /// <summary>横向拖拽 = 转镜面。用「像素 -> 角度」的固定比例，手感稳定可控。</summary>
        public void MoveDrag(Vector3 screenPos)
        {
            if (_drag < 0 || mirrorPivot == null) return;
            float dx = screenPos.x - _pressScreen.x;
            _yaw = _startYaw + dx * degreesPerPixel;
            ApplyMirror();
        }

        public void EndDrag() { _drag = -1; }

        // ---------- 光束 ----------

        void EvaluateBeam()
        {
            if (lightSource == null || mirrorPivot == null || doorTarget == null) return;

            Vector3 mirror = mirrorPivot.position;
            Vector3 incoming = (mirror - lightSource.position).normalized;
            Vector3 normal = mirrorPivot.forward;
            Vector3 outgoing = Vector3.Reflect(incoming, normal);

            Vector3 toDoor = doorTarget.position - mirror;
            bool forward = Vector3.Dot(outgoing, toDoor) > 0f;

            Vector3 closest = mirror + outgoing * Mathf.Max(0f, Vector3.Dot(toDoor, outgoing));
            _miss = forward ? Vector3.Distance(closest, doorTarget.position) : 99f;
            _aligned = forward && _miss <= doorRadius;
        }

        void UpdateCharge(float dt)
        {
            if (_aligned) _charge = Mathf.MoveTowards(_charge, 1f, dt / Mathf.Max(0.05f, chargeTime));
            else _charge = Mathf.MoveTowards(_charge, 0f, dt / Mathf.Max(0.05f, loseSpeed));
        }

        void UpdateBeams()
        {
            if (lightSource == null || mirrorPivot == null || doorTarget == null) return;

            Vector3 mirror = mirrorPivot.position;
            Vector3 normal = mirrorPivot.forward;
            Vector3 incoming = (mirror - lightSource.position).normalized;
            Vector3 outgoing = Vector3.Reflect(incoming, normal);
            Vector3 end = _aligned ? doorTarget.position : mirror + outgoing * 14f;

            Color c = _aligned ? beamColor : beamCalm;
            float glow = _aligned ? 1.1f : 0.35f;
            PlaceBeam(_beamA, lightSource.position, mirror, c, glow);
            PlaceBeam(_beamB, mirror, end, c, glow);
        }

        void PlaceBeam(Transform beam, Vector3 from, Vector3 to, Color color, float glow)
        {
            if (beam == null) return;
            Vector3 delta = to - from;
            float len = delta.magnitude;
            if (len < 0.01f) { beam.gameObject.SetActive(false); return; }

            beam.gameObject.SetActive(true);
            beam.position = from + delta * 0.5f;
            beam.rotation = Quaternion.FromToRotation(Vector3.up, delta);
            beam.localScale = new Vector3(0.09f, len * 0.5f, 0.09f);
            PinWorldDemoTint.Set(beam, color, glow);
        }

        void Paint(float t)
        {
            if (doorRenderer != null)
                PinWorldDemoTint.Set(doorRenderer, Color.Lerp(stoneGrey, gold, t), 0.15f + 0.9f * t);

            for (int i = 0; i < tombRenderers.Length; i++)
            {
                if (tombRenderers[i] == null) continue;
                float inner = Mathf.Clamp01((t - 0.15f) / 0.85f);
                PinWorldDemoTint.Set(tombRenderers[i], Color.Lerp(stoneGrey, gold, inner * 0.85f), 1.1f * inner);
            }

            if (sunStone != null)
                PinWorldDemoTint.Set(sunStone, Color.Lerp(stoneGrey, gold, t * 0.7f), 0.2f + 0.5f * t);

            if (lightSource != null)
                PinWorldDemoTint.Set(lightSource, beamColor, 0.9f + 0.3f * Mathf.Sin(Time.time * 3f));
        }

        protected override void DrawLevelGUI(float width)
        {
            var style = new GUIStyle(GUI.skin.label) { fontSize = 12 };
            GUILayout.Space(4f);
            GUILayout.Label("光束偏差 " + (_miss > 90f ? "—" : _miss.ToString("F2")) +
                            (_aligned ? "（已对准，保持住）" : "（需要更靠近门口）"), style);
        }

        public override string DebugState()
        {
            return base.DebugState() + " yaw=" + _yaw.ToString("F1") +
                   " aligned=" + _aligned + " miss=" + _miss.ToString("F2") +
                   " charge=" + Mathf.RoundToInt(_charge * 100f) + "%";
        }

        /// <summary>扫描一圈，把镜面转到最接近门口的角度（模拟玩家对准）。</summary>
        public override string DebugSolveStep()
        {
            if (mirrorPivot == null || doorTarget == null) return "missing mirror/door";

            float bestYaw = _yaw;
            float bestMiss = float.MaxValue;
            for (float y = -180f; y <= 180f; y += 0.5f)
            {
                _yaw = y;
                mirrorPivot.localRotation = Quaternion.Euler(0f, y, 0f);
                EvaluateBeam();
                if (_miss < bestMiss) { bestMiss = _miss; bestYaw = y; }
            }

            _yaw = bestYaw;
            ApplyMirror();
            EvaluateBeam();
            return "aimed yaw=" + _yaw.ToString("F1") + " miss=" + _miss.ToString("F2") + " aligned=" + _aligned;
        }
    }
}
