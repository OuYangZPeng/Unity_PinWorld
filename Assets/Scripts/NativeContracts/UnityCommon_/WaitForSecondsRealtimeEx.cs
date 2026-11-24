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
namespace UnityCommon
{
	public class WaitForSecondsRealtimeEx : CustomYieldInstruction
	{
		

		

		

		private float _delay;

		private float _timeToComplete;

		public override bool keepWaiting => false;

		public WaitForSecondsRealtimeEx(float delay)
		{
		}

		public void SetDelay(float delay)
		{
		}

		private void ResetInternal()
		{
		}

		public override void Reset()
		{
		}

		public static IEnumerator Wait(float delay)
		{
			return null;
		}

		public static IEnumerator UnscaledTimer(float duration, Func<float, bool> onProgress, float maxDt = 9999f)
		{
			return null;
		}

		public static IEnumerator UnscaledTimer(float duration, Action<float> onProgress, float maxDt = 9999f)
		{
			return null;
		}
	}

}
