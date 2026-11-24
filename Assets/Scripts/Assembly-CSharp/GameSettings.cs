using Common.Data;
using UnityEngine;

public class GameSettings : BaseGameSettings<GameSettings>
{
	public readonly Property<int> m_sessionCount;

	public readonly Property<bool> m_migratedLocalSettings;

	public readonly HandledProperty<string> m_uniqueShortId;

	public readonly Property<long> m_registeredUnixTime;

	public readonly HandledProperty<bool> m_correctlySettingsSaved;

	public readonly Property<string> m_currentLang;

	public readonly HandledProperty<string> m_currentVoiceLang;

	public readonly HandledProperty<bool> m_voiceoverEnabled;

	public readonly HandledProperty<bool> m_subtitlesEnabled;

	public readonly HandledProperty<int> m_subtitlesSize;

	public readonly HandledProperty<int> m_subtitlesBackground;

	public readonly HandledProperty<bool> m_cameraIdleAnimation;

	public readonly HandledProperty<int> m_feedbackOpenCount;

	public readonly HandledProperty<long> m_lastFeedbackOpenUnixTime;

	public readonly HandledProperty<bool> m_photoModeTutorialCompleted;

	public readonly HandledProperty<float> m_objectSnapRadiusMultiplier;

	public readonly HandledProperty<string> m_audioDeviceName;

	public readonly HandledProperty<float> m_masterVolume;

	public readonly HandledProperty<float> m_soundVolume;

	public readonly HandledProperty<float> m_musicVolume;

	public readonly HandledProperty<float> m_voiceVolume;

	public readonly HandledProperty<float> m_ambientVolume;

	public readonly HandledProperty<int> m_fullScreenModeOld;

	public readonly HandledProperty<bool> m_brightnessAdjustedOld;

	public readonly HandledProperty<int> m_screenResolutionWidthOld;

	public readonly HandledProperty<int> m_screenResolutionHeightOld;

	public readonly HandledProperty<int> m_vsyncOld;

	public readonly HandledProperty<int> m_frameRateLimitOld;

	public readonly HandledProperty<float> m_brightnessOld;

	public readonly HandledProperty<float> m_contrastOld;

	public readonly HandledProperty<int> m_shadowsQualityOld;

	public readonly HandledProperty<int> m_antialiasingOld;

	public readonly HandledProperty<int> m_waterReflectionsOld;

	public readonly HandledProperty<bool> m_waterInteractiveOld;

	public readonly HandledProperty<int> m_waterQualityOld;

	public readonly HandledProperty<bool> m_depthOfFieldOld;

	public readonly HandledProperty<bool> m_cloudsShadowsOld;

	public readonly HandledProperty<bool> m_gamepadVibration;

	public readonly HandledProperty<float> m_gamepadCursorSpeed;

	public readonly HandledProperty<float> m_gamepadCameraSpeed;

	public readonly HandledProperty<float> m_gamepadCursorSize;

	public readonly HandledProperty<float> m_gamepadStickDeadZone;

	public readonly HandledProperty<bool> m_gamepadCameraInverseX;

	public readonly HandledProperty<bool> m_gamepadCameraInverseY;

	public readonly HandledProperty<bool> m_cameraRotationByGyroscope;

	public readonly HandledProperty<int> m_colorBlindMode;

	public readonly HandledProperty<int> m_adaptiveAssistanceMode;

	public readonly HandledProperty<int> m_hintColorMode;

	public readonly HandledProperty<int> m_cursorColorMode;

	public readonly HandledProperty<int> m_foxySkin;

	public readonly HandledProperty<int> m_benSkin;

	public readonly HandledProperty<bool> m_hintsEnabled;

	public readonly HandledProperty<bool> m_hintShowed;

	public readonly HandledProperty<bool> m_panelScrolled;

	private readonly bool _isFirstRun;

	public bool m_isFirstRun => false;

	public bool IsGamepadVibrationEnabled()
	{
		return false;
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void OnInitializeOnLoad()
	{
	}

	public void ResetOnlyProgressSettings()
	{
	}

	public static string NewShortId(int length)
	{
		return null;
	}
}
