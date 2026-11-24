using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Gameplay;
using Gameplay.Scenes;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UI
{
	public class FadeLevelEnter : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CFadeProcess_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public FadeLevelEnter _003C_003E4__this;

			private Color _003Ccolor_003E5__2;

			private bool _003CfadeText_003E5__3;

			private float _003Ct_003E5__4;

			private bool _003CdeactivatedInput_003E5__5;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CFadeProcess_003Ed__23(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[SerializeField]
		private bool _deactivateOnComplete;

		[SerializeField]
		private GameObject _titleContainer;

		[SerializeField]
		private TextMeshProUGUI _titleLabel;

		[SerializeField]
		private Image _image;

		[Min(0.0001f)]
		[SerializeField]
		private float _showTitleDuration;

		[Min(0f)]
		[SerializeField]
		private float _additionalShowTitleDelay;

		[Min(0.0001f)]
		[SerializeField]
		private float _fadeDuration;

		[SerializeField]
		private CurveScriptableObject _showTextCurve;

		[SerializeField]
		private CurveScriptableObject _imageHideCurve;

		[SerializeField]
		private CurveScriptableObject _titleHideCurve;

		[SerializeField]
		private UnityEvent _onFadeCompletedEvent;

		private SceneLoadSettings _sceneLoadSettings;

		private LevelProgressController _levelProgressController;

		private GameLevelsList _gameLevelsList;

		private static int _Counter;

		private string _inputControllerKey;

		public Color m_imageColor => _image == null ? Color.clear : _image.color;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void SetInputEnabled(bool value)
		{
		}

		private void Start()
		{
			// Restore the serialized, title-free first-room transition only.
			if (gameObject.scene.name == "Level1_Room" && _titleContainer == null && _image != null)
				StartCoroutine(FadeProcess());
		}

		private IEnumerator FadeProcess()
		{
			var color = _image.color;
			float duration = Mathf.Max(0.0001f, _fadeDuration);
			for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
			{
				float t = Mathf.Clamp01(elapsed / duration);
				float alpha = _imageHideCurve != null && _imageHideCurve.m_curve != null
					? _imageHideCurve.m_curve.Evaluate(t) : 1f - t;
				_image.color = new Color(color.r, color.g, color.b, color.a * alpha);
				yield return null;
			}
			_image.color = new Color(color.r, color.g, color.b, 0f);
			_image.raycastTarget = false;
			_onFadeCompletedEvent?.Invoke();
			if (_deactivateOnComplete) gameObject.SetActive(false);
		}

		private static float ClampedDT()
		{
			return 0f;
		}
	}
}
