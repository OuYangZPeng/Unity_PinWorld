using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Utils
{
    public sealed class BlendToWhiteTextureAnimationGroup : MonoBehaviour
    {
        [Serializable]
        private class BakedTargets
        {
            public BlendToWhiteTexture[] _keys;
        }

        [SerializeField, Range(0f, 1f)] private float _initialBlendFactor;
        [SerializeField] private AnimationCurve _unlockCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        [SerializeField, Min(0f)] private float _unlockDuration = 1f;
        [SerializeField] private BlendToWhiteTexture[] _blendToWhiteTextures;
        [SerializeField] private bool _useChildBlendToWhiteTextures;
        [SerializeField] private BakedTargets _allBlendToWhiteTextures;

        private HashSet<BlendToWhiteTexture> targets;
        private Coroutine animationRoutine;
        public bool m_activated { get; private set; }
        public event Action<BlendToWhiteTextureAnimationGroup> m_onActivated;
        public event Action<BlendToWhiteTextureAnimationGroup> m_onCompleted;

        private void Start()
        {
            if (!m_activated) SetBlendValue(_initialBlendFactor);
        }

        public void StartUnlockAnim()
        {
            if (m_activated) return;
            if (!isActiveAndEnabled || _unlockDuration <= 0f)
            {
                UnlockImmediately();
                return;
            }
            m_activated = true;
            animationRoutine = StartCoroutine(UnlockAnimProcess());
            m_onActivated?.Invoke(this);
        }

        public void UnlockImmediately()
        {
            if (m_activated && animationRoutine == null) return;
            if (animationRoutine != null) StopCoroutine(animationRoutine);
            animationRoutine = null;
            bool wasActivated = m_activated;
            m_activated = true;
            SetBlendValue(1f);
            if (!wasActivated) m_onActivated?.Invoke(this);
            m_onCompleted?.Invoke(this);
        }

        private IEnumerator UnlockAnimProcess()
        {
            float duration = _unlockDuration;
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
            {
                float t = elapsed / duration;
                float weight = _unlockCurve == null ? t : _unlockCurve.Evaluate(t);
                SetBlendValue(Mathf.Lerp(_initialBlendFactor, 1f, weight));
                yield return null;
            }
            animationRoutine = null;
            SetBlendValue(1f);
            m_onCompleted?.Invoke(this);
        }

        private void OnDisable()
        {
            if (animationRoutine != null) UnlockImmediately();
        }

        private void SetBlendValue(float value)
        {
            if (targets == null)
            {
                targets = new HashSet<BlendToWhiteTexture>();
                if (_blendToWhiteTextures != null) targets.UnionWith(_blendToWhiteTextures);
                if (_allBlendToWhiteTextures?._keys != null) targets.UnionWith(_allBlendToWhiteTextures._keys);
                if (_useChildBlendToWhiteTextures) targets.UnionWith(GetComponentsInChildren<BlendToWhiteTexture>(true));
            }
            foreach (var target in targets)
                if (target != null) target.SetBlendValue(value);
        }
    }
}
