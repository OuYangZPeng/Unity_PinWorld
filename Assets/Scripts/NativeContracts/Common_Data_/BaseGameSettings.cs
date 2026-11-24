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
namespace Common.Data
{
	public abstract class BaseGameSettings<T> : Singleton<T> where T : Singleton<T>, new()
	{
		public const string FILE_NAME_0 = "MainGameSettings0.dat";

		public const string FILE_NAME_1 = "MainGameSettings1.dat";

		private readonly List<IProperty> _allValues;

		private readonly BinaryPlayerPrefs _binaryPlayerPrefs;

		private bool _saveEnabled;

		public void SetSaveEnabled(bool saveEnabled)
		{
		}

		protected static void GetFilePath(out string path0, out string path1)
		{
			path0 = null;
			path1 = null;
		}

		protected void CheckFields()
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
	}

}
