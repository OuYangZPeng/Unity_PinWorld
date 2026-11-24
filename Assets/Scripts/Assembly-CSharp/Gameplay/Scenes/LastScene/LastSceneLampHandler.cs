using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Gameplay.Scenes.LastScene
{
	public class LastSceneLampHandler : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CActivateLightCoroutine_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LastSceneLampHandler _003C_003E4__this;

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
			public _003CActivateLightCoroutine_003Ed__8(int _003C_003E1__state)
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
		private Light _light;

		[SerializeField]
		private float _animDuration;

		[SerializeField]
		private AnimationCurve _intensityCurve;

		private bool _placed;

		private float? _lightTargetIntensity;

		private void Awake()
		{
		}

		private void OnDisable()
		{
		}

		public void OnPlaced()
		{
		}

		[IteratorStateMachine(typeof(_003CActivateLightCoroutine_003Ed__8))]
		private IEnumerator ActivateLightCoroutine()
		{
			return null;
		}
	}
}
