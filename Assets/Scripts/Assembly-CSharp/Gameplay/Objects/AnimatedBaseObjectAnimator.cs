using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Common;
using UnityEngine;
using Utilities.Math;
using Utils;

namespace Gameplay.Objects
{
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public abstract class AnimatedBaseObjectAnimator : BaseObjectAnimator, IPrebakeHandler
#else
	public abstract class AnimatedBaseObjectAnimator : BaseObjectAnimator
#endif
	{
		public enum CooldownMode
		{
			Manual = 0,
			UseFirst = 1,
			[InspectorName("Use First 90%")]
			UseFirst90Percent = 2,
			[InspectorName("Use First 110%")]
			UseFirst110Percent = 3
		}

		[CompilerGenerated]
		private sealed class _003CDelayedTapCoroutine_003Ed__61 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AnimatedBaseObjectAnimator _003C_003E4__this;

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
			public _003CDelayedTapCoroutine_003Ed__61(int _003C_003E1__state)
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

		[Tooltip("Количество рандомных анимаций для параметра <b>Place</b>.\nЭтот параметр примет случайное число от 1 до указанного значения при постановке объекта")]
		[Min(0f)]
		[SerializeField]
		private int _placeRandomMax;

		[Tooltip("Количество рандомных анимаций для параметра <b>Idle</b>")]
		[Min(0f)]
		[SerializeField]
		private int _idleRandomMax;

		[Tooltip("Количество рандомных анимаций для параметра <b>Tap</b>")]
		[Min(0f)]
		[SerializeField]
		private int _tapRandomMax;

		[Min(0f)]
		[SerializeField]
		protected float _tapCooldown;

		[SerializeField]
		protected CooldownMode _cooldownMode;

		[HideInInspector]
		[SerializeField]
		private ObjectPart _waitForPlaceObject;

		[SerializeField]
		private Transform _waitForPlaceObjectContainer;

		[SerializeField]
		private ObjectPart[] _customObjectsForWaitPlace;

		[HideInInspector]
		[SerializeField]
		private ObjectPart[] _waitForPlaceObjects;

		public readonly Message m_onTap;

		public readonly Message m_onStartHover;

		private Animator _animator;

		[HideInInspector]
		[SerializeField]
		private AnimatorBehaviourHandler _animatorHandler;

		private AnimatorBehaviourHandler _subscribedHandler;

		public static readonly int IDLE_PARAM;

		public static readonly int TAP_PARAM;

		public static readonly int PLACE_PARAM;

		private bool _allPlaced;

		private bool _idleParamExists;

		private bool _tapParamExists;

		private bool _placeParamExists;

		private float _prevTapTime;

		private int _placedFrame;

		private readonly RandomShuffler _randomShuffler;

		private readonly CompositeMessagesDynamic _compositeMessages;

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

		public CooldownMode m_cooldownMode
		{
			get
			{
				return CooldownMode.Manual;
			}
			set
			{
			}
		}

		public float m_tapCooldown
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public int m_placeRandomMax
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int m_idleRandomMax
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int m_tapRandomMax
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public abstract GameObject m_rootObject { get; }

		public override bool m_allPlaced => false;

		protected virtual void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void CalcExistsParams()
		{
		}

		private void OnEnterState(Animator animator, AnimatorStateInfo stateInfo, int layer)
		{
		}

		private void OnObjectPlace(ObjectPart part, bool playWithSoundAndAnim)
		{
		}

		private bool CheckAllPlaced()
		{
			return false;
		}

		private void TriggerRandomAnim(int parameterId, int maxValue)
		{
		}

		private void TryEnableAnimator()
		{
		}

		public void TriggerCustomAnim(int parameterId, int value)
		{
		}

		[Obsolete]
		public void OnTap(ObjectPart objectPart)
		{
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

		[IteratorStateMachine(typeof(_003CDelayedTapCoroutine_003Ed__61))]
		private IEnumerator DelayedTapCoroutine()
		{
			return null;
		}

		public void OnPrebake()
		{
		}
	}
}
