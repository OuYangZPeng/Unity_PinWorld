using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace UI
{
	public class ImageLogoView : BaseLogoView
	{
		[CompilerGenerated]
		private sealed class _003CShowProcess_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ImageLogoView _003C_003E4__this;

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
			public _003CShowProcess_003Ed__8(int _003C_003E1__state)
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

		[RequiredField]
		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private float _showDuration;

		[SerializeField]
		private float _hideDuration;

		[SerializeField]
		private float _visibleDuration;

		[SerializeField]
		private AnimationCurve _showCurve;

		[SerializeField]
		private AnimationCurve _hideCurve;

		public override CanvasGroup m_canvasGroup => null;

		[IteratorStateMachine(typeof(_003CShowProcess_003Ed__8))]
		public override IEnumerator ShowProcess()
		{
			return null;
		}
	}
}
