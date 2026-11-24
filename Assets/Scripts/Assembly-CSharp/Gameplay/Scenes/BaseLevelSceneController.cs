using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Gameplay.Components;
using Gameplay.Objects;
using Subtitles;
using UnityEngine;

namespace Gameplay.Scenes
{
	public abstract class BaseLevelSceneController : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CAutoscrollFromBottom_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public BaseLevelSceneController _003C_003E4__this;

			public float maxAutoScrollSpeed;

			public float restoreSpeedDelay;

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
			public _003CAutoscrollFromBottom_003Ed__13(int _003C_003E1__state)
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
		private sealed class _003CHandleInputEnableCoroutine_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public BaseLevelSceneController _003C_003E4__this;

			public float additionalWait;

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
			public _003CHandleInputEnableCoroutine_003Ed__15(int _003C_003E1__state)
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
		private sealed class _003CStart_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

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
			public _003CStart_003Ed__10(int _003C_003E1__state)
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

		private const string WAIT_COMPLETE_KEY = "WAIT_COMPLETE";

		[SerializeField]
		protected GameObject[] _disableOnAwake;

		[Header("Highlight")]
		[SerializeField]
		protected CompoundObjectHighlighter _levelEndHighlighter;

		[SerializeField]
		protected HighlightConfig _levelEndHighlightConfig;

		[SerializeField]
		protected PlayAnimations _playAnimations;

		protected SubtitlesController _subtitlesController;

		protected ObjectsPanel _objectsPanel;

		protected GameCameraController _gameCameraController;

		protected LevelSwitcher _levelSwitcher;

		protected virtual void Awake()
		{
		}

		[IteratorStateMachine(typeof(_003CStart_003Ed__10))]
		protected virtual IEnumerator Start()
		{
			return null;
		}

		protected virtual void OnDestroy()
		{
		}

		protected bool SubtitlesIsPlaying()
		{
			return false;
		}

		[IteratorStateMachine(typeof(_003CAutoscrollFromBottom_003Ed__13))]
		protected IEnumerator AutoscrollFromBottom(float maxAutoScrollSpeed, float restoreSpeedDelay = 5f)
		{
			return null;
		}

		protected void PlayAllAnimationsWithHighlight()
		{
		}

		[IteratorStateMachine(typeof(_003CHandleInputEnableCoroutine_003Ed__15))]
		protected IEnumerator HandleInputEnableCoroutine(float additionalWait)
		{
			return null;
		}

		private void RestoreInputForComplete()
		{
		}
	}
}
