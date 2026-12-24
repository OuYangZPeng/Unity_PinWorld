using UnityEngine;
using UnityEngine.Events;

namespace Utils
{
    public sealed class RuntimeObjectsSwitcher : MonoBehaviour
    {
        [SerializeField] private UnityEvent _onRun;
        [SerializeField] private GameObject[] _objectsToActivate;
        [SerializeField] private GameObject[] _objectsToDeactivate;

        private void Awake()
        {
            SetActive(_objectsToDeactivate, false);
            SetActive(_objectsToActivate, true);
            _onRun?.Invoke();
        }

        private static void SetActive(GameObject[] objects, bool active)
        {
            if (objects == null) return;
            foreach (var target in objects)
                if (target != null) target.SetActive(active);
        }
    }
}
