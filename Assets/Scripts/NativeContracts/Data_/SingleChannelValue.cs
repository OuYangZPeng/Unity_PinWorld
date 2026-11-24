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
namespace Data
{
	public abstract class SingleChannelValue<T> where T : IComparable<T>
	{
		public readonly Message<T> m_onChanged;

		protected readonly Dictionary<string, T> m_additionalValues;

		public T m_totalValue { get; protected set; }

		public bool GetChannelValue(string key, out T value)
		{
			value = default;
			return false;
		}

		public void SetChannelValue(string key, T value)
		{
		}

		public void RemoveChannelValue(string key)
		{
		}

		public void Clear()
		{
		}

		protected abstract void CalcAdditionalSum();
	}

}
