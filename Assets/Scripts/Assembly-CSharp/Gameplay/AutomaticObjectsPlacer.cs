using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Gameplay.ObjectsLoaders;
using UnityEngine;

namespace Gameplay
{
	public class AutomaticObjectsPlacer : BasePostLoadStateHandler
	{
		[CompilerGenerated]
		private sealed class _003CPlacingProcess_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AutomaticObjectsPlacer _003C_003E4__this;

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
			public _003CPlacingProcess_003Ed__22(int _003C_003E1__state)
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
		private KeyCode _debugAutorunKey;

		[SerializeField]
		private ObjectPart _waitForPlaceThisObject;

		[SerializeField]
		private ObjectPart[] _objects;

		private BaseObjectsPanel _objectsPanel;

		private LevelProgressController _levelProgressController;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private LevelSwitcher _levelSwitcher;

		private LevelCompleteHandler _levelCompleteHandler;

		private Queue<ObjectPart> _readyForPlace;

		private ObjectPart _currentObjectPart;

		private static uint _GlobalCounter;

		private uint _counter;

		public bool m_isPlacing => false;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnPlaceTargetObject(ObjectPart targetObject, bool playWithSoundAndAnim)
		{
		}

		private void Init()
		{
		}

		private void ValidateObjects(bool logsEnabled, out bool invalidIgnoreRepliques, out bool invalidDontAutoAdd, out bool invalidGroup)
		{
			invalidIgnoreRepliques = default;
			invalidDontAutoAdd = default;
			invalidGroup = default;
		}

		public void StartPlacing()
		{
		}

		[IteratorStateMachine(typeof(_003CPlacingProcess_003Ed__22))]
		private IEnumerator PlacingProcess()
		{
			return null;
		}

		private void PlaceAllImmediately(bool playWithSoundAndAnim)
		{
		}

		private void OnBeforeLevelFade(NestingObject nestingObject, LevelSwitcher.BeforeFadeHandleOptions handleOptions)
		{
		}

		public override void OnPostLoadState()
		{
		}
	}
}
