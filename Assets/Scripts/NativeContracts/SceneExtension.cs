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
public static class SceneExtension
{
	private static readonly List<GameObject> GAME_OBJECTS_TMP;

	public static T FindObjectOfTypeInScene<T>(this Scene self) where T : Component
	{
		return default;
	}

	public static Component FindObjectOfTypeInScene(this Scene self, Type type)
	{
		return null;
	}

	public static void FindObjectsOfTypeInScene<T>(this Scene self, ref List<T> objects) where T : Component
	{
	}

	public static GameObject FindRootObjectByName(this Scene self, string name)
	{
		return null;
	}
}
