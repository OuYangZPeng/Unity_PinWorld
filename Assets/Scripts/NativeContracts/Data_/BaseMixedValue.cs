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
	public abstract class BaseMixedValue<TKey, T> where T : IEquatable<T>
	{
		public readonly Message<T> m_onValueChanged;

		private readonly Dictionary<TKey, int> _channelsMap;

		private readonly List<T> _values;

		private T _defaultValue;

		private T _totalValue;

		public int m_channelsCount => 0;

		public IReadOnlyDictionary<TKey, int> m_channelsMap => null;

		public T m_totalValue => default;

		protected BaseMixedValue(T defaultValue)
		{
		}

		public void CopyFrom(BaseMixedValue<TKey, T> other)
		{
		}

		public int ChannelToId(TKey channel)
		{
			return 0;
		}

		public void SetDefaultValue(T value)
		{
		}

		public void SetValue(int channelId, T value)
		{
		}

		public void SetValueByChannel(TKey channel, T value)
		{
		}

		public T GetValue(int channelId)
		{
			return default;
		}

		private T CalcTotalValue()
		{
			return default;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		protected abstract T Combine(T a, T b);
	}

}
