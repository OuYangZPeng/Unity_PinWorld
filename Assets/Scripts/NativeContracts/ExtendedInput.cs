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
public class ExtendedInput<T> where T : ExtendedInput<T>
{
	public static bool keyboardEnabled;

	public static bool mouseEnabled;

	private static readonly HashSet<Type> _disabledSet;

	public static Vector3 mousePosition
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public static Vector2 mouseScrollDelta
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public static bool anyKey => false;

	public static bool anyKeyDown => false;

	public static int touchCount => 0;

	static ExtendedInput()
	{
	}

	public static void SetAnyEnabled(bool enabled)
	{
	}

	public static void SetAnyEnabledByChannel<V>(bool enabled)
	{
	}

	public static void SetAnyEnabledByChannel(bool enabled, Type t)
	{
	}

	public static void ClearChannels()
	{
	}

	public static float GetAxis(string axisName)
	{
		return 0f;
	}

	public static float GetAxisRaw(string axisName)
	{
		return 0f;
	}

	public static bool GetButton(string buttonName)
	{
		return false;
	}

	public static bool GetButtonDown(string buttonName)
	{
		return false;
	}

	public static bool GetButtonUp(string buttonName)
	{
		return false;
	}

	public static bool GetKey(string name)
	{
		return false;
	}

	public static bool GetKey(KeyCode key)
	{
		return false;
	}

	public static bool GetKeyDown(string name)
	{
		return false;
	}

	public static bool GetKeyDown(KeyCode key)
	{
		return false;
	}

	public static bool GetKeyUp(string name)
	{
		return false;
	}

	public static bool GetKeyUp(KeyCode key)
	{
		return false;
	}

	public static bool GetMouseButton(int button)
	{
		return false;
	}

	public static bool GetMouseButtonDown(int button)
	{
		return false;
	}

	public static bool GetMouseButtonUp(int button)
	{
		return false;
	}

	public static Touch GetTouch(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}
}
