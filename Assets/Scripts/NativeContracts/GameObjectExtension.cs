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
public static class GameObjectExtension
{
	private static readonly List<Renderer> _RENDERERS;

	public static void AddComponent<T>(this GameObject obj, out T result) where T : Component
	{
		result = default;
	}

	public static void SetLayerRecursively(this GameObject obj, int layer)
	{
	}

	public static void ReplaceLayerRecursively(this GameObject obj, int oldLayer, int newLayer)
	{
	}

	public static GameObject GetClone(this GameObject obj, object diContainer = null)
	{
		return null;
	}

	public static GameObject CloneWithParents(this GameObject obj, bool cloneSelf = true, object diContainer = null)
	{
		return null;
	}

	public static GameObject CloneWithParents2(this GameObject obj, bool cloneSelf = true, bool createRoot = true, object diContainer = null)
	{
		return null;
	}

	private static void RemoveAllNonScaledObjects(Transform obj)
	{
	}

	public static Bounds GetObjectBounds(this GameObject obj, bool assert = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public static string GetFullPathName(this Transform t, bool includeSceneName)
	{
		return null;
	}
}
