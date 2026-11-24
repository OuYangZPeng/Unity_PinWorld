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
	public class RandomShuffler
	{
		private readonly Dictionary<int, ShuffledArray<int>> _shuffledValues;

		private ShuffledArray<int> CreateShuffledInts(int size)
		{
			return null;
		}

		public int GetNext(int size)
		{
			return 0;
		}

		public T GetNext<T>(IReadOnlyList<T> list)
		{
			return default;
		}
	}

}
