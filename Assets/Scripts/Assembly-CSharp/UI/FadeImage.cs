using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	public class FadeImage : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CFadeProcess_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public bool blockInput;

			public FadeImage _003C_003E4__this;

			public Color color;

			public bool disableObjectOnComplete;

			public Action onComplete;

			private float _003Ct_003E5__2;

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
			public _003CFadeProcess_003Ed__15(int _003C_003E1__state)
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
		private Image _image;

		[SerializeField]
		private bool _fadeOnAwake;

		[SerializeField]
		private bool _disableObjectOnComplete;

		[SerializeField]
		private CurveScriptableObject _curve;

		[Min(0.0001f)]
		[SerializeField]
		private float _duration;

		private bool _isFading;

		public Color m_imageColor => default;

		public bool m_isFading => false;

		private void Awake()
		{
		}

		private void OnDisable()
		{
		}

		public void Fade(bool blockInput, Color color, Action onComplete = null, bool disableObjectOnComplete = true)
		{
		}

		public void Fade(bool blockInput, Action onComplete = null, bool disableObjectOnComplete = true)
		{
		}

		private void Fade_internal(bool blockInput, Color color, Action onComplete = null, bool disableObjectOnComplete = true)
		{
		}

		[IteratorStateMachine(typeof(_003CFadeProcess_003Ed__15))]
		private IEnumerator FadeProcess(bool blockInput, Color color, Action onComplete, bool disableObjectOnComplete)
		{
			return null;
		}

		private static float ClampedDT()
		{
			return 0f;
		}
	}
}
