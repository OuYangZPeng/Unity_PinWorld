using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Gameplay.GameInput;
using Gameplay.Objects;
using Subtitles;
using UI;
using UI.HUD.PhotoMode;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Gameplay.Scenes.Lake
{
	public class LakeFireplaceDayNightSwitcher : MonoBehaviour, IClickableObject
	{
		private class LakeFireplaceLoadSettings
		{
		}

		[CompilerGenerated]
		private sealed class _003CDelayedCompleteLevel_003Ed__45 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LakeFireplaceDayNightSwitcher _003C_003E4__this;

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
			public _003CDelayedCompleteLevel_003Ed__45(int _003C_003E1__state)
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

		private const string KEY = "LakeFireplaceDayNightSwitcher";

		[SerializeField]
		private bool _isDay;

		[SerializeField]
		private NestingObjectZoomView _zoomIcon;

		[SerializeField]
		private NestingObjectZoomView _fireplaceIcon;

		[SerializeField]
		private CursorFramesConfig _customHoverCursor;

		[SerializeField]
		private bool _enableClickByDefault;

		[SerializeField]
		private ObjectFocusCamera _fireplaceFocusPoint;

		[SerializeField]
		private Canvas _fadeEndImageCanvas;

		[SerializeField]
		private SimpleFadeImage _fadeEndImage;

		[SerializeField]
		private GameLevelInfo _otherLevelInfo;

		[FormerlySerializedAs("_musicProgressController")]
		[SerializeField]
		private LakeDayMusicProgressController _musicDayProgressController;

		[SerializeField]
		private LakeNightMusicProgressController _musicNightProgressController;

		[SerializeField]
		private BaseSoundSFX _clickSFX;

		[SerializeField]
		private UnityEvent _onClick;

		private GameInputController _gameInputController;

		private ProgressManager _progressManager;

		private LevelProgressController _levelProgressController;

		private GameCameraController _gameCameraController;

		private LevelSwitcher _levelSwitcher;

		private PauseStateController _pauseStateController;

		private SubtitlesController _subtitlesController;

		private LevelCompleteHandler _levelCompleteHandler;

		private PhotoModeController _photoModeController;

		private LakeFireplaceLoadSettings _lakeFireplaceLoadSettings;

		private bool _canClick;

		private bool _canClickByPhotoMode;

		private readonly HashSet<IClickableObject> _insideClickableObjects;

		private bool _isFireplaceIconVisible;

		public GameObject m_gameObject => null;

		private void Awake()
		{
		}

		private void Start()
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

		private void OnPhotoModeActiveChanged(bool active)
		{
		}

		private void OnClickableObjectChanged(IClickableObject clickableObject)
		{
		}

		public void EnableClick()
		{
		}

		private void UpdateFireplaceIconVisible()
		{
		}

		public void Click()
		{
		}

		public bool CanClick()
		{
			return false;
		}

		public void Click(LakeFireplaceObjectPartClickHandler handler)
		{
		}

		public bool CanClick(LakeFireplaceObjectPartClickHandler handler)
		{
			return false;
		}

		private void Update()
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedCompleteLevel_003Ed__45))]
		private IEnumerator DelayedCompleteLevel()
		{
			return null;
		}

		private void OnFadeCompleted()
		{
		}

		private void ExtraBindingsMethod(object container)
		{
		}
	}
}
