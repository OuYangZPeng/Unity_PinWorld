using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace UI.Map
{
	public class MapAnimatorGroupActiveSwitcher : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CAnimatorSpeedAnim_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public MapAnimatorGroupActiveSwitcher _003C_003E4__this;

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
			public _003CAnimatorSpeedAnim_003Ed__8(int _003C_003E1__state)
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
		private bool _animateSpeedFromZero;

		[Min(0.0001f)]
		[SerializeField]
		private float _accelerationTime;

		private Animator[] _animators;

		private float _time;

		private int _awakeFrame;

		private void Awake()
		{
		}

		private void Init()
		{
		}

		private void OnEnable()
		{
		}

		[IteratorStateMachine(typeof(_003CAnimatorSpeedAnim_003Ed__8))]
		private IEnumerator AnimatorSpeedAnim()
		{
			return null;
		}

		private void OnDisable()
		{
		}

		public void SetAnimatorsEnable(bool value)
		{
		}
	}
}
