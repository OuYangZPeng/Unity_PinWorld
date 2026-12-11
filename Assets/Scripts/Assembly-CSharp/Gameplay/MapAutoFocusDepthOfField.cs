using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UI.Map;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gameplay
{
#if PINWORLD_ENABLE_URP_RENDERGRAPH
	[RequireComponent(typeof(Volume))]
#endif
	public class MapAutoFocusDepthOfField : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CTransitionToOtherPoint_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public MapAutoFocusDepthOfField _003C_003E4__this;

			public MapDOFPoint focusPoint;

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
			public _003CTransitionToOtherPoint_003Ed__18(int _003C_003E1__state)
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
		private MapDOFPoint _defaultFocusPoint;

		[SerializeField]
		private MapDOFPoint _focusPoint;

		[SerializeField]
		private Camera _camera;

		[Min(0f)]
		[SerializeField]
		private float _transitionDuration;

		[SerializeField]
		private AnimationCurve _transitionCurve;

#if PINWORLD_ENABLE_URP_RENDERGRAPH
		private Volume _volume;
#endif

#if PINWORLD_ENABLE_URP_RENDERGRAPH
		private BlurSettings _blurSettings;
#endif

		private MapDOFPoint _prevDofPoint;

		private float _prevBlurStrength;

		private float _prevBlurSpread;

		private float _prevSafeZoneScreenRadius;

		private Vector3 _prevViewportFocusPoint;

		private Coroutine _transitionCoroutine;

		private bool _initialized;

		private void Awake()
		{
		}

		private void Init()
		{
		}

		private void OnEnable()
		{
		}

		public void SetDOFPoint(MapDOFPoint mapDofPoint)
		{
		}

		[IteratorStateMachine(typeof(_003CTransitionToOtherPoint_003Ed__18))]
		private IEnumerator TransitionToOtherPoint(MapDOFPoint focusPoint)
		{
			return null;
		}

		private void ApplyDofPoint(MapDOFPoint dofPoint)
		{
		}
	}
}
