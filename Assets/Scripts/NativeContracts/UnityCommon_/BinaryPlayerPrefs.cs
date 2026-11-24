using Object = UnityEngine.Object;
using Component = UnityEngine.Component;
using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GD.MinMaxSlider;
using Sirenix.OdinInspector;
using UnityCommon;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Utilities.Math;
using Utilities.Patterns;
namespace UnityCommon
{
	public class BinaryPlayerPrefs
	{
		private const int FORMAT_VERSION = 2;

		private const int FILE_FORMAT_VERSION = 10;

		private readonly Dictionary<string, int> _intData;

		private readonly Dictionary<string, long> _longData;

		private readonly Dictionary<string, float> _floatData;

		private readonly Dictionary<string, string> _stringData;

		private readonly Dictionary<string, byte[]> _byteArrayData;

		private readonly string _filePath0;

		private readonly string _filePath1;

		private readonly byte[] _data;

		private byte[] _savedData;

		private int _savedDataLength;

		private bool _saveEnabled;

		private int _lastSavedFileIndex;

		private int _fileGenCounter;

		public BinaryPlayerPrefs(string filePath0, string filePath1, byte[] data = null)
		{
		}

		public void SetInt(string key, int value)
		{
		}

		public int GetInt(string key, int defaultValue = 0)
		{
			return 0;
		}

		public void SetLong(string key, long value)
		{
		}

		public long GetLong(string key, long defaultValue = 0L)
		{
			return 0L;
		}

		public void SetFloat(string key, float value)
		{
		}

		public float GetFloat(string key, float defaultValue = 0f)
		{
			return 0f;
		}

		public void SetString(string key, string value)
		{
		}

		public string GetString(string key, string defaultValue)
		{
			return null;
		}

		public void SetBytes(string key, byte[] value)
		{
		}

		public byte[] GetBytes(string key)
		{
			return null;
		}

		public bool HasInt(string key)
		{
			return false;
		}

		public bool HasLong(string key)
		{
			return false;
		}

		public bool HasFloat(string key)
		{
			return false;
		}

		public bool HasString(string key)
		{
			return false;
		}

		public bool HasBytes(string key)
		{
			return false;
		}

		public void DeleteKey(string key)
		{
		}

		public void DeleteAll()
		{
		}

		private void LoadSettings()
		{
		}

		public void Save()
		{
		}

		private bool IsDirty(byte[] data, int dataLength)
		{
			return false;
		}

		private void CacheData(byte[] data, int dataLength)
		{
		}

		public byte[] GetSerializedData(out int dataLength)
		{
			dataLength = default;
			return null;
		}

		public void SetSaveEnabled(bool saveEnabled)
		{
		}
	}

}
