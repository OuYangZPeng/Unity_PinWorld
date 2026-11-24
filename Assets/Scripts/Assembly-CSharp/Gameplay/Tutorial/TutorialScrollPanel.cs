using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Configs;
using Subtitles;
using UI;
using UnityEngine;

namespace Gameplay.Tutorial
{
	public class TutorialScrollPanel : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CHideCoroutine_003Ed__43 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TutorialScrollPanel _003C_003E4__this;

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
		private sealed class _003CShowCoroutine_003Ed__42 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TutorialScrollPanel _003C_003E4__this;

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
			public _003CShowCoroutine_003Ed__42(int _003C_003E1__state)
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

		private const string PROGRESS_TUTORIAL_KEY = "TutorialScrollPanel";

		[SerializeField]
		private Canvas _canvas;

		[SerializeField]
		private float _delayBeforeShow;

		[SerializeField]
		private bool _ignoreCompletedInEditor;

		[SerializeField]
		private TutorialDragObject _tutorialDragObject;

		[SerializeField]
		private TutorialCameraMove _tutorialCameraMove;

		[SerializeField]
		private TutorialHint _tutorialHint;

		[SerializeField]
		private GameObject[] _otherTutorials;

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

		private LevelSwitcher _levelSwitcher;

		private ProgressManager _progressManager;

		private ActiveScreenController _activeScreenController;

		private GameCameraController _gameCameraController;

		private PauseStateController _pauseStateController;

		private ProjectConfig _projectConfig;

		private SubtitlesController _subtitlesController;

		private Coroutine _showCoroutine;

		private bool _showing;

		private bool _showed;

		private float _prevCursorMovedTime;

		private Vector2 _prevCursorPos;

		private float _inactiveTime;

		public bool m_isCompleted => false;

		public bool m_isActive => false;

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

		private void OnBeforeLevelSwitch(ObjectPart objectPart, NestingLevelManager.NestingInfo nestingInfo)
		{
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

		[IteratorStateMachine(typeof(_003CShowCoroutine_003Ed__42))]
		private IEnumerator ShowCoroutine()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CHideCoroutine_003Ed__43))]
		private IEnumerator HideCoroutine()
		{
			return null;
		}

		private bool IsVillageCompleted()
		{
			return false;
		}

		private void OnPanelScroll(int scrollValue)
		{
		}

		private void OnObjectPlaced(NestingLevelManager.ItemPair itemPair, ObjectPart objectPart)
		{
		}

		private bool CanShow()
		{
			return false;
		}

		private bool CanAutoShow()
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
