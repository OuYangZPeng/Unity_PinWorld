using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Gameplay.Objects;
using UnityEngine;
using Utilities.ExecutionOrderControl.Attributes;

namespace Gameplay.Tutorial
{
	[ExecuteAfter(typeof(GameCameraController))]
	[ExecuteBefore(typeof(TutorialAssemblyFloor))]
	public class TutorialAssemblyWalls : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CStart_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TutorialAssemblyWalls _003C_003E4__this;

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
			public _003CStart_003Ed__4(int _003C_003E1__state)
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
		private CompoundObjectsEventsHandler _setOfWalls;

		[SerializeField]
		private ObjectFocusCamera _wallsObjectFocusCamera;

		private ObjectSelection _objectSelection;

		private GameCameraController _gameCameraController;

		[IteratorStateMachine(typeof(_003CStart_003Ed__4))]
		private IEnumerator Start()
		{
			return null;
		}

		private void OnDestroy()
		{
		}

		private void OnWallsAssembly(CompoundObjectsEventsHandler compoundObjectsEventsHandler, ObjectPart objectPart, bool playWithSoundAndAnim)
		{
		}

		private void StartTutorial()
		{
		}

		private void StopTutorial()
		{
		}

		private void OnPreCheckFocusTarget(ObjectFocusCamera objectFocusCamera)
		{
		}
	}
}
