using System;
using System.IO;
using Data;

public class ObjectPartData
{
	public Guid m_guid;

	public byte[] m_guidBytes;

	public bool m_placed;

	private readonly BinaryBuffer _binaryBuffer;

	private bool _isDirty;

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

	public void SetDirty()
	{
	}
}
