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
	public abstract class ChannelValue<T> where T : IComparable<T>
	{
		public readonly Message<T, T> m_onValueChanged;

		private T _currentValue;

		protected T _baseValue;

		protected readonly Dictionary<string, T> _additionalValues;

		protected readonly Dictionary<string, float> _multiplierValues;

		public T m_currentValue
		{
			get
			{
				return default;
			}
			protected set
			{
			}
		}

		public T m_additionalValue { get; protected set; }

		public float m_valueMultiplier { get; protected set; }

		public void SetBaseValue(T value)
		{
		}

		public void SetAdditionalValue(string key, T value)
		{
		}

		public void RemoveAdditionalValue(string key)
		{
		}

		public void SetMultiplierValue(string key, float value)
		{
		}

		public void RemoveMultiplierValue(string key)
		{
		}

		public void SetMultiplierAndAdditionalValue(string key, float multiplier, T additional)
		{
		}

		public void Clear()
		{
		}

		protected void CalcTotalMultiplier()
		{
		}

		protected abstract void CalcAdditionalSum();

		protected abstract void CalcSum();
	}

}
