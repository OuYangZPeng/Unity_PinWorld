using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Configs;
using DebugUtils;
using Gameplay;
using Gameplay.Scenes;
using UnityEngine;

namespace UI.HUD
{
	public class DebugInputCheats : MonoBehaviour
	{
		private class ExtendedCheatsInput : ExtendedInput<ExtendedCheatsInput>
		{
		}

		[CompilerGenerated]
		private sealed class _003CDebugComplete_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public DebugInputCheats _003C_003E4__this;

			private NestingLevelManager.NestingInfo _003CcurrentLevel_003E5__2;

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
			public _003CDebugComplete_003Ed__20(int _003C_003E1__state)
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
		private sealed class _003CDelayedRotateCoroutine_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public DebugInputCheats _003C_003E4__this;

			public int dir;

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
			public _003CDelayedRotateCoroutine_003Ed__17(int _003C_003E1__state)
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
		private float _placeInterval;

		[SerializeField]
		private DebugInputCheatsConfig _config;

		private ObjectsPanel _objectsPanel;

		private LevelProgressController _levelProgressController;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private GameCameraController _gameCameraController;

		private NestingLevelManager _levelManager;

		private DemoBuildSettings _demoBuildSettings;

		private PauseStateController _pauseStateController;

		private ProgressManager _progressManager;

		private static readonly RaycastHit[] _RaycastHits;

		private int _autorotateDirection;

		private Coroutine _delayedRotateCoroutine;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private void UpdateDebugInput()
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedRotateCoroutine_003Ed__17))]
		private IEnumerator DelayedRotateCoroutine(int dir)
		{
			return null;
		}

		private void SelectObjectUnderMouse(Vector2 pointerPosition)
		{
		}

		private void Collect(CollectableObject collectableObject)
		{
		}

		[IteratorStateMachine(typeof(_003CDebugComplete_003Ed__20))]
		private IEnumerator DebugComplete()
		{
			return null;
		}

		private void DisableAll<T>(T[] objects) where T : Behaviour
		{
		}
	}
}
