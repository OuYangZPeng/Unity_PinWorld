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
	public readonly struct LogRangeConverter
	{
		public readonly float m_minValue;

		public readonly float m_maxValue;

		private readonly float _a;

		private readonly float _b;

		private readonly float _c;

		public LogRangeConverter(float minValue, float centerValue, float maxValue)
		{
			m_minValue = 0f;
			m_maxValue = 0f;
			_a = 0f;
			_b = 0f;
			_c = 0f;
		}

		public float ToRange(float value01)
		{
			return 0f;
		}

		public float ToNormalized(float rangeValue)
		{
			return 0f;
		}

		private static float Log(float x)
		{
			return 0f;
		}
	}

}
