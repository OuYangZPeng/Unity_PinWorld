using System;
using System.Collections.Generic;
using Common;
using Configs;
#if PINWORLD_ENABLE_FMOD
using FMODUnity;
#endif
using TMPro;
using UI.Settings.SettingItems;
using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif
using UnityEngine.UI;

namespace Subtitles.RepliqueSetup
{
	public class RepliqueSetupController : MonoBehaviour
	{
		[Serializable]
		public class LevelRepliqueInfo
		{
			public string m_displayName;

			public RepliqueList[] m_repliqueLists;
		}

		private class CustomOptionsData : TMP_Dropdown.OptionData
		{
			public bool m_isValid;
		}

		public TMP_Dropdown m_levelDropdown;

		public Button m_recordButton;

		public Button m_cancelButton;

		public Button m_clearButton;

		public Button m_applyButton;

		public Button m_exportButton;

		public Button m_importButton;

		public Button m_openFolderButton;

		public Button m_updateLocalizationButton;

		public List<RepliqueReference> m_ignoredRepliques;

		public GameObject m_configuredLabel;

		public GameObject m_nonConfiguredLabel;

		public Button m_replayRecordedButton;

		public TextMeshProUGUI m_replayRecordedButtonLabel;

		public TextMeshProUGUI m_repliqueKeyLabel;

		public Slider m_recordSpeedSlider;

		public Slider m_fontSizeSlider;

		public Color m_recordedWordsColor;

		[SerializeField]
		private TextLanguageSettingItem _textLanguageSettingItem;

		[SerializeField]
		private VoiceLanguageSettingItem _voiceLanguageSettingItem;

		public GridLayoutGroup m_repliqueGridLayout;

		public Sprite m_validSprite;

		public Sprite m_invalidSprite;

		public RepliqueButtonView m_repliqueButtonEtalon;

		public TextMeshProUGUI m_repliqueText;

		public LevelRepliqueInfo[] m_levelRepliqueInfos;

		private ProjectConfig _projectConfig;

		private SubtitlesController _subtitlesController;

		private RepliqueList.Lang _currentLang;

		private readonly List<RepliqueButtonView> _repliqueButtons;

		private int _selectedLevelIndex;

		private readonly CompositeMessagesDynamic _buttonClickSubscriptions;

		private readonly SubtitleTimings _recordingSubtitleTimings;

		private bool _recordingTimings;

		private bool _replayingTimings;

		private int _currentRecordingWord;

		private int _selectedRepliqueIndex;

		private RepliqueButtonView _currentRepliqueButton;

		private Replique _currentReplique;

		private float _audioPlaybackSpeed;

		private int _textWordCount;

		private string _textStr;

		private bool _mousePressed;

#if PINWORLD_ENABLE_FMOD
		private static BaseSoundSFX.EventInfo _currentEventInfo;
#endif

		private GameSettings _gameSettings;

		private readonly RepliqueTimingsData _repliqueTimingsData;

		private readonly HashSet<string> _changedRepliqueGuids;

		private int _dropdownShowFrame;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

#if PINWORLD_ENABLE_LOCALIZATION
		private void OnLocaleChanged(Locale locale)
		{
		}
#endif

		private void OnVoiceLangChanged(string obj)
		{
		}

		private void InitLevelDropdown()
		{
		}

		public void OnDropdownShow()
		{
		}

		private void UpdateRepliqueButtons()
		{
		}

		private void OnRepliqueButtonClick(RepliqueButtonView repliqueButtonView)
		{
		}

		private void SetSelectedRepliqueButton(RepliqueButtonView repliqueButtonView)
		{
		}

		private void SetSelectedRepliqueIndex(int i)
		{
		}

		private void UpdateValidSprites()
		{
		}

		private bool CheckValidLevel(int index)
		{
			return false;
		}

		private bool CheckValidRepliqueList(RepliqueList repliqueLists)
		{
			return false;
		}

		private bool CheckValidReplique(Replique replique)
		{
			return false;
		}

		private void OnLevelDropdownChanged(int levelIndex)
		{
		}

		private void UpdateRepliqueText(RepliqueButtonView currentRepliqueButton)
		{
		}

		private void UpdateRepliqueText(RepliqueList repliqueList, Replique replique)
		{
		}

		private void UpdateColorizedText(string textStr)
		{
		}

		public static void ColorEvenWordsByStringParser(TMP_Text tmpText, Color32 normalColor, Color32 evenWordColor)
		{
		}

		private static void SetCharacterColor(TMP_TextInfo textInfo, int charIndex, Color32 color)
		{
		}

		private int GetWordCount(Replique replique)
		{
			return 0;
		}

		private int GetRecordedWordEndIndex(string textStr)
		{
			return 0;
		}

		private void OnRecordButtonClicked()
		{
		}

		private void OnCancelButtonClicked()
		{
		}

		private void OnClearButtonClicked()
		{
		}

		private void OnApplyButtonClicked()
		{
		}

		private void OnReplayButtonClicked()
		{
		}

		private void CancelReplay()
		{
		}

		private void OnRecordSpeedChanged(float value)
		{
		}

		private void OnFontSizeChanged(float value)
		{
		}

#if PINWORLD_ENABLE_FMOD
		private bool PlayAudio(EventReference eventReference, float pitch)
		{
			return false;
		}
#endif

		private void StopAudio()
		{
		}

		private void Update()
		{
		}

		private void DoTimingsReplay(SubtitleTimings subtitleTimings)
		{
		}

		private void DoTimingsInput(int maxWordCount)
		{
		}

		private void IncrementRecordingWord()
		{
		}

#if PINWORLD_ENABLE_FMOD
		private static bool FMODGetAudioPosition(out float playbackTime)
		{
			playbackTime = default;
			return false;
		}
#endif

		private bool GetSubtitleTime(out float playbackTime)
		{
			playbackTime = default;
			return false;
		}

		private void UpdateButtonsState()
		{
		}

#if PINWORLD_ENABLE_FMOD
		public static BaseSoundSFX.EventInfo CreateEventInstance(EventReference eventReference, bool autoPlay)
		{
			return default;
		}
#endif

		public void OnTextMouseDown()
		{
		}

		private void UpdateMouseInput()
		{
		}

		private static bool TryGetCharacterIndex(TextMeshProUGUI text, Vector3 screenPosition, out int stringIndex, out int characterInfoIndex, out int wordInfoIndex)
		{
			stringIndex = default;
			characterInfoIndex = default;
			wordInfoIndex = default;
			return false;
		}

		private void OnExportButtonClicked()
		{
		}

		private void OnImportButtonClicked()
		{
		}

		private void OnOpenFolderButtonClicked()
		{
		}

		private void OnUpdateLocalizationButtonClicked()
		{
		}

		private void AutoImport()
		{
		}

		private void ImportData(RepliqueTimingsData importedData)
		{
		}

		private RepliqueList GetRepliqueListByEntry(RepliqueDataEntry entry)
		{
			return null;
		}

		private static void ExportToDefaultPath(RepliqueTimingsData data)
		{
		}

		private static string GetDefaultExportDirectoryPath()
		{
			return null;
		}

		private static string GetDefaultExportPath()
		{
			return null;
		}

		private static void ExportWithWindowsDialog(RepliqueTimingsData data)
		{
		}

		public static RepliqueTimingsData ImportWithWindowsDialog()
		{
			return null;
		}
	}
}
