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
	public class RmqQueue<T> where T : IComparable<T>
	{
		public readonly int m_powerOfTwo;

		public readonly int m_size;

		private int _pos;

		private readonly T[] _tree;

		public RmqQueue(int powerOfTwo, T initialValue)
		{
		}

		public RmqQueue(int powerOfTwo, T[] initialData)
		{
		}

		public T PushAndPop(T element)
		{
			return default;
		}

		public T MaximumOn(int left, int right)
		{
			return default;
		}

		private T MaximumOn(int v, int leftLeaf, int rightLeaf, int left, int right)
		{
			return default;
		}

		private void Construct()
		{
		}

		private static T Max(T a, T b)
		{
			return default;
		}
	}

}
