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
public static class EventSystemExtensions
{
	private static readonly List<RaycastResult> RAYCAST_RESULTS;

	public static bool CheckMouseOverUI(this EventSystem eventSystem, Vector2 mousePosition, LayerMask blockLayer)
	{
		return false;
	}

	public static RaycastResult RaycastUI(this EventSystem eventSystem, Vector2 mousePosition, LayerMask blockLayer)
	{
		return default;
	}
}
