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
public static class ComponentExtension
{
	public static T GetComponentInObjectOrParent<T>(this Component self, bool includeInactive)
	{
		return default;
	}

	public static T GetComponentInObjectOrChildren<T>(this Component self, bool includeInactive)
	{
		return default;
	}

	public static void GetComponent<T>(this MonoBehaviour self, out T component)
	{
		component = default;
	}
}
