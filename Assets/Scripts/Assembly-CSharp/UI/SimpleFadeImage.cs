using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	public class SimpleFadeImage : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CFadeProcess_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SimpleFadeImage _003C_003E4__this;

			public Color color;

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
			public _003CFadeProcess_003Ed__18(int _003C_003E1__state)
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

		[Min(0.0001f)]
		[SerializeField]
		private float _duration;

		[SerializeField]
		private CurveScriptableObject _curve;

		private PauseStateController _pauseStateController;

		private bool _isFading;

		public float m_duration
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Color m_imageColor
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public bool m_isFading => false;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void Fade(Color color, Action onComplete = null)
		{
		}

		public void Fade(Action onComplete = null)
		{
		}

		private void Fade_internal(Color color, Action onComplete = null)
		{
		}

		[IteratorStateMachine(typeof(_003CFadeProcess_003Ed__18))]
		private IEnumerator FadeProcess(Color color, Action onComplete)
		{
			return null;
		}

		private static float ClampedDT()
		{
			return 0f;
		}
	}
}
