using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Data;

public class CustomData
{
	private readonly Dictionary<string, bool> _customDataBool;

	private readonly Dictionary<string, int> _customDataInt;

	private readonly Dictionary<string, float> _customDataFloat;

	private readonly Dictionary<string, string> _customDataString;

	private bool _isDirty;

	private readonly BinaryBuffer _binaryBuffer;

	public void Clear()
	{
	}

	private void SerializeToData()
	{
	}

	public byte[] GetSerializedData(out int count)
	{
		count = default;
		return null;
	}

	public void Serialize(BinaryWriter stream)
	{
	}

	public void Deserialize(BinaryReader stream)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool GetCustomBool(string key, bool defaultValue)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool TryGetCustomBool(string key, bool defaultValue, out bool result)
	{
		result = default;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void SetCustomBool(string key, bool value)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int GetCustomInt(string key, int defaultValue)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool TryGetCustomInt(string key, int defaultValue, out int result)
	{
		result = default;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void SetCustomInt(string key, int value)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public float GetCustomFloat(string key, float defaultValue)
	{
		return 0f;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void SetCustomFloat(string key, float value)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public string GetCustomString(string key, string defaultValue)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void SetCustomString(string key, string value)
	{
	}

	public bool AddFrom(CustomData other)
	{
		return false;
	}
}
