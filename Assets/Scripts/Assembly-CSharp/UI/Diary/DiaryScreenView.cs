using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Configs;
using GameInput;
using Gameplay;
using Gameplay.Scenes;
using TMPro;
using UI.Components;
using UI.HUD;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Diary
{
	public class DiaryScreenView : BaseScreenView
	{
		public enum DiaryTab
		{
			Story = 0,
			Lor = 1,
			Tutorial = 2,
			Achieve = 3
		}

		[Serializable]
		public class ChapterInfo
		{
			public DiaryChapterTabButtonView m_chapterTabButton;

			public LevelInfo m_chapterLevelInfo;
		}

		[CompilerGenerated]
		private sealed class _003CDelayedUpdateLayouts_003Ed__100 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public DiaryScreenView _003C_003E4__this;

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
			public _003CDelayedUpdateLayouts_003Ed__100(int _003C_003E1__state)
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
		private sealed class _003CShowCoroutine_003Ed__85 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public DiaryScreenView _003C_003E4__this;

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
			public _003CShowCoroutine_003Ed__85(int _003C_003E1__state)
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

		private static readonly int NEXT_BUTTON_TUTORIAL_PROP;

		[SerializeField]
		private CanvasGroup _rootCanvasGroup;

		[SerializeField]
		private float _showDuration;

		[SerializeField]
		private AnimationCurve _showCurve;

		[SerializeField]
		private Transform _storyPagesContainer;

		[SerializeField]
		private Transform _lorPagesContainer;

		[SerializeField]
		private Transform _achievePagesContainer;

		[SerializeField]
		private Transform _tutorialPagesContainer;

		[SerializeField]
		private DiaryCalcTextFontSize _storyTextFontSizeRef;

		[SerializeField]
		private Image _lastPageString;

		[SerializeField]
		private GameObject _lorEmptyPage;

		[SerializeField]
		private DiaryTabButtonView _storyTabButton;

		[SerializeField]
		private DiaryTabButtonView _lorTabButton;

		[SerializeField]
		private DiaryTabButtonView _achieveTabButton;

		[SerializeField]
		private DiaryTabButtonView _tutorialTabButton;

		[SerializeField]
		private ChapterInfo[] _storyChapterInfos;

		[SerializeField]
		private Button _prevButton;

		[SerializeField]
		private Button _nextButton;

		[SerializeField]
		private Button _closeButton;

		[SerializeField]
		private DiaryLorIconNotificationView _lorIconNotificationView;

		public readonly Message m_onInitialized;

		public readonly Message<int> m_onLastVisitedLorPageIndexChanged;

		public readonly Message<int> m_onStoryPageIndexChanged;

		public readonly Message<int> m_onLorPageIndexChanged;

		private LevelProgressController _levelProgressController;

		private PauseStateController _pauseStateController;

		private ObjectsPanel _objectsPanel;

		private ProgressManager _progressManager;

		private GameLevelsList _gameLevels;

		private DemoBuildSettings _demoBuildSettings;

		private readonly List<DiaryStoryPage> _storyPages;

		private readonly List<DiaryLorPage> _lorPages;

		private readonly List<DiaryAchievePage> _achievePages;

		private readonly List<DiaryTutorialPage> _tutorialPages;

		private readonly List<DiaryStoryChapterPage> _storyChapterPages;

		private readonly List<Transform> _tabContainers;

		private readonly List<IReadOnlyList<BaseDiaryPage>> _tabPagesList;

		private readonly List<RepliqueTextView> _repliqueTexts;

		private readonly List<DiaryTabButtonView> _tabButtons;

		private readonly Dictionary<int, LevelInfo> _pageToLevelInfoMap;

		private readonly Dictionary<LevelInfo, int> _levelInfoToPageMap;

		private readonly HashSet<LevelInfo> _availableLevelInfos;

		private readonly List<VerticalLayoutGroup> _layoutGroups;

		private readonly List<TextMeshProUGUI> _textMeshProList;

#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
		private readonly List<TextSizer> _textSizerList;
#endif

		private readonly List<DiaryRepliqueTextLayoutElement> _repliqueTextLayoutElements;

		private const string DiaryLastVisitedLorPageIndex = "Diary.LastVisitedLorPageIndex";

		private const string TutorialCompleted = "Diary.TutorialCompleted";

		private IReadOnlyList<BaseDiaryPage> _currentPages;

		private int _lastAvailableStoryPageIndex;

		private int _lastAvailableLorPageIndex;

		private int _lastAvailableTutorialPageIndex;

		private int _currentTabIndex;

		private int _currentStoryPageIndex;

		private int _currentLorPageIndex;

		private int _currentAchievePageIndex;

		private int _currentTutorialPageIndex;

		private int _currentStoryChapterTabIndex;

		private int _lastVisitedLorPageIndex;

		private bool _initialized;

		private Coroutine _showCoroutine;

		private Animator _nextButtonAnimator;

		public bool m_initialized => false;

		public override bool m_autoDisableCamera => false;

		protected override bool m_autoActivateMenuInput => false;

		public int m_lastAvailableLorPageIndex => 0;

		public int m_lastVisitedLorPageIndex => 0;

		public int m_lorPagesCount => 0;

		protected override void Awake()
		{
		}

		public void Init()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		private void SetStoryChapterIndex(int index, bool updateCurrentStoryPage)
		{
		}

		private static void DisableAll<T>(List<T> list) where T : Component
		{
		}

		public override void Show()
		{
		}

		public void Show(DiaryTab tab, int pageIndex)
		{
		}

		[IteratorStateMachine(typeof(_003CShowCoroutine_003Ed__85))]
		private IEnumerator ShowCoroutine()
		{
			return null;
		}

		private int GetLastOpenedRepliqueIndex()
		{
			return 0;
		}

		private void UpdateObjectsVisible(int lastOpenedRepliqueIndex)
		{
		}

		private void UpdateLockedChapterTabButtons()
		{
		}

		private void FillPageToLevelInfoMap()
		{
		}

		public override void Hide()
		{
		}

		private void SetCurrentTabIndex(int currentTabIndex)
		{
		}

		private void SetCurrentStoryPageIndex(int index)
		{
		}

		private void SetCurrentLorPageIndex(int index)
		{
		}

		public DiaryLorPage GetLorPage(int index)
		{
			return null;
		}

		public bool IsAvailableNonVisitedLorPage(out int lastVisitedLorPageIndex, out int lastAvailableLorPageIndex)
		{
			lastVisitedLorPageIndex = default;
			lastAvailableLorPageIndex = default;
			return false;
		}

		private void SetCurrentTutorialPageIndex(int index)
		{
		}

		private void SetCurrentAchievePageIndex(int index)
		{
		}

		private void SetCurrentPageIndex<T>(List<T> pages, ref int currentPageIndex, int index) where T : BaseDiaryPage
		{
		}

		private void UpdateLayoutGroups(GameObject go)
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedUpdateLayouts_003Ed__100))]
		private IEnumerator DelayedUpdateLayouts()
		{
			return null;
		}

		private void SetTextFitHeightEnabled(bool fitHeightEnabled)
		{
		}

		private void ForceUpdateTextsLayout()
		{
		}

		private void ForceRebuildLayoutGroups()
		{
		}

		private void UpdateButtonsVisible()
		{
		}

		private int GetCurrentPageIndex()
		{
			return 0;
		}

		private void OnStoryTabButtonClick()
		{
		}

		private void OnLorTabButtonClick()
		{
		}

		private void OnTutorialTabButtonClick()
		{
		}

		private void OnAchieveTabButtonClick()
		{
		}

		private void OnPrevPageClick()
		{
		}

		private void OnNextPageClick()
		{
		}

		private void InitStoryPages()
		{
		}

		private void InitLorPages()
		{
		}

		private void InitTutorialPages()
		{
		}

		public override void OnUpdate(InputController inputController)
		{
		}

		private bool IsLeftButtonDown(InputController inputController)
		{
			return false;
		}

		private bool IsRightButtonDown(InputController inputController)
		{
			return false;
		}

		private bool IsUpButtonDown(InputController inputController)
		{
			return false;
		}

		private bool IsDownButtonDown(InputController inputController)
		{
			return false;
		}

		private int GetPrevChapterTabIndex()
		{
			return 0;
		}

		private int GetNextChapterTabIndex()
		{
			return 0;
		}

		public override void UpdateBackPressed(InputController inputController)
		{
		}

		public override bool CanTogglePause()
		{
			return false;
		}
	}
}
