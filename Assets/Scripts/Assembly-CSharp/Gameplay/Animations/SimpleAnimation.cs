using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Common;
using Gameplay.JellyJoints;
using Gameplay.Objects;
using UniLabs.LogRange;
using UnityCommon;
using UnityEngine;
using UnityEngine.Events;
using Utils;

namespace Gameplay.Animations
{
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class SimpleAnimation : BaseObjectAnimator, IPrebakeHandler
#else
	public class SimpleAnimation : BaseObjectAnimator
#endif
	{
		public enum AutoPlayMode
		{
			Manual = 0,
			OnStart = 1,
			OnEnable = 2,
			OnPlace = 3,
			OnPlaceOnStart = 4,
			AfterPlace = 5
		}

		public enum Space
		{
			World = 0,
			Local = 1,
			OffsetLocal = 2,
			OffsetGlobal = 3
		}

		public enum LoopMode
		{
			None = 0,
			Loop = 1,
			LoopCanRestart = 2
		}

		[CompilerGenerated]
		private sealed class _003CAnimateProcess_003Ed__96 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SimpleAnimation _003C_003E4__this;

			private float _003CmaxDuration_003E5__2;

			private float _003CcurveDuration_003E5__3;

			private float _003Cdt_003E5__4;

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
			public _003CAnimateProcess_003Ed__96(int _003C_003E1__state)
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
		private sealed class _003CCoroutineUpdate_003Ed__81 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SimpleAnimation _003C_003E4__this;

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
			public _003CCoroutineUpdate_003Ed__81(int _003C_003E1__state)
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
		private sealed class _003CDelayedTapCoroutine_003Ed__90 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SimpleAnimation _003C_003E4__this;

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
			public _003CDelayedTapCoroutine_003Ed__90(int _003C_003E1__state)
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

		public AutoPlayMode m_autoPlayMode;

		public LoopMode m_loop;

		public Space m_space;

		public bool m_animatePosition;

		public bool m_animateRotation;

		public bool m_animateScale;

		[CustomInspector("StartPositionDraw", -1)]
		public Vector3 m_startPosition;

		[CustomInspector("StartRotationDraw", -1)]
		public Vector3 m_startRotation;

		[CustomInspector("StartScaleDraw", -1)]
		public Vector3 m_startScale;

		[CustomInspector("EndPositionDraw", -1)]
		public Vector3 m_endPosition;

		[CustomInspector("EndRotationDraw", -1)]
		public Vector3 m_endRotation;

		[CustomInspector("EndScaleDraw", -1)]
		public Vector3 m_endScale;

		[LogRange(0.0001f, 1f, 10f)]
		public float m_curveSpeed;

		public bool m_separatedCurves;

#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
		[CustomInspectorName("PositionCurveNameDraw", true)]
#endif
		public AnimationCurve m_positionCurve;

		public AnimationCurve m_rotationCurve;

		public AnimationCurve m_scaleCurve;

		public UnityEvent m_onCompletedEvent;

		public BaseObjectAnimator m_detachedObjectAnimator;

		public SimpleAnimation[] m_childAnimations;

		[Min(0f)]
		[SerializeField]
		private float _tapCooldown;

		[Min(0f)]
		[SerializeField]
		private float _startDelay;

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

#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
		[SerializeField]
		private BlendToWhiteTextureUnlockAnimation _waitForBlendToWhiteAnim;
#endif

#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
		[SerializeField]
		private BlendToWhiteTextureAnimationGroup _waitForBlendToWhiteAnimGroup;
#endif

		[SerializeField]
		private bool _applyWiggle;

		[LogRange(0f, 2f, 100f)]
		[SerializeField]
		private float _wiggleSpring;

		[LogRange(0f, 1f, 20f)]
		[SerializeField]
		private float _wiggleDrag;

		[Range(-100f, 100f)]
		[SerializeField]
		private float _wiggleR;

		[SerializeField]
		private UnityEvent _onStartAnimation;

		[HideInInspector]
		[SerializeField]
		private Vector3 _cachedLocalRotationHint;

		public readonly Message m_onAnimationStarted;

		public readonly Message m_onAnimationCompleted;

		private const float ADDITIONAL_WIGGLE_DURATION = 7f;

		private Transform _transform;

		private float _currentTime;

		private Coroutine _updateCoroutine;

		private ManualCoroutine _coroutine;

		private readonly ManualCoroutineRunner _manualCoroutineRunner;

		private bool _allPlaced;

		private float _prevTapTime;

		private int _placedFrame;

		private SecondOrderDynamicsFloat _wigglePos;

		private SecondOrderDynamicsFloat _wiggleRotation;

		private SecondOrderDynamicsFloat _wiggleScale;

		private float _wigglePosEndValue;

		private float _wiggleRotationEndValue;

		private float _wiggleScaleEndValue;

		private Vector3 _initialLocalPosition;

		private Vector3 _initialLocalRotation;

		private Vector3 _initialLocalRotationHint;

		private Vector3 _initialLocalScale;

		private Vector3 _initialPosition;

		private Vector3 _initialRotation;

		private bool _initialized;

		private readonly CompositeMessagesDynamic _compositeMessages;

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

		public override bool m_allPlaced => false;

		public ObjectPart[] m_customObjectsForWaitPlace => null;

		public Transform m_waitForPlaceObjectContainer => null;

#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
		public BlendToWhiteTextureUnlockAnimation m_waitForBlendToWhiteAnim => null;
#endif

#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
		public BlendToWhiteTextureAnimationGroup m_waitForBlendToWhiteAnimGroup => null;
#endif

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void Init()
		{
		}

		[IteratorStateMachine(typeof(_003CCoroutineUpdate_003Ed__81))]
		private IEnumerator CoroutineUpdate()
		{
			return null;
		}

		private void OnObjectPlace(ObjectPart part, bool playWithSoundAndAnim)
		{
		}

#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
		private void OnBlendToWhiteActivated(BlendToWhiteTextureUnlockAnimation blendToWhiteTextureUnlockAnimation)
		{
		}
#endif

#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
		private void OnBlendToWhiteGroupActivated(BlendToWhiteTextureAnimationGroup blendToWhiteTextureAnimationGroup)
		{
		}
#endif

		private void CheckAndPlay()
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

		[IteratorStateMachine(typeof(_003CDelayedTapCoroutine_003Ed__90))]
		private IEnumerator DelayedTapCoroutine()
		{
			return null;
		}

		public void OnPrebake()
		{
		}

		public void StartAnimation()
		{
		}

		public void CompleteImmediately()
		{
		}

		private void PrepareBeforeStartAnim(out float duration)
		{
			duration = default;
		}

		private float CalcDuration()
		{
			return 0f;
		}

		[IteratorStateMachine(typeof(_003CAnimateProcess_003Ed__96))]
		private IEnumerator AnimateProcess()
		{
			return null;
		}

		public void TeleportToStartWithoutWiggle()
		{
		}

		private bool CheckWiggleAnimCompleted()
		{
			return false;
		}

		private void ApplyFrame(float time, float dt, bool ignoreWiggle)
		{
		}

		private void ForceCompleteAnim()
		{
		}
	}
}
