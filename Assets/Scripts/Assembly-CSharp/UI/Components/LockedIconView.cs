using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace UI.Components
{
	public class LockedIconView : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CAnimProcess_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LockedIconView _003C_003E4__this;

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
			public _003CAnimProcess_003Ed__10(int _003C_003E1__state)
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
		private Transform _scalableObject;

		[SerializeField]
		private Renderer _renderer;

		[SerializeField]
		private float _targetScale;

		[SerializeField]
		private Color _targetColor;

		[Min(0f)]
		[SerializeField]
		private float _animationDuration;

		[SerializeField]
		private AnimationCurve _alphaCurve;

		[SerializeField]
		private AnimationCurve _scaleCurve;

		private bool _animStarted;

		private void OnDisable()
		{
		}

		public void StartUnlockAnimAndDestroy()
		{
		}

		[IteratorStateMachine(typeof(_003CAnimProcess_003Ed__10))]
		private IEnumerator AnimProcess()
		{
			return null;
		}
	}
}
