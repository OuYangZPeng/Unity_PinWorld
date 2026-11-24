using System;
using System.Collections.Generic;
using System.IO;
using Data;

public class LevelData
{
	public byte[] m_levelGuidBytes;

	private Guid _levelGuid;

	private bool _isCompleted;

	private int _completedCount;

	[Obsolete]
	private int _currentStoryIndex;

	[Obsolete]
	private int _placedStoryObjects;

	private float _passedTime;

	private readonly HashSet<string> _playedRepliqueGuids;

	private readonly List<ObjectPartData> _objectPartDatas;

	private readonly CustomData _customData;

	private readonly CustomData _nonSavedCustomData;

	private bool? _nonSavedIsCompleted;

	private int? _nonSavedCompletedCount;

	private float? _nonSavedPassedTime;

	private readonly List<ObjectPartData> _nonSavedObjectPartDatas;

	private readonly HashSet<string> _nonSavedPlayedRepliqueGuids;

	private readonly BinaryBuffer _binaryBuffer;

	private bool _isDirty;

	private bool _saveEnabled;

	public Guid m_levelGuid
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public bool m_saveEnabled => false;

	public bool m_isCompleted => false;

	public int m_objectPartDatasCount => 0;

	public int m_completedCount => 0;

	public float m_passedTime
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public void Clear()
	{
	}

	public void SerializeToData()
	{
	}

	public void Serialize(BinaryWriter stream)
	{
	}

	public void Deserialize(BinaryReader stream, int version)
	{
	}

	public List<ObjectPartData> GetObjectPartDatas()
	{
		return null;
	}

	public bool IsPlayedReplique(in string guid)
	{
		return false;
	}

	internal void SetIsCompleted_internal(bool value)
	{
	}

	public void SetCompletedCount(int value)
	{
	}

	public int GetCustomInt(string key, int defaultValue)
	{
		return 0;
	}

	public void SetCustomInt(string key, int value)
	{
	}

	public bool GetCustomBool(string key, bool defaultValue)
	{
		return false;
	}

	public void SetCustomBool(string key, bool value)
	{
	}

	public void SetCompleted()
	{
	}

	public void SetObjectPlacedByGuid(Guid guid)
	{
	}

	public void SetPlayedReplique(string repliqueGUID)
	{
	}

	public void SetSaveEnabled(bool saveEnabled)
	{
	}

	private void ApplyNonSavedData()
	{
	}

	public void DiscardNonSavedData()
	{
	}

	public bool NeedShowTitle()
	{
		return false;
	}
}
