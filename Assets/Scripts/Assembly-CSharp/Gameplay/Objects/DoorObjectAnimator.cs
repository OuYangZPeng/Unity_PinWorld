using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Gameplay.Scenes;
using UnityCommon;
using UnityEngine;
using UnityEngine.Events;

namespace Gameplay.Objects
{
	[RequireComponent(typeof(Animator))]
	public class DoorObjectAnimator : BaseObjectAnimator
	{
		[CompilerGenerated]
		private sealed class _003CDelayedOpenCoroutine_003Ed__47 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float delay;

			public DoorObjectAnimator _003C_003E4__this;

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
			public _003CDelayedOpenCoroutine_003Ed__47(int _003C_003E1__state)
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
		private bool _isOpenedByDefault;

		[SerializeField]
		private bool _canClose;

		[RequiredField]
		[Tooltip("Когда собраны все объекты в этой группе, дверь можно открыть(или автоматически приоткрывается слегка)")]
		[SerializeField]
		private CompoundObjectsEventsHandler _doorObjectsHandler;

		[Tooltip("Объекты которые можно поставить только открыв дверь")]
		[SerializeField]
		private ObjectPartList _insideObjectParts;

		[Tooltip("Объекты которые можно взять только открыв дверь")]
		[SerializeField]
		private CollectableObject[] _insideCollectableObjects;

		[Tooltip("Вызывается только если анимация существует и проигрывыется")]
		[SerializeField]
		private UnityEvent _onFirstOpenEvent;

		[SerializeField]
		private UnityEvent _onOpenEvent;

		[SerializeField]
		private UnityEvent _onCloseEvent;

		public readonly Message<bool> m_onIsOpenedChanged;

		private Animator _animator;

		private AnimatorUpdater _animatorUpdater;

		private bool _animatorActivated;

		private bool _firstOpenParamExists;

		private bool _isOpenedParamExists;

		private bool _shakeParamExists;

		private bool _firstOpenedToggled;

		private bool _isOpened;

		private int _placedFrame;

		private static readonly int FIRST_OPEN;

		private static readonly int IS_OPENED;

		private static readonly int SHAKE;

		private Coroutine _delayedOpenCoroutine;

		private bool _allPlacedAtStart;

		public CompoundObjectsEventsHandler m_doorObjectsHandler => null;

		public ObjectPartList m_insideObjectParts => null;

		public override bool m_allPlaced => false;

		public bool m_isOpened => false;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnDoorAssembled(CompoundObjectsEventsHandler eventsHandler, ObjectPart objectPart, bool playWithSoundAndAnim)
		{
		}

		private void CalcExistsParams()
		{
		}

		public bool CheckAllPlaced()
		{
			return false;
		}

		private bool TriggerFirstOpenIfClosed(bool playSoundNormal)
		{
			return false;
		}

		private void ToggleIsOpen()
		{
		}

		public void SetIsOpened(bool isOpened)
		{
		}

		private void OnIsOpenedChanged(bool isOpened)
		{
		}

		private void UpdateReadyForPlace(bool isOpened)
		{
		}

		private void ActivateAnimator()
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

		public void DelayedOpen(float delay)
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedOpenCoroutine_003Ed__47))]
		private IEnumerator DelayedOpenCoroutine(float delay)
		{
			return null;
		}

		public bool CanShake()
		{
			return false;
		}

		public void Shake()
		{
		}
	}
}
