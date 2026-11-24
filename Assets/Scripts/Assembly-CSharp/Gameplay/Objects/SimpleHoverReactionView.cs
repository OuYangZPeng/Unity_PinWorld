using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Configs;
using UnityEngine;

namespace Gameplay.Objects
{
	public class SimpleHoverReactionView : BaseHoverReactionView
	{
		[CompilerGenerated]
		private sealed class _003CShowProcess_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SimpleHoverReactionView _003C_003E4__this;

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
			public _003CShowProcess_003Ed__11(int _003C_003E1__state)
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
		private Transform _spriteContainer;

		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		[SerializeField]
		private float _animDuration;

		[SerializeField]
		private float _positionDistance;

		[SerializeField]
		private AnimationCurve _curveAlpha;

		[SerializeField]
		private AnimationCurve _curvePosY;

		[SerializeField]
		private AnimationCurve _curveScale;

		[SerializeField]
		private bool _rewardPetAchievement;

		private ProjectConfig _projectConfig;

		protected override void OnShowed()
		{
		}

		private void OnDisable()
		{
		}

		[IteratorStateMachine(typeof(_003CShowProcess_003Ed__11))]
		private IEnumerator ShowProcess()
		{
			return null;
		}
	}
}
