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
public static class UnityEventExtention
{
	private static readonly FieldInfo CALLS_INFO;

	private static readonly PropertyInfo COUNT_INFO;

	private static readonly object[] EMPTY_ARRAY;

	private static readonly int EMPTY_EVENT_HASH;

	static UnityEventExtention()
	{
	}

	public static int GetListenersCount(this UnityEvent e)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void TryInvokeWithContext(this UnityEvent e, Object context)
	{
	}
}
