using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Utils
{
    [RequireComponent(typeof(Renderer))]
    public sealed class BlendToWhiteTextureUnlockAnimation : BlendToWhiteTexture
    {
        [SerializeField] private AnimationCurve _unlockCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        [SerializeField, Min(0f)] private float _unlockDuration = 1f;
        [SerializeField] private bool _animOnlyOnce;
        [SerializeField] private UnityEvent _onActivated;

        private Coroutine animationRoutine;
        public bool m_activated { get; private set; }
        public event Action<BlendToWhiteTextureUnlockAnimation> m_onActivated;

        public void StartUnlockAnim()
        {
            if (animationRoutine != null || (_animOnlyOnce && m_activated)) return;
            if (!isActiveAndEnabled || _unlockDuration <= 0f)
            {
                UnlockImmediately();
                return;
            }
            SetBlendValue(0f);
            animationRoutine = StartCoroutine(UnlockAnimProcess());
            Activate();
        }

        public void UnlockImmediately()
        {
            OnDisable();
            SetBlendValue(1f);
            if (!m_activated || !_animOnlyOnce) Activate();
        }

        private void Activate()
        {
            m_activated = true;
            _onActivated?.Invoke();
            m_onActivated?.Invoke(this);
        }

        private IEnumerator UnlockAnimProcess()
        {
            float duration = _unlockDuration;
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
            {
                float t = elapsed / duration;
                SetBlendValue(_unlockCurve == null ? t : _unlockCurve.Evaluate(t));
                yield return null;
            }
            animationRoutine = null;
            SetBlendValue(1f);
        }

        private void OnDisable()
        {
            if (animationRoutine == null) return;
            StopCoroutine(animationRoutine);
            animationRoutine = null;
            SetBlendValue(1f);
        }
    }
}
