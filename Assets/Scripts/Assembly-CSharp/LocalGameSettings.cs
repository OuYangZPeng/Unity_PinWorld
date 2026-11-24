using System.Collections.Generic;
using Common.Data;
using UnityCommon;
using UnityEngine;
using Utilities.Patterns;

public class LocalGameSettings : Singleton<LocalGameSettings>
{
	public const string FILE_NAME_0 = "MainLocalSettings0.dat";

	public const string FILE_NAME_1 = "MainLocalSettings1.dat";

	public readonly HandledProperty<bool> m_localSettingsMigrated;

	public readonly HandledProperty<int> m_fullScreenMode;

	public readonly HandledProperty<bool> m_brightnessAdjusted;

	private readonly HandledProperty<int> _screenResolutionWidth;

	private readonly HandledProperty<int> _screenResolutionHeight;

	public readonly Message<Vector2Int> m_onScreenResolutionChanged;

	public readonly HandledProperty<int> m_vsync;

	public readonly HandledProperty<int> m_frameRateLimit;

	public readonly HandledProperty<float> m_brightness;

	public readonly HandledProperty<float> m_contrast;

	public readonly HandledProperty<int> m_shadowsQuality;

	public readonly HandledProperty<int> m_antialiasing;

	public readonly HandledProperty<int> m_waterReflections;

	public readonly HandledProperty<bool> m_waterInteractive;

	public readonly HandledProperty<int> m_waterQuality;

	public readonly HandledProperty<bool> m_depthOfField;

	public readonly HandledProperty<bool> m_cloudsShadows;

	public readonly HandledProperty<long> m_generatedQRTimestamp;

	public readonly HandledProperty<string> m_generatedQRUrl;

	private readonly Resolution _defaultScreenResolution;

	private readonly List<IProperty> _allValues;

	private readonly BinaryPlayerPrefs _binaryPlayerPrefs;

	private bool _saveEnabled;

	public Resolution m_defaultScreenResolution => default;

	public Vector2Int m_screenResolution
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void OnInitializeOnLoad()
	{
	}

	private void MigrateFromGameSettings()
	{
	}

	protected void CheckFields()
	{
	}

	public void SetSaveEnabled(bool saveEnabled)
	{
	}

	public void LoadSettings()
	{
	}

	public void SaveSettings()
	{
	}

	public byte[] SaveAsBinary(out int dataLength)
	{
		dataLength = default;
		return null;
	}

	public void ResetSettings()
	{
	}

	protected static void GetFilePath(out string path0, out string path1)
	{
		path0 = null;
		path1 = null;
	}
}
