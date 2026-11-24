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
	[Obsolete]
	public class ChannelMultiplierFloat
	{
		public readonly Message<float, float> m_onValueChanged;

		protected readonly Dictionary<string, float> _multiplierValues;

		private float _totalMultiplier;

		public float currentValue
		{
			get
			{
				return 0f;
			}
			protected set
			{
			}
		}

		public void SetMultiplierValue(string key, float value)
		{
		}

		public void RemoveMultiplierValue(string key)
		{
		}

		public void Clear()
		{
		}

		protected void CalcTotalMultiplier()
		{
		}
	}

}
