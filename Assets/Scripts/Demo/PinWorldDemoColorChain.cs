using System.Collections.Generic;
using UnityEngine;

namespace PinWorld.Demo
{
    /// <summary>
    /// 富士山关：把 3 件物件放进同色凹槽，颜料各自沿一条水道流向五重塔，
    /// 三条颜色链在塔前汇合，整片山景从灰变彩。
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PinWorldDemoColorChain : PinWorldDemoLevelBase
    {
        [Header("关卡数据（由场景构建器写入）")]
        public Transform[] sockets = new Transform[0];
        public Transform[] pieces = new Transform[0];
        public Transform[] channelRoots = new Transform[0];
        public Renderer[] sinkRenderers = new Renderer[0];

        [Header("配色")]
        public Color[] palette =
        {
            new Color(0.32f, 0.62f, 0.95f),
            new Color(0.85f, 0.36f, 0.52f),
            new Color(0.96f, 0.66f, 0.22f),
        };
        public string[] pieceNames = { "方块", "球体", "圆柱" };
        public Color pieceGrey = new Color(0.60f, 0.60f, 0.63f);
        public Color channelGrey = new Color(0.40f, 0.46f, 0.52f);

        [Header("手感")]
        public float snapRadius = 2.0f;
        public float pigmentSpeed = 5.5f;
        public float sinkGlow = 0.9f;

        sealed class Pigment
        {
            public GameObject go;
            public List<Transform> path;
            public int next;
            public int chain;
            public Color color;
        }

        readonly List<Pigment> _pigments = new List<Pigment>();
        readonly List<List<Transform>> _chainNodes = new List<List<Transform>>();
        readonly List<List<Renderer>> _chainRenderers = new List<List<Renderer>>();
        readonly List<List<Color>> _chainColors = new List<List<Color>>();
        readonly List<List<bool>> _chainColored = new List<List<bool>>();

        bool[] _placed = new bool[0];
        int _placedCount;
        int _runsDone;
        int _coloredSegments;
        int _totalSegments;

        int _dragIndex = -1;
        int _hoverIndex = -1;
        int _shakeSocket = -1;
        float _shakeUntil;
        Vector3 _dragOffset;

        protected override float Progress
        {
            get
            {
                float place = pieces.Length == 0 ? 0f : (float)_placedCount / pieces.Length;
                float seg = _totalSegments == 0 ? 0f : (float)_coloredSegments / _totalSegments;
                float run = pieces.Length == 0 ? 0f : (float)_runsDone / pieces.Length;
                return Mathf.Clamp01(0.30f * place + 0.30f * seg + 0.40f * run);
            }
        }

        protected override string Objective
        {
            get { return "把物件拖进同色凹槽，颜料会顺着水道流向塔顶"; }
        }

        protected override string CounterText
        {
            get { return "入位 " + _placedCount + "/" + pieces.Length + " · 颜料抵达 " + _runsDone + "/" + pieces.Length; }
        }

        protected override string Hint
        {
            get
            {
                if (_dragIndex >= 0) return "拖到「" + PieceLabel(_dragIndex) + "」颜色的凹槽上再松手";
                if (_runsDone > 0 && _runsDone < pieces.Length) return "颜料正在山间流动，等它抵达塔顶";
                return "左键拖动物件 · 右键转视角 · 滚轮缩放 · Esc 返回地球";
            }
        }

        protected override bool IsDragging { get { return _dragIndex >= 0; } }

        public bool[] Placed { get { return _placed; } }

        protected override void OnLevelReady()
        {
            if (sockets == null) sockets = new Transform[0];
            if (pieces == null) pieces = new Transform[0];
            if (channelRoots == null) channelRoots = new Transform[0];

            BuildDragState();
            BuildChains();
            PaintBase();

            // 相机往关卡中心收一点，保证物件与塔同时在画面里
            if (viewCamera != null)
            {
                pivot = new Vector3(1.2f, 0.6f, 5.2f);
                UpdateCameraTransform();
            }
        }

        void BuildDragState()
        {
            _placed = new bool[pieces.Length];
            _home = new Vector3[pieces.Length];
            for (int i = 0; i < pieces.Length; i++)
                if (pieces[i] != null) _home[i] = pieces[i].position;
            _placedCount = 0;
            _runsDone = 0;
            _coloredSegments = 0;
        }

        Vector3[] _home = new Vector3[0];

        void BuildChains()
        {
            _chainNodes.Clear();
            _chainRenderers.Clear();
            _chainColors.Clear();
            _chainColored.Clear();
            _totalSegments = 0;

            for (int c = 0; c < channelRoots.Length; c++)
            {
                var nodes = new List<Transform>();
                var renderers = new List<Renderer>();
                var colors = new List<Color>();
                var colored = new List<bool>();

                Transform root = channelRoots[c];
                if (root != null)
                {
                    for (int i = 0; i < root.childCount; i++)
                    {
                        Transform child = root.GetChild(i);
                        nodes.Add(child);
                        renderers.Add(child.GetComponent<Renderer>());
                        colors.Add(channelGrey);
                        colored.Add(false);
                    }
                }

                _chainNodes.Add(nodes);
                _chainRenderers.Add(renderers);
                _chainColors.Add(colors);
                _chainColored.Add(colored);
                _totalSegments += nodes.Count;
            }
        }

        Color PaletteAt(int index)
        {
            if (palette == null || palette.Length == 0) return Color.white;
            return palette[index % palette.Length];
        }

        string PieceLabel(int index)
        {
            string shape = pieceNames != null && index < pieceNames.Length ? pieceNames[index] : "物件";
            return HexName(PaletteAt(index)) + shape;
        }

        static string HexName(Color c)
        {
            if (c.r > 0.75f && c.g < 0.55f) return "红色";
            if (c.b > 0.7f && c.r < 0.5f) return "蓝色";
            if (c.g > 0.55f && c.r > 0.75f) return "黄色";
            return "彩色";
        }

        void PaintBase()
        {
            for (int i = 0; i < pieces.Length; i++)
            {
                if (pieces[i] == null) continue;
                PinWorldDemoTint.Set(pieces[i], PaletteAt(i), 0.22f);
            }

            for (int i = 0; i < sockets.Length; i++)
            {
                if (sockets[i] == null) continue;
                Transform ring = sockets[i].Find("Ring");
                if (ring != null) PinWorldDemoTint.Set(ring, PaletteAt(i), 0.15f);
            }

            for (int c = 0; c < _chainRenderers.Count; c++)
                for (int i = 0; i < _chainRenderers[c].Count; i++)
                    PinWorldDemoTint.Set(_chainRenderers[c][i], channelGrey, 0f);

            for (int i = 0; i < sinkRenderers.Length; i++)
                PinWorldDemoTint.Set(sinkRenderers[i], grey, 0f);
        }

        protected override void OnLevelUpdate(float dt)
        {
            HandleHover();
            HandleInput();
            StepPigments(dt);
            UpdateSink();
            AnimateShake(dt);
        }

        // ---------- 悬停与拖拽 ----------

        void HandleHover()
        {
            if (_dragIndex >= 0 || viewCamera == null) { _hoverIndex = -1; return; }
            int idx = PickPiece(Input.mousePosition);
            if (idx == _hoverIndex) return;

            if (_hoverIndex >= 0 && pieces[_hoverIndex] != null && !_placed[_hoverIndex])
                PinWorldDemoTint.Set(pieces[_hoverIndex], PaletteAt(_hoverIndex), 0.22f);

            _hoverIndex = idx;
            if (_hoverIndex >= 0)
                PinWorldDemoTint.Set(pieces[_hoverIndex], Color.Lerp(PaletteAt(_hoverIndex), Color.white, 0.35f), 0.6f);
        }

        void HandleInput()
        {
            if (Input.GetMouseButtonDown(0))
                BeginDrag(Input.mousePosition);

            if (_dragIndex >= 0 && Input.GetMouseButton(0))
                MoveDrag(Input.mousePosition);

            if (_dragIndex >= 0 && Input.GetMouseButtonUp(0))
                EndDrag();
        }

        /// <summary>开始拖拽（真实鼠标与自动化都走这条路）。</summary>
        public bool BeginDrag(Vector3 screenPos)
        {
            int idx = PickPiece(screenPos);
            if (idx < 0) return false;

            _dragIndex = idx;
            _hoverIndex = -1;

            Ray ray = viewCamera.ScreenPointToRay(screenPos);
            var plane = new Plane(Vector3.up, new Vector3(0f, pieces[idx].position.y, 0f));
            if (plane.Raycast(ray, out float enter))
            {
                _dragOffset = pieces[idx].position - ray.GetPoint(enter);
                _dragOffset.y = 0f;
            }

            PinWorldDemoTint.Set(pieces[idx], Color.Lerp(PaletteAt(idx), Color.white, 0.4f), 0.75f);
            HighlightMatchingSocket(idx, 1f);
            Toast("放到同色凹槽：" + PieceLabel(idx), 1.6f);
            return true;
        }

        public void MoveDrag(Vector3 screenPos)
        {
            if (_dragIndex < 0 || viewCamera == null) return;

            Ray ray = viewCamera.ScreenPointToRay(screenPos);
            Transform piece = pieces[_dragIndex];
            var plane = new Plane(Vector3.up, new Vector3(0f, piece.position.y, 0f));
            if (plane.Raycast(ray, out float enter))
            {
                Vector3 p = ray.GetPoint(enter) + _dragOffset;
                p.y = piece.position.y;
                piece.position = p;
            }
        }

        public void EndDrag()
        {
            if (_dragIndex < 0) return;

            int idx = _dragIndex;
            _dragIndex = -1;
            ClearSocketHighlight(idx);

            Vector3 pos = pieces[idx].position;
            int socket = IndexOfSocketNear(pos);

            if (socket == idx)
            {
                Place(idx);
                return;
            }

            if (socket >= 0)
            {
                pieces[idx].position = _home[idx];
                PinWorldDemoTint.Set(pieces[idx], PaletteAt(idx), 0.22f);
                _shakeSocket = socket;
                _shakeUntil = Time.time + 0.6f;
                Toast("这块是" + PieceLabel(idx) + "，要找" + HexName(PaletteAt(socket)) + "的凹槽", 2.2f);
                return;
            }

            pieces[idx].position = _home[idx];
            PinWorldDemoTint.Set(pieces[idx], PaletteAt(idx), 0.22f);
        }

        int PickPiece(Vector3 screenPos)
        {
            if (viewCamera == null) return -1;
            Ray ray = viewCamera.ScreenPointToRay(screenPos);
            RaycastHit[] hits = Physics.RaycastAll(ray, 200f);
            for (int h = 0; h < hits.Length; h++)
            {
                int idx = IndexOfPiece(hits[h].transform);
                if (idx < 0 || _placed[idx]) continue;
                return idx;
            }
            return -1;
        }

        int IndexOfPiece(Transform t)
        {
            for (int i = 0; i < pieces.Length; i++)
            {
                if (pieces[i] == null) continue;
                if (t == pieces[i] || t.IsChildOf(pieces[i])) return i;
            }
            return -1;
        }

        int IndexOfSocketNear(Vector3 worldPos)
        {
            int best = -1;
            float bestSqr = snapRadius * snapRadius;
            for (int i = 0; i < sockets.Length; i++)
            {
                if (sockets[i] == null) continue;
                Vector3 a = sockets[i].position; a.y = 0f;
                Vector3 b = worldPos; b.y = 0f;
                float d = (a - b).sqrMagnitude;
                if (d < bestSqr) { bestSqr = d; best = i; }
            }
            return best;
        }

        void HighlightMatchingSocket(int pieceIndex, float strength)
        {
            if (pieceIndex >= sockets.Length || sockets[pieceIndex] == null) return;
            Transform ring = sockets[pieceIndex].Find("Ring");
            PinWorldDemoTint.Set(ring, Color.Lerp(PaletteAt(pieceIndex), Color.white, 0.5f), strength);
        }

        void ClearSocketHighlight(int pieceIndex)
        {
            if (pieceIndex < 0 || pieceIndex >= sockets.Length || sockets[pieceIndex] == null) return;
            Transform ring = sockets[pieceIndex].Find("Ring");
            PinWorldDemoTint.Set(ring, PaletteAt(pieceIndex), 0.15f);
        }

        void AnimateShake(float dt)
        {
            if (_shakeSocket < 0 || Time.time > _shakeUntil)
            {
                if (_shakeSocket >= 0 && Time.time > _shakeUntil)
                {
                    Transform ring = _shakeSocket < sockets.Length && sockets[_shakeSocket] != null
                        ? sockets[_shakeSocket].Find("Ring")
                        : null;
                    PinWorldDemoTint.Set(ring, PaletteAt(_shakeSocket), 0.15f);
                    _shakeSocket = -1;
                }
                return;
            }

            Transform bad = sockets[_shakeSocket] != null ? sockets[_shakeSocket].Find("Ring") : null;
            PinWorldDemoTint.Set(bad, Color.Lerp(Color.red, Color.white, Mathf.PingPong(Time.time * 12f, 1f)), 0.8f);
        }

        void Place(int pieceIndex)
        {
            if (pieceIndex < 0 || pieceIndex >= pieces.Length || _placed[pieceIndex]) return;

            Transform piece = pieces[pieceIndex];
            Transform socket = pieceIndex < sockets.Length ? sockets[pieceIndex] : null;
            if (piece == null || socket == null) return;

            piece.position = socket.position;
            _placed[pieceIndex] = true;
            _placedCount++;
            PinWorldDemoTint.Set(piece, PaletteAt(pieceIndex), 0.35f);
            ClearSocketHighlight(pieceIndex);

            LaunchPigment(pieceIndex);
            Toast("颜料开始流动 ……", 1.6f);
        }

        // ---------- 颜料 ----------

        void LaunchPigment(int pieceIndex)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "Pigment_" + pieceIndex;
            go.transform.localScale = Vector3.one * 0.38f;
            Destroy(go.GetComponent<Collider>());

            Color c = PaletteAt(pieceIndex);
            PinWorldDemoTint.Set(go.transform, c, 0.8f);

            var path = new List<Transform>();
            if (pieceIndex < sockets.Length && sockets[pieceIndex] != null) path.Add(sockets[pieceIndex]);
            if (pieceIndex < _chainNodes.Count) path.AddRange(_chainNodes[pieceIndex]);

            if (path.Count == 0) { Destroy(go); return; }
            go.transform.position = path[0].position;
            _pigments.Add(new Pigment { go = go, path = path, next = 1, chain = pieceIndex, color = c });
        }

        void StepPigments(float dt)
        {
            for (int i = _pigments.Count - 1; i >= 0; i--)
            {
                var pig = _pigments[i];
                if (pig.go == null || pig.path == null) { _pigments.RemoveAt(i); continue; }

                if (pig.next >= pig.path.Count)
                {
                    Destroy(pig.go);
                    _pigments.RemoveAt(i);
                    _runsDone++;
                    UpdateSink();
                    if (_runsDone >= pieces.Length) CompleteLevel();
                    continue;
                }

                Transform target = pig.path[pig.next];
                if (target == null) { pig.next++; continue; }

                Vector3 goal = target.position;
                Vector3 pos = pig.go.transform.position;
                float step = pigmentSpeed * dt;
                if ((goal - pos).sqrMagnitude <= step * step)
                {
                    pig.go.transform.position = goal;
                    ColorSegment(pig, pig.next - 1);
                    pig.next++;
                }
                else
                {
                    pig.go.transform.position = Vector3.MoveTowards(pos, goal, step);
                }
            }
        }

        void ColorSegment(Pigment pig, int nodeIndex)
        {
            int chain = pig.chain;
            if (chain < 0 || chain >= _chainRenderers.Count) return;
            if (nodeIndex < 0 || nodeIndex >= _chainRenderers[chain].Count) return;

            var colors = _chainColors[chain];
            var colored = _chainColored[chain];
            colors[nodeIndex] = Color.Lerp(colors[nodeIndex], pig.color, 0.75f);
            PinWorldDemoTint.Set(_chainRenderers[chain][nodeIndex], colors[nodeIndex], 0.5f);

            if (!colored[nodeIndex])
            {
                colored[nodeIndex] = true;
                _coloredSegments++;
            }
        }

        /// <summary>汇点：已抵达的颜色求平均；未抵达时轻微呼吸。</summary>
        void UpdateSink()
        {
            Color blend = Color.black;
            int n = 0;
            for (int i = 0; i < pieces.Length; i++)
            {
                if (!_placed[i]) continue;
                blend += PaletteAt(i);
                n++;
            }
            if (n > 0) blend /= n;

            float t = pieces.Length == 0 ? 1f : Mathf.Clamp01((float)_runsDone / pieces.Length);
            Color c = Color.Lerp(grey, blend, t);
            float glow = t >= 1f ? sinkGlow : 0.16f + 0.10f * Mathf.Sin(Time.time * 2.4f);
            for (int i = 0; i < sinkRenderers.Length; i++)
                PinWorldDemoTint.Set(sinkRenderers[i], c, glow);
        }

        // ---------- HUD 附加 ----------

        protected override void DrawLevelGUI(float width)
        {
            var style = new GUIStyle(GUI.skin.label) { fontSize = 12 };
            GUILayout.Space(4f);
            GUILayout.Label("目标颜色", style);

            GUILayout.BeginHorizontal();
            for (int i = 0; i < pieces.Length; i++)
            {
                var prev = GUI.color;
                GUI.color = _placed[i] ? Color.Lerp(PaletteAt(i), Color.white, 0.2f) : PaletteAt(i);
                GUI.DrawTexture(GUILayoutUtility.GetRect(26f, 16f), Texture2D.whiteTexture);
                GUI.color = prev;
                GUILayout.Space(4f);
                GUILayout.Label(_placed[i] ? "入位" : PieceLabel(i), style);
                GUILayout.Space(10f);
            }
            GUILayout.EndHorizontal();
        }

        // ---------- 自动化 ----------

        public override string DebugState()
        {
            return base.DebugState() +
                   " placed=" + _placedCount + "/" + pieces.Length +
                   " runs=" + _runsDone + "/" + pieces.Length +
                   " seg=" + _coloredSegments + "/" + _totalSegments +
                   " pigments=" + _pigments.Count;
        }

        public override string DebugSolveStep()
        {
            for (int i = 0; i < pieces.Length; i++)
            {
                if (pieces[i] == null || _placed[i]) continue;
                Place(i);
                return "placed " + i + " (" + PieceLabel(i) + ")";
            }
            return "all placed";
        }
    }
}
