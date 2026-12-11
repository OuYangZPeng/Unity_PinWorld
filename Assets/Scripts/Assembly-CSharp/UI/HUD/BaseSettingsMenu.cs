using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif
using UnityEngine.UI;

namespace UI.HUD
{
	public class BaseSettingsMenu : MonoBehaviour
	{
		[RequiredField]
		[SerializeField]
		private ButtonCheckBox _hintsCheckBox;

		[RequiredField]
		[SerializeField]
		private ButtonCheckBox _subtitlesCheckBox;

		[RequiredField]
		[SerializeField]
		private ButtonCheckBox _vibrationCheckBox;

		[RequiredField]
		[SerializeField]
		private Slider _soundVolumeSlider;

		[RequiredField]
		[SerializeField]
		private Slider _musicVolumeSlider;

		[RequiredField]
		[SerializeField]
		private Slider _voiceVolumeSlider;

		[RequiredField]
		[SerializeField]
		private PauseLangButton[] _langButtons;

		[RequiredField]
		[SerializeField]
		private BaseSoundSFX _sliderChangeSound;

		private PauseLangButton _selectedLangButton;

		protected virtual void Awake()
		{
		}

		protected virtual void OnEnable()
		{
		}

		protected virtual void OnDisable()
		{
		}

#if PINWORLD_ENABLE_LOCALIZATION
		private void OnLanguageChanged(Locale currentLocale)
		{
		}
#endif

		private void OnDestroy()
		{
		}

		private void OnHintsToggle(bool isChecked)
		{
		}

		private void OnSubtitlesToggle(bool isChecked)
		{
		}

		private void OnVibrationToggle(bool isChecked)
		{
		}

		private void OnLangButtonClick(PauseLangButton langButton)
		{
		}

		private void OnSoundVolumeChanged(float value)
		{
		}

		private void OnMusicVolumeChanged(float value)
		{
		}

		private void OnVoiceVolumeChanged(float value)
		{
		}
	}
}
