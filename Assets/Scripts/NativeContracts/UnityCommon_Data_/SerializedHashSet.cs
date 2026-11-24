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
namespace UnityCommon.Data
{
	[Serializable]
	public abstract class SerializedHashSet<T> : ISerializationCallbackReceiver, IEnumerable<T>, IEnumerable
	{
		[Serializable]
		public class Type : SerializedHashSet<T>
		{
		}

		[SerializeField]
		private List<T> _keys;

		private HashSet<T> _hashset;

		private bool _dirty;

		public int Count => 0;

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		private void EnsureDeserialized()
		{
		}

		public void Clear()
		{
		}

		public void Add(T item)
		{
		}

		public void Remove(T item)
		{
		}

		public bool Contains(T item)
		{
			return false;
		}

		public IEnumerator<T> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

}
