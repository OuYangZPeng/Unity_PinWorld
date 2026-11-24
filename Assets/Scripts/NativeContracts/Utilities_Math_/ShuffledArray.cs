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
	public class ShuffledArray<TElement>
	{
		private int _pos;

		private readonly TElement[] _data;

		private readonly System.Random _random;

		public ShuffledArray(TElement[] data, bool copy = true)
		{
		}

		public TElement GetNext()
		{
			return default;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Shuffle()
		{
		}

		private void Shuffle(bool dontRepeat)
		{
		}
	}

}
