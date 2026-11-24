using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityCommon;
using UnityEngine;

namespace Gameplay.Components
{
	public class AnimateScale : MonoBehaviour
	{
		public enum LoopMode
		{
			Once = 0,
			Infinity = 1
		}

		[CompilerGenerated]
		private sealed class _003CAnimateInfinity_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AnimateScale _003C_003E4__this;

			private float _003Ctime_003E5__2;

			private Transform _003Ct_003E5__3;

			private Vector3 _003CtargetScale_003E5__4;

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
			public _003CAnimateInfinity_003Ed__11(int _003C_003E1__state)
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

		[CompilerGenerated]
		private sealed class _003CAnimateOnce_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AnimateScale _003C_003E4__this;

			private float _003Ctime_003E5__2;

			private Transform _003Ct_003E5__3;

			private Vector3 _003CtargetScale_003E5__4;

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
			public _003CAnimateOnce_003Ed__10(int _003C_003E1__state)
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

		[Min(0.001f)]
		public float m_duration;

		public LoopMode m_loopMode;

		public bool m_useUnscaledTime;

		public AnimationCurve m_animationCurve;

		private readonly ManualCoroutineRunner _coroutineRunner;

		private Vector3? _initialScale;

		private Vector3 _currentScale;

		private void Start()
		{
		}

		private void OnEnable()
		{
		}

		[IteratorStateMachine(typeof(_003CAnimateOnce_003Ed__10))]
		private IEnumerator AnimateOnce()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CAnimateInfinity_003Ed__11))]
		private IEnumerator AnimateInfinity()
		{
			return null;
		}

		private void Update()
		{
		}
	}
}
