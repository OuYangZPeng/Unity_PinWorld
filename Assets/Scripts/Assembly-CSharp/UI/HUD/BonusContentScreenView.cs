using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Systems.Platform;
using Configs;
using GameInput;
using Subtitles;
using UI.Settings;
using UI.Settings.SettingItems;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD
{
	public class BonusContentScreenView : MonoBehaviour, IScreen
	{
		[CompilerGenerated]
		private sealed class _003CDelayedMoveScrollTo_003Ed__58 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ScrollRect scrollRect;

			public Vector2 achoredPosition;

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
			public _003CDelayedMoveScrollTo_003Ed__58(int _003C_003E1__state)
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

		[RequiredField]
		[SerializeField]
		private SettingsScreenConfig _settingsConfig;

		[RequiredField]
		[SerializeField]
		private ScrollRect _scrollRect;

		[SerializeField]
		private BaseBonusContentPanelView[] _tabs;

		[SerializeField]
		private GameObject[] _activeOnlyIfSupporterPackUnlocked;

		[SerializeField]
		private GameObject[] _activeOnlyIfSupporterPackLocked;

		[SerializeField]
		private GameObject[] _activeOnlyIfSoundtrackPackUnlocked;

		[SerializeField]
		private GameObject[] _activeOnlyIfSoundtrackPackLocked;

		[SerializeField]
		private GameObject _soundtrackSteamOpenButton;

		[SerializeField]
		private GameObject[] _soundtrackConsoleUnlocked;

		[SerializeField]
		private BonusContentPanelView _bonusContentPanelView;

		[SerializeField]
		private GameObject _steamQR;

		[SerializeField]
		private GameObject _consoleQR;

		[SerializeField]
		private GameObject _consoleMusicQR;

		[SerializeField]
		private Transform _spaceEnd;

		[SerializeField]
		private Image _supporterPackImage;

		[SerializeField]
		private Image _soundtrackPackImage;

		[SerializeField]
		private Color _lockedPackImageColor;

		[SerializeField]
		private Color _unlockedPackImageColor;

		[SerializeField]
		private bool _emulateConsoleInEditor;

		public readonly Message<bool> m_onHide;

		private ActiveScreenController _activeScreenController;

		private BasePlatformApiAccess _platformApiAccess;

		private DemoBuildSettings _demoBuildSettings;

		private SubtitlesController _subtitlesController;

		private bool _initialized;

		private bool _showed;

		private readonly List<BaseSettingItem> _settingItems;

		private GameSettings _gameSettings;

		private int _showOrHideFrame;

		private int _storedActiveMap;

		private int _currentTabIndex;

		private InputController _inputController;

		private bool _supporterPackUnlocked;

		private bool _soundtrackPackUnlocked;

		private float _timeToCheckInstalledDLC;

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

		public void Show()
		{
		}

		public void CancelAndHide(bool closePause)
		{
		}

		private void Hide(bool canceled, bool closePause)
		{
		}

		private void Init()
		{
		}

		private void SetTabIndex(int tabIndex, bool playSwitchSound)
		{
		}

		private void LoadAllSettings()
		{
		}

		private void StoreAllSettings()
		{
		}

		private void ApplyAllSettings()
		{
		}

		private void RevertAllSettings()
		{
		}

		public void OnFocus(bool focus, IScreen nextScreen)
		{
		}

		public void OnUpdate(InputController inputController)
		{
		}

		private void Update()
		{
		}

		public void UpdateBackPressed(InputController inputController)
		{
		}

		public bool CanTogglePause()
		{
			return false;
		}

		private void OnPlatformApiInitialized()
		{
		}

		private void OnDlcInstalled()
		{
		}

		private void UpdateContentUnlocked(bool supporterPackUnlocked, bool soundtrackPackUnlocked)
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedMoveScrollTo_003Ed__58))]
		private IEnumerator DelayedMoveScrollTo(ScrollRect scrollRect, Vector2 achoredPosition)
		{
			return null;
		}
	}
}
