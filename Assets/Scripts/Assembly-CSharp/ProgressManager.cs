using System;
using System.Collections.Generic;
using System.IO;
using Systems;
using UnityEngine;

public class ProgressManager : ILateTickable, IInitializable, IDisposable
{
	private static ProgressManager _Instance;

	private const int FORMAT_VERSION = 5;

	private const int FILE_FORMAT_VERSION = 10;

	public const string FILE_NAME_0 = "MainProgress0.dat";

	public const string FILE_NAME_1 = "MainProgress1.dat";

	private const string OBJECTS_COUNT_KEY = "OBJECTS_COUNT";

	public readonly Message m_onBeforeSave;

	public readonly List<LevelData> m_levelDatas;

	public readonly CustomData m_customData;

	private ApplicationCallbacks _applicationCallbacks;

	private readonly string _filePath0;

	private readonly string _filePath1;

	private bool _needSave;

	private readonly Dictionary<string, LevelData> _levelDataMap;

	private bool _progressCleared;

	private int _lastSavedFileIndex;

	private int _fileGenCounter;

	private int _placedObjectsCount;

	public static ProgressManager m_Instance => null;

	public void Initialize()
	{
	}

	public void Dispose()
	{
	}

	private void OnApplicationFocus(bool focus)
	{
	}

	private void OnApplicationPause(bool paused)
	{
	}

	private void OnApplicationQuit()
	{
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void OnInitializeOnLoad()
	{
	}

	public static string GetProgressFolder()
	{
		return null;
	}

	public static string GetProgressPath0()
	{
		return null;
	}

	public static string GetProgressPath1()
	{
		return null;
	}

	public void SetDirty()
	{
	}

	public void SaveDataImmediate()
	{
	}

	public void GetSerializedData(out byte[] data, out int dataLength)
	{
		data = null;
		dataLength = default;
	}

	public byte[] GetSerializedDataCopy()
	{
		return null;
	}

	private static bool SkipProgress()
	{
		return false;
	}

	public void LoadData()
	{
	}

	public void Clear()
	{
	}

	public void LoadFromBinary(byte[] data, string actualFilePath = null)
	{
	}

	public void ClearProgress()
	{
	}

	public void Serialize(BinaryWriter stream)
	{
	}

	public void Deserialize(BinaryReader stream, int version)
	{
	}

	public LevelData GetOrCreateLevelByGuid(Guid guid)
	{
		return null;
	}

	public LevelData GetLevelByGuid(string guid)
	{
		return null;
	}

	public int GetPlacedObjectsCount()
	{
		return 0;
	}

	public void SetPlacedObjectsCount(int value)
	{
	}

	public bool IsPlayedReplique(string levelGuidStr, string repliqueGUID)
	{
		return false;
	}

	private void FillDataInfo()
	{
	}

	public void LateTick()
	{
	}

	public void SaveIfDirtiedImmediate()
	{
	}
}
