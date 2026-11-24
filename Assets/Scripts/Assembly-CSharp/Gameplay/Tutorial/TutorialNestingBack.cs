using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Configs;
using Gameplay.Objects;
using Subtitles;
using UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace Gameplay.Tutorial
{
	public class TutorialNestingBack : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CHideCoroutine_003Ed__55 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TutorialNestingBack _003C_003E4__this;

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
			public _003CHideCoroutine_003Ed__55(int _003C_003E1__state)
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
		private sealed class _003CShowCoroutine_003Ed__54 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TutorialNestingBack _003C_003E4__this;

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
			public _003CShowCoroutine_003Ed__54(int _003C_003E1__state)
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

		private const string PROGRESS_TUTORIAL_KEY = "TutorialNestingBack";

		[FormerlySerializedAs("_canvas1")]
		[SerializeField]
		private Canvas _canvas;

		[SerializeField]
		private float _delayBeforeShow;

		[SerializeField]
		private float _delayToPossibleSkip;

		[HideInInspector]
		[SerializeField]
		private bool _ignoreCompletedInEditor;

		[SerializeField]
		private TutorialScrollPanel _tutorialScrollPanel;

		[SerializeField]
		private GameObject[] _otherTutorials;

		[FormerlySerializedAs("_hintButtonTransform")]
		[SerializeField]
		private RectTransform _backButtonTransform;

		[FormerlySerializedAs("_hintButtonTargetContainer")]
		[SerializeField]
		private RectTransform _backButtonTargetContainer;

		[FormerlySerializedAs("_canvasGroup1")]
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

		private LevelCompleteHandler _levelCompleteHandler;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private LevelProgressController _levelProgressController;

		private LevelSwitcher _levelSwitcher;

		private NestingLevelManager _levelManager;

		private ProgressManager _progressManager;

		private ActiveScreenController _activeScreenController;

		private GameCameraController _gameCameraController;

		private PauseStateController _pauseStateController;

		private HintSystem _hintSystem;

		private ProjectConfig _projectConfig;

		private SubtitlesController _subtitlesController;

		private Coroutine _showCoroutine;

		private bool _showing;

		private bool _showed;

		private float _showedTime;

		private float _inactiveTime;

		private Transform _cachedBackButtonContainer;

		private bool _nestingLevelCompleted;

		private bool _skipped;

		public bool m_isCompleted => false;

		public bool m_isActive => false;

		public bool m_autoShowEnabled { get; set; }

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

		private void OnCurrentNestingLevelCompleted()
		{
		}

		private void OnBeforeSwitchUp(LevelSwitcher.SwitchLevelHandleOptions handleOptions)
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

		[IteratorStateMachine(typeof(_003CShowCoroutine_003Ed__54))]
		private IEnumerator ShowCoroutine()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CHideCoroutine_003Ed__55))]
		private IEnumerator HideCoroutine()
		{
			return null;
		}

		private bool IsVillageCompleted()
		{
			return false;
		}

		private void SaveCompletedProgress(bool sendAnalytics, bool skipped)
		{
		}

		private void OnObjectPlaced(NestingLevelManager.ItemPair itemPair, ObjectPart objectPart)
		{
		}

		private bool CanAutoShow()
		{
			return false;
		}

		private void Update()
		{
		}

		public void SetDelayToAutoShow(float delay)
		{
		}

		public void Skip()
		{
		}

		private void ShowButton()
		{
		}
	}
}
