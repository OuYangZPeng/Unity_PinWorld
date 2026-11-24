using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityCommon;
using UnityEngine;
using UnityEngine.Events;

namespace Gameplay.Components
{
	public class DifficultDraggableObject : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CDelayedActivate_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public DifficultDraggableObject _003C_003E4__this;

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
			public _003CDelayedActivate_003Ed__20(int _003C_003E1__state)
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
		private sealed class _003CDelayedCheckNeedActivate_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public DifficultDraggableObject _003C_003E4__this;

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
			public _003CDelayedCheckNeedActivate_003Ed__14(int _003C_003E1__state)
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
		private int _piecesLeftBeforeActivation;

		[SerializeField]
		private float _delayBeforeActivate;

		[SerializeField]
		private bool _repeat;

		[SerializeField]
		private float _delayBeforeRepeat;

		[SerializeField]
		private UnityEvent _onActivated;

		private ObjectsPanel _objectsPanel;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private LevelSwitcher _levelSwitcher;

		private LevitationOrGravitationObjectBase _leviGraviObject;

		private bool _activated;

		private readonly ManualCoroutineRunner _coroutineRunner;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedCheckNeedActivate_003Ed__14))]
		private IEnumerator DelayedCheckNeedActivate()
		{
			return null;
		}

		private void OnObjectPlaced(LevitationOrGravitationObjectBase obj)
		{
		}

		private void OnLateObjectPlaced(NestingLevelManager.ItemPair itemPair, ObjectPart objectPart)
		{
		}

		private bool CheckNeedActivate()
		{
			return false;
		}

		private static bool CheckObjects(List<NestingLevelManager.ItemPair> itemPairs, IDraggableCloneObject draggableCloneObject)
		{
			return false;
		}

		private void Activate()
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedActivate_003Ed__20))]
		private IEnumerator DelayedActivate()
		{
			return null;
		}

		private void Update()
		{
		}
	}
}
