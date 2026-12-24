using UnityEngine;
using UnityEngine.SceneManagement;

namespace PinWorld.Demo
{
    /// <summary>demo 的场景流转：淡出 -> 切场景 -> 淡入。</summary>
    public sealed class PinWorldDemoFlow : MonoBehaviour
    {
        static PinWorldDemoFlow _inst;

        float _alpha;
        AsyncOperation _pending;
        Texture2D _black;

        public static void Load(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName)) return;
            var inst = Ensure();
            if (inst._pending != null) return;
            inst._pending = SceneManager.LoadSceneAsync(sceneName);
            if (inst._pending != null) inst._pending.allowSceneActivation = false;
        }

        public static PinWorldDemoFlow Ensure()
        {
            if (_inst != null) return _inst;
            var go = new GameObject("[PinWorldDemoFlow]");
            _inst = go.AddComponent<PinWorldDemoFlow>();
            return _inst;
        }

        void Awake()
        {
            if (_inst != null && _inst != this) { Destroy(gameObject); return; }
            _inst = this;
            DontDestroyOnLoad(gameObject);
            _alpha = 1f;
            _black = new Texture2D(1, 1);
            _black.SetPixel(0, 0, Color.white);
            _black.Apply();
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        void OnDestroy()
        {
            if (_inst == this)
            {
                SceneManager.sceneLoaded -= OnSceneLoaded;
                _inst = null;
            }
            if (_pending != null) _pending.allowSceneActivation = true;
            if (_black != null) Destroy(_black);
        }

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode != LoadSceneMode.Single) return;
            _pending = null;
            _alpha = 1f;
        }

        void Update()
        {
            if (_pending != null)
            {
                _alpha = Mathf.MoveTowards(_alpha, 1f, Time.unscaledDeltaTime * 2.4f);
                if (_alpha >= 0.999f && !_pending.allowSceneActivation) _pending.allowSceneActivation = true;
            }
            else if (_alpha > 0f)
            {
                _alpha = Mathf.MoveTowards(_alpha, 0f, Time.unscaledDeltaTime * 1.6f);
            }
        }

        void OnGUI()
        {
            if (_alpha <= 0.002f) return;
            var prev = GUI.color;
            GUI.color = new Color(0.05f, 0.06f, 0.08f, _alpha);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), _black);
            GUI.color = prev;
        }
    }
}
