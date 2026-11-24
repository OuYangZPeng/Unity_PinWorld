using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityCommon;
using UnityEngine;

namespace Gameplay.Scenes.Lake
{
	public class DraggableObjectsShower : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass11_0
		{
			public Transform t;

			public Vector3 scale;

			public DraggableObjectsShower _003C_003E4__this;

			internal void _003CShowObject_003Eb__0(float progress)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CDelayedDeactivate_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public DraggableObjectsShower _003C_003E4__this;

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
			public _003CDelayedDeactivate_003Ed__8(int _003C_003E1__state)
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
		private sealed class _003CShowObject_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public DraggableObjectsShower _003C_003E4__this;

			public float delay;

			public LevitationOrGravitationObjectBase obj;

			private _003C_003Ec__DisplayClass11_0 _003C_003E8__1;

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
			public _003CShowObject_003Ed__11(int _003C_003E1__state)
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
		private bool _deactivateOnStart;

		[SerializeField]
		private Vector2 _showDelayRandom;

		[SerializeField]
		private float _showDuration;

		[SerializeField]
		private AnimationCurve _showCurve;

		[SerializeField]
		private LevitationOrGravitationObjectBase[] _objects;

		private bool _showed;

		private readonly ManualCoroutineRunner _coroutineRunner;

		private void OnEnable()
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedDeactivate_003Ed__8))]
		private IEnumerator DelayedDeactivate()
		{
			return null;
		}

		private void Update()
		{
		}

		public void Show()
		{
		}

		[IteratorStateMachine(typeof(_003CShowObject_003Ed__11))]
		private IEnumerator ShowObject(LevitationOrGravitationObjectBase obj, float delay)
		{
			return null;
		}
	}
}
