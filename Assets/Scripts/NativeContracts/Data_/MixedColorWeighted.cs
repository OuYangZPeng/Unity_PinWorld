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
	public class MixedColorWeighted
	{
		public enum MixMode
		{
			Add,
			Multiply
		}

		private class ColorInfo
		{
			public Color color;

			public float weight;

			public ColorInfo(Color color, float weight)
			{
			}
		}

		private readonly Dictionary<string, int> _channelsMap;

		private readonly List<ColorInfo> _colors;

		private readonly Color _defaultColor;

		private readonly float _defaultWeight;

		public MixedColorWeighted(Color defaultColor, float defaultWeight)
		{
		}

		public int ChannelToId(string channel)
		{
			return 0;
		}

		public void SetColor(int channelId, Color color, float weight)
		{
		}

		public Color CalcTotalColorAdd(Color targetColor)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}

		public Color CalcTotalColorMultiply(Color targetColor)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

}
