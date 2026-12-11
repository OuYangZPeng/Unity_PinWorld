using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Configs;
#if PINWORLD_ENABLE_FMOD
using FMOD.Studio;
#endif
#if PINWORLD_ENABLE_FMOD
using EventInstance = FMOD.Studio.EventInstance;
#endif
using Gameplay;
using LeTai.TrueShadow;
using Localization;
using TMPro;
using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif
using UnityEngine.Playables;
using UnityEngine.UI;

namespace Subtitles
{
	public class SubtitlesController : MonoBehaviour
	{
		public class StoryReplique
		{
			public class Comparer : IComparer<StoryReplique>
			{
				public int Compare(StoryReplique x, StoryReplique y)
				{
					return 0;
				}
			}

			public static readonly Comparer COMPARER;

			public readonly Replique m_replique;

			public readonly int m_showObjectIndex;

			public StoryReplique(Replique replique, int showObjectIndex)
			{
			}
		}

		public enum State
		{
			Idle = 0,
			Playing = 1
		}

		public enum DisableMode
		{
			Enabled = 0,
			DisableAlways = 1,
			DisableInDemo = 2
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003C_003Ec__DisplayClass143_0
		{
			public SubtitlesController _003C_003E4__this;

			public bool useUnityTime;

			public float playStartTime;
		}

		[CompilerGenerated]
		private sealed class _003CFadeBackAndTextAlpha_003Ed__164 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SubtitlesController _003C_003E4__this;

			public float targetAlpha;

			public float duration;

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
			public _003CFadeBackAndTextAlpha_003Ed__164(int _003C_003E1__state)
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
		private sealed class _003CFadeTextAlpha_003Ed__166 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SubtitlesController _003C_003E4__this;

			public float duration;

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
			public _003CFadeTextAlpha_003Ed__166(int _003C_003E1__state)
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
		private sealed class _003CPlayProcess_003Ed__143 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SubtitlesController _003C_003E4__this;

			public float additionalDuration;

			public float minimumAdditionalDuration;

			public float fadeInDuration;

			public float fadeOutDuration;

			public Replique replique;

			private _003C_003Ec__DisplayClass143_0 _003C_003E8__1;

			private string _003Cmsg_003E5__2;

			private int _003CpageCount_003E5__3;

			private float[] _003CtimingFloats_003E5__4;

			private bool _003CkeepBackground_003E5__5;

			private float _003Ct_003E5__6;

			private float _003CwaitT_003E5__7;

			private float _003CminimumWaitT_003E5__8;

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
			public _003CPlayProcess_003Ed__143(int _003C_003E1__state)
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
		private sealed class _003CSwitchPage_003Ed__163 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SubtitlesController _003C_003E4__this;

			public int nextPage;

			private float _003Ct_003E5__2;

			private float _003CfadeDuration_003E5__3;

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
			public _003CSwitchPage_003Ed__163(int _003C_003E1__state)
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

		public readonly Message<Replique> m_onPlayReplique;

		public readonly Message<Replique> m_onCompleteReplique;

		public readonly Message m_onStartPages;

		public readonly Message<int> m_onPageSwitched;

		public readonly Message<NestingLevelManager.ItemPair> m_onPlacedStoryObject;

		public readonly Message m_onInitialized;

		[SerializeField]
		private Canvas _rootCanvas;

		[SerializeField]
		private bool _autoCalcFontSize;

		[SerializeField]
		private TextMeshProUGUI _text;

		[SerializeField]
		private TrueShadow _textGlow;

		[SerializeField]
		private CanvasGroup _canvasGroup;

#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedAsset<FontInfo> _fontReference;
#endif

		[SerializeField]
		private Image _back;

		[SerializeField]
		private CanvasGroup _backCanvasGroup;

		[SerializeField]
		private RectTransform _smallTextRect;

		[SerializeField]
		private RectTransform _normalTextRect;

		[SerializeField]
		private RectTransform _bigTextRect;

		[SerializeField]
		private RectTransform _smallBackRect;

		[SerializeField]
		private RectTransform _normalBackRect;

		[SerializeField]
		private RectTransform _bigBackRect;

		[Range(0f, 1f)]
		[Tooltip("Прозрачность фона когда в настройках выбран режим полупрозрачности")]
		[SerializeField]
		private float _backTransparencyAlpha;

		[SerializeField]
		private DisableMode _disableAudioMode;

		private ObjectPlacementController _placementController;

		private BaseObjectsPanel _objectsPanel;

		private LevelCompleteHandler _levelCompleteHandler;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private MiniGamesManager _miniGamesManager;

		private SceneRepliques _sceneRepliques;

		private RepliqueSettings _repliqueSettings;

		private NestingLevelManager _levelManager;

		private BaseLevelObjectsLoader _levelObjectsLoader;

		private LevelProgressController _levelProgressController;

		private AudioMixerController.Settings _audioMixerSettings;

		private DemoBuildSettings _demoBuildSettings;

		private PauseStateController _pauseStateController;

		private static SubtitlesController _Instance;

		private State _state;

		private readonly Queue<Replique> _repliquesQueue;

		private readonly List<StoryReplique> _storyRepliques;

		private readonly HashSet<Guid> _objectsGuidsWithRepliques;

		private readonly HashSet<Guid> _objectsGuidsWithStory;

		private static readonly List<ObjectPart> _ObjectParts;

		private static readonly Dictionary<string, Replique> _RepliqueListsDict;

		private readonly Dictionary<char, float> _charSize;

		private readonly StringBuilder _tmpSB;

		public static int m_TotalStoryObjectsCount;

		private int _placedStoryObjectsCount;

		private int _currentStoryIndex;

		private bool _isAllCompleted;

		private float _backInitialAlpha;

		private Replique _currentReplique;

		private Coroutine _playCoroutine;

		private Coroutine _fadeCoroutine;

		private Replique _lastRepliqueInGroup;

		private bool _initialized;

		private FontInfo _fontInfo;

#if PINWORLD_ENABLE_FMOD
		private EventInstance _eventInstance;
#endif

		private int _prevSubtitlesSize;

		private bool _settingsShowed;

		private bool _forceTextEnabled;

		private bool _forceTextEnabledIfNoVoice;

		private Vector2Int _lastResolution;

		private readonly HashSet<int> _alreadyPlacedGroups;

		private bool _backActive;

		private bool _backEnabled;

		private float _settingsAlpha;

		private float _backAlpha;

		private int _currentPageIndex;

		private float _playbackTime;

		private float _repliqueDuration;

		private bool _isHiding;

		private SubtitleTimings _timings;

		public State m_state => State.Idle;

		public Canvas m_canvas => null;

		public TextMeshProUGUI m_text => null;

		public static SubtitlesController m_Instance => null;

		public int m_placedStoryObjectsCount => 0;

#if PINWORLD_ENABLE_FMOD
		public EventInstance m_eventInstance => default;
#endif

		public bool m_initialized => false;

		public bool m_disableSkip { get; set; }

		public bool m_isHiding => false;

		public int m_currentPageIndex => 0;

		public float m_playbackTime => 0f;

		public float m_repliqueDuration => 0f;

		public SubtitleTimings m_currentTimings => null;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void Init()
		{
		}

#if PINWORLD_ENABLE_LOCALIZATION
		private void OnLocaleChanged(Locale locale)
		{
		}
#endif

		private void OnFontChanged(FontInfo font)
		{
		}

		private void UpdateFontInfo(FontInfo font)
		{
		}

		private void OnFontPresetChanged()
		{
		}

		private void OnPauseStateChanged(PauseStateController.State prevState, PauseStateController.State newState)
		{
		}

		public void SetSettingsShowed(bool settingsShowed)
		{
		}

		private void UpdateSettings()
		{
		}

		private bool IsGamePause()
		{
			return false;
		}

		public static void GetNestingObjectParts(Transform root, List<ObjectPart> result, bool skipSelf)
		{
		}

		private void FillRepliquesList()
		{
		}

		private void RemapRepliquesByGroups()
		{
		}

		private void UpdateStoryRepliqueIndex()
		{
		}

		public void SetCustomStoryRepliques(List<StoryReplique> storyRepliques)
		{
		}

		private void ValidateRepliques()
		{
		}

		private void OnVoiceLangChanged(string lang)
		{
		}

		private void OnSubtitlesEnabledChanged(bool isEnabled)
		{
		}

		private void OnVoiceoverEnabledChanged(bool isEnabled)
		{
		}

		private void OnSubtitlesOrVoiceoverEnabledChanged()
		{
		}

		private void OnSubtitlesBackgroundChanged(int obj)
		{
		}

		private void UpdateBackSettingsAlpha(float settingsAlpha)
		{
		}

		private void SetBackAlpha(float alpha)
		{
		}

		private void UpdateBackAlpha()
		{
		}

		public void SetBackEnabled(bool value)
		{
		}

		public void SetForceTextEnabled(bool value)
		{
		}

		public void SetForceTextEnabledIfNoVoice(bool value)
		{
		}

		private void OnObjectPlaced(NestingLevelManager.ItemPair pair, ObjectPart objectPart)
		{
		}

		private Replique GetCurrentStoryReplique()
		{
			return null;
		}

		private void OnTotalLevelCompleted()
		{
		}

		public void EnqueueAndPlay(Replique replique)
		{
		}

		public void CancelCurrentAndPlay(Replique replique, bool clearQueue)
		{
		}

		public void CancelCurrent(bool clearQueue)
		{
		}

		public void RestartCurrentReplique()
		{
		}

		private void ClearQueue()
		{
		}

		public void ClearAndPlay(Replique replique)
		{
		}

		private void PlayReplique(Replique replique, bool sendEvents)
		{
		}

		public bool SubtitlesVoiceoverEnabled()
		{
			return false;
		}

		public bool SubtitlesTextEnabled()
		{
			return false;
		}

		[IteratorStateMachine(typeof(_003CPlayProcess_003Ed__143))]
		private IEnumerator PlayProcess(Replique replique, float additionalDuration, float minimumAdditionalDuration, float fadeInDuration, float fadeOutDuration)
		{
			return null;
		}

		private int CalculateTimings(bool useUnityTime, SubtitleTimings timings, string msg, out float[] timingFloats)
		{
			timingFloats = null;
			return 0;
		}

		private bool IsTextSizeChanged()
		{
			return false;
		}

		private void UpdateCurrentSubtitlesSize()
		{
		}

		private void UpdateSubtitlesSize(string msg)
		{
		}

		private void UpdateGlow(bool textChanged, bool forceUpdateMesh, bool setDirtyNextFrame)
		{
		}

		private void StopAndReleaseEventInstance()
		{
		}

		private void ForceCompleteCurrentReplique(bool keepBackground)
		{
		}

		public bool HasNextActiveReplique()
		{
			return false;
		}

		private void CancelCurrentReplique(bool keepBackground)
		{
		}

		private void SetGlowEnabled(bool value)
		{
		}

		private float[] GetPageInfos(string str, TMP_TextInfo textInfo, SubtitleTimings subtitleTimings)
		{
			return null;
		}

		public static bool IsLetterOrDigit(string text, int index)
		{
			return false;
		}

		public static bool IsLetterOrDigitOther(string text, int index)
		{
			return false;
		}

		private static bool IsWordHyphen(char c)
		{
			return false;
		}

		private static bool IsWordApostrophe(char c)
		{
			return false;
		}

		private static bool IsNumericSeparator(char c)
		{
			return false;
		}

		private static bool HasLetterOrDigitAround(string text, int index)
		{
			return false;
		}

		private static bool HasDigitAround(string text, int index)
		{
			return false;
		}

		private static bool IsCombiningMark(char c)
		{
			return false;
		}

		[IteratorStateMachine(typeof(_003CSwitchPage_003Ed__163))]
		private IEnumerator SwitchPage(int nextPage)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CFadeBackAndTextAlpha_003Ed__164))]
		private IEnumerator FadeBackAndTextAlpha(float targetAlpha, float duration)
		{
			return null;
		}

		private void SetTextAlpha(float alpha)
		{
		}

		[IteratorStateMachine(typeof(_003CFadeTextAlpha_003Ed__166))]
		private IEnumerator FadeTextAlpha(float duration)
		{
			return null;
		}

		private void AddReplique(Replique replique)
		{
		}

		private Replique DequeueReplique()
		{
			return null;
		}

		public void OnNotify(Playable origin, INotification notification, object context)
		{
		}

		private bool Skipped()
		{
			return false;
		}

		public bool IsPlaying()
		{
			return false;
		}

		private FontInfo GetLocalizedFont()
		{
			return null;
		}
	}
}
