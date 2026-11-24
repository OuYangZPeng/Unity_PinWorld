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
public static class Vector2Extension
{
	public static float RandomRangeXY(this Vector2 a)
	{
		return 0f;
	}

	public static int ClassifyToLine(this Vector2 self, Vector2 start, Vector2 end)
	{
		return 0;
	}

	public static int ClassifyToVector(this Vector2 self, Vector2 normal)
	{
		return 0;
	}

	public static float ProjectionOn(this Vector2 self, Vector2 other)
	{
		return 0f;
	}

	public static float ProjectionOnNormalized(this Vector2 self, Vector2 normalizedOther)
	{
		return 0f;
	}

	public static Vector2 ProjectOn(this Vector2 self, Vector2 other)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public static Vector2 ProjectOnNormalized(this Vector2 self, Vector2 normalizedOther)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public static float DistanceToSegment(this Vector2 pos, Vector2 a, Vector2 b)
	{
		return 0f;
	}

	public static bool GetIntersectionLines(Vector2 a1, Vector2 a2, Vector2 b1, Vector2 b2, out Vector2 res)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		res = default;
		return false;
	}
}
