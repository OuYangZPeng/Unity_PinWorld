using System;
using System.Collections.Generic;
using Configs;
using GameInput;
using LeTai.TrueShadow;
using Subtitles;
using TMPro;
using UI.Settings.SettingItems;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UI.Settings
{
	public class SettingsScreenView : MonoBehaviour, IScreen
	{
		[Serializable]
		public class TabButtonInfo
		{
			public TextMeshProUGUI m_text;

			public TrueShadow m_textGlow;

			public RectTransform m_textContainer;

			public Button m_button;
		}

		[RequiredField]
		[SerializeField]
		private SettingsScreenConfig _settingsConfig;

		[SerializeField]
		private Color _tabButtonNormalColor;

		[SerializeField]
		private Color _tabButtonActiveColor;

		[SerializeField]
		private Color _tabGlowNormalColor;

		[SerializeField]
		private Color _tabGlowActiveColor;

		[SerializeField]
		private TabButtonInfo[] _tabButtons;

		[SerializeField]
		private BaseSettingsTabView[] _tabs;

		[SerializeField]
		private RectTransform _lineMaskRect;

		[SerializeField]
		private RectTransform _lineGlowRect;

		[FormerlySerializedAs("_lineMaskMoveSpeed")]
		[Min(0.0001f)]
		[SerializeField]
		private float _lineMaskMoveLerpCoef;

		[SerializeField]
		private float _selectedButtonPosY;

		[Min(0.0001f)]
		[SerializeField]
		private float _selectedButtonMoveLerpCoef;

		[RequiredField]
		[SerializeField]
		private SimpleFadeImage _fadeImage;

		[RequiredField]
		[SerializeField]
		private Image _setToDefaultFillImage;

		[Min(0.001f)]
		[SerializeField]
		private float _setToDefaultUnfillDuration;

		[Min(0.001f)]
		[SerializeField]
		private float _setToDefaultHoldDuration;

		[SerializeField]
		private BaseSoundSFX _changeTabByGamepadSFX;

		public readonly Message<bool> m_onHide;

		private DemoBuildSettings _demoBuildSettings;

		private ProjectConfig _projectConfig;

		private AudioMixerController _audioMixerController;

		private ActiveScreenController _activeScreenController;

		private ProgressManager _progressManager;

		private SubtitlesController _subtitlesController;

		private bool _initialized;

		private int _currentTabIndex;

		private bool _showed;

		private readonly List<BaseSettingItem> _settingItems;

		private GameSettings _gameSettings;

		private LocalGameSettings _localGameSettings;

		private RectTransform _currentTextContainer;

		private float _setToDefaultFillValue;

		private bool _setToDefaultPressEnabled;

		private int _showOrHideFrame;

		private int _storedActiveMap;

		private InputController _inputController;

		private AudioMixerController.Snapshot _storedAudioSnapshot;

		private static readonly Vector3[] _Corners;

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

		public void ApplyAndHide()
		{
		}

		public void ApplyAndHide(bool closePause)
		{
		}

		public void CancelAndHide()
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

		private void OnTabButtonClick(int tabIndex)
		{
		}

		private void SetTabIndex(int tabIndex, bool playSwitchSound)
		{
		}

		private void ActivatePrevTab(bool byGamepad)
		{
		}

		private void ActivateNextTab(bool byGamepad)
		{
		}

		public void OnApplyClick()
		{
		}

		public void OnCancelClick()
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

		private void Update()
		{
		}

		private void UpdateTextYPositions()
		{
		}

		public void OnFocus(bool focus, IScreen nextScreen)
		{
		}

		public void OnUpdate(InputController inputController)
		{
		}

		public void SetToDefaultClicked()
		{
		}

		public void UpdateBackPressed(InputController inputController)
		{
		}

		public bool CanTogglePause()
		{
			return false;
		}

		public static void AlignLeftEdgeKeepRight(RectTransform target, RectTransform glowRect, RectTransform reference, float speed)
		{
		}

		public void ResetProgress()
		{
		}

		public void ResetProgress(SimpleFadeImage fadeImage)
		{
		}

		public void OnResetProgressFadeCompleted()
		{
		}
	}
}
