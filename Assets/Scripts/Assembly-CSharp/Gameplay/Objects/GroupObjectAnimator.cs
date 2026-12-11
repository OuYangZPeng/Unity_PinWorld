using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utilities.Math;
using Utils;

namespace Gameplay.Objects
{
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class GroupObjectAnimator : BaseObjectAnimator, IPrebakeHandler
#else
	public class GroupObjectAnimator : BaseObjectAnimator
#endif
	{
		[CompilerGenerated]
		private sealed class _003CDelayedTapCoroutine_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GroupObjectAnimator _003C_003E4__this;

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
			public _003CDelayedTapCoroutine_003Ed__23(int _003C_003E1__state)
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

		[Min(0f)]
		[SerializeField]
		protected float _tapCooldown;

		[SerializeField]
		private Transform _waitForPlaceObjectContainer;

		[SerializeField]
		private BaseObjectAnimator[] _animators;

		[SerializeField]
		private ObjectPart[] _customObjectsForWaitPlace;

		[HideInInspector]
		[SerializeField]
		private ObjectPart[] _waitForPlaceObjects;

		public readonly Message m_onTap;

		public readonly Message m_onStartHover;

		private bool _allPlaced;

		private float _prevTapTime;

		private int _placedFrame;

		private readonly RandomShuffler _randomShuffler;

		public Transform m_waitForPlaceObjectContainer
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override bool m_allPlaced => false;

		protected virtual void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnObjectPlace(ObjectPart part, bool playWithSoundAndAnim)
		{
		}

		private bool CheckAllPlaced()
		{
			return false;
		}

		public override void OnTap(Vector3 hitPoint)
		{
		}

		public override void OnHoverStart()
		{
		}

		public void DelayedOneFrameTap()
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedTapCoroutine_003Ed__23))]
		private IEnumerator DelayedTapCoroutine()
		{
			return null;
		}

		public void OnPrebake()
		{
		}
	}
}
