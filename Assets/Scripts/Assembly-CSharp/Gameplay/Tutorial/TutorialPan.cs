using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Gameplay.Objects;
using Gameplay.Scenes;
using Subtitles;
using UI;
using UnityEngine;

namespace Gameplay.Tutorial
{
	public class TutorialPan : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CDelayedAutoHide_003Ed__42 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TutorialPan _003C_003E4__this;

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
			public _003CDelayedAutoHide_003Ed__42(int _003C_003E1__state)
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
		private sealed class _003CHideCoroutine_003Ed__43 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TutorialPan _003C_003E4__this;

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
			public _003CHideCoroutine_003Ed__43(int _003C_003E1__state)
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
		private sealed class _003CShowCoroutine_003Ed__41 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TutorialPan _003C_003E4__this;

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
			public _003CShowCoroutine_003Ed__41(int _003C_003E1__state)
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
		private sealed class _003CTryDelayedShow_003Ed__36 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TutorialPan _003C_003E4__this;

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
			public _003CTryDelayedShow_003Ed__36(int _003C_003E1__state)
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

		private const string PROGRESS_TUTORIAL_KEY = "TutorialPan";

		[SerializeField]
		private int _runAfterObjectCount;

		[SerializeField]
		private float _delayBeforeAutoHide;

		[SerializeField]
		private float _disableIfPanDurationMore;

		[SerializeField]
		private Canvas _canvas;

		[Header("Screen Fade")]
		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private float _screenFadeInDuration;

		[SerializeField]
		private float _screenFadeOutDuration;

		[SerializeField]
		private AnimationCurve _screenFadeInCurve;

		[SerializeField]
		private AnimationCurve _screenFadeOutCurve;

		private ObjectsPanel _objectsPanel;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private LevelProgressController _levelProgressController;

		private ProgressManager _progressManager;

		private ActiveScreenController _activeScreenController;

		private GameCameraController _gameCameraController;

		private PauseStateController _pauseStateController;

		private HintSystem _hintSystem;

		private NestingLevelManager _nestingLevelManager;

		private SubtitlesController _subtitlesController;

		private LevelSwitcher _levelSwitcher;

		private TotalPanDurationHandler _totalPanDurationHandler;

		private Coroutine _showCoroutine;

		private bool _showing;

		private bool _showed;

		private bool _hiding;

		private int _placedCount;

		private bool _canSkip;

		private float _showedTime;

		public bool m_isCompleted => false;

		private void Awake()
		{
		}

		private void OnDisable()
		{
		}

		private void OnStartPan()
		{
		}

		private void OnObjectPlacedByPlayer(NestingLevelManager.ItemPair itemPair, ObjectPart objectPart)
		{
		}

		private void OnBeforeLevelSwitch(ObjectPart objectPart, NestingLevelManager.NestingInfo nestingInfo)
		{
		}

		[IteratorStateMachine(typeof(_003CTryDelayedShow_003Ed__36))]
		private IEnumerator TryDelayedShow()
		{
			return null;
		}

		public void Show()
		{
		}

		private void Hide(bool immediate)
		{
		}

		private void DisableInput()
		{
		}

		private void EnableInput()
		{
		}

		[IteratorStateMachine(typeof(_003CShowCoroutine_003Ed__41))]
		private IEnumerator ShowCoroutine()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CDelayedAutoHide_003Ed__42))]
		private IEnumerator DelayedAutoHide()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CHideCoroutine_003Ed__43))]
		private IEnumerator HideCoroutine()
		{
			return null;
		}

		private bool CanShow()
		{
			return false;
		}

		private void Update()
		{
		}

		private void ShowButton()
		{
		}
	}
}
