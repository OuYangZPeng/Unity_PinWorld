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
public static class ExtendedAllInputs
{
	private static Action<bool> _setAnyEnabled;

	private static Action<bool, Type> _setAnyEnabledByChannel;

	private static Action _clearChannels;

	public static void SetActiveAll(bool active)
	{
	}

	public static void SetActiveAllByChannel<T>(bool active)
	{
	}

	public static void ClearChannels()
	{
	}

	internal static void AddInput<T>() where T : ExtendedInput<T>
	{
	}
}
