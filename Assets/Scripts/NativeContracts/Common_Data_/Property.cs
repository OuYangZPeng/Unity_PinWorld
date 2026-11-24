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
	public class Property<T> : IProperty
	{
		private readonly string _settingName;

		private readonly T _defaultValue;

		protected T _value;

		private BinaryPlayerPrefs _playerPrefs;

		public string m_settingName => null;

		public virtual T m_value
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public Property(string settingName, T defaultValue)
		{
		}

		public void LoadSetting()
		{
		}

		public void SaveSetting(bool saveToDisk = true)
		{
		}

		public void SetAndSave(T value)
		{
		}

		public void ResetSetting()
		{
		}

		public void SetPlayerPrefs(BinaryPlayerPrefs playerPrefs)
		{
		}
	}

}
