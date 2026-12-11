using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Audio;
using GameInput;
using Subtitles;
using UI;
using UI.Utils;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Gameplay.Scenes
{
	public class EndCutsceneController : MonoBehaviour, IScreen
	{
		[Serializable]
		public class SlideInfo
		{
			public Sprite m_sprite;

			public RepliqueReference m_repliqueReference;

			[NonSerialized]
			public Replique m_replique;
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass40_0
		{
			public Image currentImage;

			public Image prevImage;

			public EndCutsceneController _003C_003E4__this;

			internal void _003CCutsceneProcess_003Eb__3(float progress)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CCutsceneProcess_003Ed__40 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public EndCutsceneController _003C_003E4__this;

			private _003C_003Ec__DisplayClass40_0 _003C_003E8__1;

			private CanvasOrderConfig _003CoriginalCanvasOrderConfig_003E5__2;

			private CanvasOrder _003CsubtitlesCanvasOrder_003E5__3;

			private RectTransform _003CtextRect_003E5__4;

			private Vector3 _003CoriginalTextPosition_003E5__5;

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
			public _003CCutsceneProcess_003Ed__40(int _003C_003E1__state)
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
		private sealed class _003CFadeOutMusic_003Ed__44 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public EndCutsceneController _003C_003E4__this;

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
			public _003CFadeOutMusic_003Ed__44(int _003C_003E1__state)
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
		private sealed class _003CFadeRestoreMusic_003Ed__45 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public EndCutsceneController _003C_003E4__this;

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
			public _003CFadeRestoreMusic_003Ed__45(int _003C_003E1__state)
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
		private CanvasGroup _fadeCanvasGroup;

		[SerializeField]
		private CanvasOrderConfig _subtitlesOverrideCanvasOrder;

		[SerializeField]
		private Image _raycastTarget;

		[SerializeField]
		private float _showDuration;

		[SerializeField]
		private float _delayAfterShow;

		[SerializeField]
		private AnimationCurve _showFadeCurve;

		[SerializeField]
		private float _delayBeforeHide;

		[SerializeField]
		private float _hideDuration;

		[SerializeField]
		private AnimationCurve _hideFadeCurve;

		[SerializeField]
		private bool _autohideLastSlide;

		[SerializeField]
		private bool _dontHideCanvas;

		[SerializeField]
		private Image _spriteImage0;

		[SerializeField]
		private Image _spriteImage1;

		[SerializeField]
		private float _switchSlideDuration;

		[SerializeField]
		private AnimationCurve _switchColorCurve;

		[SerializeField]
		private SlideInfo[] _slides;

#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _musicAudioSource;
#endif

		[SerializeField]
		private float _musicFadeDuration;

		[SerializeField]
		private float _musicFadeVolume;

		[SerializeField]
		private AnimationCurve _musicFadeOutCurve;

		[SerializeField]
		private AnimationCurve _musicFadeRestoreCurve;

		[SerializeField]
		private UnityEvent _onCompletedEvent;

		public readonly Message m_onStarted;

		public readonly Message m_onCompleted;

		private PauseStateController _pauseStateController;

		private SubtitlesController _subtitlesController;

		private ActiveScreenController _activeScreenController;

		private bool _started;

		private int _currentSlideIndex;

		private int _currentPlayingRepliqueIndex;

		private Coroutine _musicVolumeRestoreCoroutine;

		private bool _disableCameraRotate;

		private bool _inputEnabled;

		public bool m_autoDisableCamera => false;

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

		private void OnPauseStateChanged(PauseStateController.State prevState, PauseStateController.State newState)
		{
		}

		public void StartCutscene()
		{
		}

		[IteratorStateMachine(typeof(_003CCutsceneProcess_003Ed__40))]
		private IEnumerator CutsceneProcess()
		{
			return null;
		}

		private void SetInputEnabled(bool value, bool raycastTargetEnabled)
		{
		}

		private void UpdateInputEnabled()
		{
		}

		private void OnPlayReplique(Replique replique)
		{
		}

		[IteratorStateMachine(typeof(_003CFadeOutMusic_003Ed__44))]
		private IEnumerator FadeOutMusic()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CFadeRestoreMusic_003Ed__45))]
		private IEnumerator FadeRestoreMusic()
		{
			return null;
		}

		public void OnFocus(bool focus, IScreen nextScreen)
		{
		}

		public void OnUpdate(InputController inputController)
		{
		}

		public void UpdateBackPressed(InputController inputController)
		{
		}

		public bool CanTogglePause()
		{
			return false;
		}

		private void ManualStart()
		{
		}
	}
}
