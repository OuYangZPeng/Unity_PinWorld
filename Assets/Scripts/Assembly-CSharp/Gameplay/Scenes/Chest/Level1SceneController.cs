using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Configs;
using Gameplay.Objects;
using UI.HUD.PhotoMode;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;

namespace Gameplay.Scenes.Chest
{
	public class Level1SceneController : BaseLevelSceneController
	{
		[CompilerGenerated]
		private sealed class _003CDelayedEvent_003Ed__24 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Level1SceneController _003C_003E4__this;

			public UnityEvent onTotalGameplayAndCutscenesCompleted;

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
			public _003CDelayedEvent_003Ed__24(int _003C_003E1__state)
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
		private sealed class _003CWaitForLastRepliqueCompleted_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Level1SceneController _003C_003E4__this;

			public UnityEvent onCompleted;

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
			public _003CWaitForLastRepliqueCompleted_003Ed__23(int _003C_003E1__state)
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
		private sealed class _003CWaitForRepliqueCompleted_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Level1SceneController _003C_003E4__this;

			public Action onCompleted;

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
			public _003CWaitForRepliqueCompleted_003Ed__22(int _003C_003E1__state)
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
		private float _additionalDelayAfterCompleteAndLastReplique;

		[SerializeField]
		private float _additionalDelayBeforeTotalComplete;

		[SerializeField]
		private bool _overrideCameraPosOnComplete;

		[SerializeField]
		private Vector3 _overrideCompletedLevelCameraPos;

		[SerializeField]
		private RoomSceneMusicProgressController _musicProgressController;

		[SerializeField]
		private PlayableDirector _startCutscene;

		[SerializeField]
		private EndCutsceneController _endCutsceneController;

		[SerializeField]
		private UnityEvent _onGameplayCompleted;

		[SerializeField]
		private UnityEvent _onGameplayAndLastRepliqueCompleted;

		[SerializeField]
		private UnityEvent _onTotalGameplayAndCutscenesCompleted;

		private LevelProgressController _levelProgressController;

		private HintSystem _hintSystem;

		private NestingLevelManager _levelManager;

		private ProjectConfig _projectConfig;

		private PhotoModeController _photoModeController;

		protected override void Awake()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void OnGameplayPreCompleted()
		{
		}

		public void OnGameplayComplete()
		{
		}

		public void OnEndTimelineStart()
		{
		}

		public void OnEndTimelineCompleted()
		{
		}

		public void OnEndCutsceneCompleted()
		{
		}

		[IteratorStateMachine(typeof(_003CWaitForRepliqueCompleted_003Ed__22))]
		private IEnumerator WaitForRepliqueCompleted(Action onCompleted)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CWaitForLastRepliqueCompleted_003Ed__23))]
		private IEnumerator WaitForLastRepliqueCompleted(UnityEvent onCompleted)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CDelayedEvent_003Ed__24))]
		private IEnumerator DelayedEvent(UnityEvent onTotalGameplayAndCutscenesCompleted)
		{
			return null;
		}
	}
}
