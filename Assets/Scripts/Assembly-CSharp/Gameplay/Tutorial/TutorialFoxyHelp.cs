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
	public class TutorialFoxyHelp : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CDelayedShow_003Ed__48 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TutorialFoxyHelp _003C_003E4__this;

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
			public _003CDelayedShow_003Ed__48(int _003C_003E1__state)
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
		private sealed class _003CHideCoroutine_003Ed__44 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TutorialFoxyHelp _003C_003E4__this;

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
			public _003CHideCoroutine_003Ed__44(int _003C_003E1__state)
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
		private sealed class _003CShowCoroutine_003Ed__43 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TutorialFoxyHelp _003C_003E4__this;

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
			public _003CShowCoroutine_003Ed__43(int _003C_003E1__state)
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

		private const string PROGRESS_TUTORIAL_KEY = "TutorialFoxyHelp";

		[SerializeField]
		private int _runAfterHelpCount;

		[SerializeField]
		private Canvas _canvas;

		[SerializeField]
		private bool _ignoreCompletedInEditor;

		[SerializeField]
		private FoxyHelpController _foxyHelpController;

		[SerializeField]
		private FoxyHelpEnableButtonView _foxyHelpEnableButtonView;

		[SerializeField]
		private RectTransform _helpButtonTransform;

		[SerializeField]
		private RectTransform _helpButtonTargetContainer;

		[SerializeField]
		private GameObject _textOn;

		[SerializeField]
		private GameObject _textOff;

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

		private LevelProgressController _levelProgressController;

		private ProgressManager _progressManager;

		private ActiveScreenController _activeScreenController;

		private GameCameraController _gameCameraController;

		private PauseStateController _pauseStateController;

		private HintSystem _hintSystem;

		private NestingLevelManager _nestingLevelManager;

		private SubtitlesController _subtitlesController;

		private LevelSwitcher _levelSwitcher;

		private Coroutine _showCoroutine;

		private bool _showing;

		private bool _showed;

		private Transform _cachedHelpButtonContainer;

		private bool _buttonActivated;

		private int _placedCount;

		private bool _enableCheckCompleted;

		public bool m_isCompleted => false;

		private void Awake()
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

		private void SnapHelpButtonTransform()
		{
		}

		private void DisableInput()
		{
		}

		private void EnableInput()
		{
		}

		[IteratorStateMachine(typeof(_003CShowCoroutine_003Ed__43))]
		private IEnumerator ShowCoroutine()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CHideCoroutine_003Ed__44))]
		private IEnumerator HideCoroutine()
		{
			return null;
		}

		private void OnFoxyHelpEnabledChanged(bool helpEnabled)
		{
		}

		private void OnActivateButton()
		{
		}

		private void OnHelpCompleted()
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedShow_003Ed__48))]
		private IEnumerator DelayedShow()
		{
			return null;
		}

		private bool CanShow()
		{
			return false;
		}

		private void ShowButton()
		{
		}
	}
}
