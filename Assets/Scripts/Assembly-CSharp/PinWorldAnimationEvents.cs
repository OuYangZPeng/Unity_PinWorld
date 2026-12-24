using System;
using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
public sealed class PinWorldAnimationEvents : MonoBehaviour
{
    [Serializable]
    private sealed class EventInfo
    {
        public string m_name;
        public UnityEvent m_action;
    }

    [SerializeField] private EventInfo[] _eventInfos = Array.Empty<EventInfo>();

    public void OnAnimationEvent(string eventName)
    {
        foreach (var info in _eventInfos)
        {
            if (string.Equals(info.m_name, eventName, StringComparison.Ordinal))
                info.m_action.Invoke();
        }
    }
}
