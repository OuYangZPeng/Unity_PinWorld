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
namespace Utilities.Math
{
	public class DisjointSetUnion<T> : IDisointSetUnion<T>
	{
		private List<int> _parentId;

		private List<T> _values;

		private Dictionary<T, int> _valueToId;

		public DisjointSetUnion(T[] initialValues)
		{
		}

		public DisjointSetUnion()
		{
		}

		public void AddValue(T value)
		{
		}

		public int FindUnionId(T value)
		{
			return 0;
		}

		private int FindRoot(int id)
		{
			return 0;
		}

		public bool AreInSameUnion(T a, T b)
		{
			return false;
		}

		public T Join(T a, T b)
		{
			return default;
		}

		public int ValueCount()
		{
			return 0;
		}
	}

}
