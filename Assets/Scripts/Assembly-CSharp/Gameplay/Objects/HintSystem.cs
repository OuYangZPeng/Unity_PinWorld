using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Common;
using Data;
using UI;
using UnityCommon;
using UnityEngine;

namespace Gameplay.Objects
{
	public class HintSystem : IInitializable, IDisposable, ITickable
	{
		public enum State
		{
			Disable = 0,
			Enabled = 1,
			Active = 2
		}

		[CompilerGenerated]
		private sealed class _003CDelayedMoveToTarget_003Ed__49 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public HintSystem _003C_003E4__this;

			private float _003Ct_003E5__2;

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
			public _003CDelayedMoveToTarget_003Ed__49(int _003C_003E1__state)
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

		private const string CHANNEL_INIT = "HintSystem_init";

		public const string CHANNEL_GAMEPLAY = "HintSystem";

		private ObjectsPanel _objectsPanel;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private HintSystemConfig _hintSystemConfig;

		private LevelSwitcher _levelSwitcher;

		private NestingLevelManager _levelManager;

		private GameCameraController _cameraController;

		private ObjectSelection _objectSelection;

		private ActiveScreenController _activeScreenController;

		private readonly List<HintObject> _hintObjects;

		private NestingLevelManager.ItemPair _hintedPair;

		private float _timeAfterLast;

		public readonly EnumStateMachine<State> m_state;

		public readonly Message<ObjectsPanel.DragInfo> m_onStartHint;

		public readonly SingleChannelValueBoolAnd m_hintEnabled;

		public readonly SingleChannelValueBoolAnd m_enableTick;

		private GameSettings _gameSettings;

		private readonly ManualCoroutineRunner _coroutineRunner;

		private ManualCoroutine _delayedMoveToTargetCoroutine;

		private readonly CompositeMessagesDynamic _compositeMessages;

		public CurveScriptableObject m_autorotateTargetCurve => null;

		public bool m_tutorialMode { get; set; }

		public void Initialize()
		{
		}

		public void Dispose()
		{
		}

		private void OnHintEnabledChanged(bool enabled)
		{
		}

		private void OnHintEnabledValueChanged(bool hintEnabled)
		{
		}

		private void OnBeforeLevelSwitch(ObjectPart objectPart, NestingLevelManager.NestingInfo nestingInfo)
		{
		}

		private void OnLevelSwitch(NestingObject nestingObject, NestingLevelManager.NestingInfo currenNesting)
		{
		}

		public bool SetHintObject(IDraggableCloneObject draggableObject, NestingLevelManager.ItemPair itemPair)
		{
			return false;
		}

		private ObjectFocusCamera GetFocusPointFor(ObjectPart objectPart)
		{
			return null;
		}

		public bool SetFocus(ObjectFocusCamera focusPoint, Vector3? worldPoint)
		{
			return false;
		}

		public void Cancel(bool resetTimer, bool placed = false)
		{
		}

		public void OnEndDragItem()
		{
		}

		private void OnObjectBeforePlace(ObjectPart placedObject)
		{
		}

		private void OnLateObjectPlaced(NestingLevelManager.ItemPair itemPair, ObjectPart placedObject)
		{
		}

		public void Tick()
		{
		}

		public void ToggleActivate()
		{
		}

		private void ActivateHintObjects(bool rotateToDraggable)
		{
		}

		private void TryHintToUncommonObject()
		{
		}

		private bool CanAnyPanelObjectPlace()
		{
			return false;
		}

		public void Hint(ObjectsPanel.DragInfo dragInfo)
		{
		}

		private void StopMoveToTargetCoroutine()
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedMoveToTarget_003Ed__49))]
		private IEnumerator DelayedMoveToTarget()
		{
			return null;
		}

		private void RotateToTarget(NestingLevelManager.ItemPair hintPair)
		{
		}

		private int GetPreferDirection(NestingLevelManager.ItemPair hintPair, out Vector3 camPos, out Vector3 lookPos, out ObjectFocusCamera focusPoint)
		{
			camPos = default;
			lookPos = default;
			focusPoint = null;
			return 0;
		}

		public void ForceShowHint()
		{
		}
	}
}
