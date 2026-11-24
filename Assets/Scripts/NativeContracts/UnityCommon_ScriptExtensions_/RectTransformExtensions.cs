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
namespace UnityCommon.ScriptExtensions
{
	public static class RectTransformExtensions
	{
		public enum AnchorMode
		{
			PreserveAnchors,
			SetAnchorsToScreenRect
		}

		private static readonly Vector3[] TARGET_WORLD_CORNERS;

		private static void GetWorldAnchors(RectTransform t, out Vector3 worldMin, out Vector3 worldMax)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			worldMin = default;
			worldMax = default;
		}

		public static void GetAnchorsFor(Vector3? cameraPos, RectTransform sourceParent, RectTransform target, out Vector2 localAnchorMin, out Vector2 localAnchorMax)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			localAnchorMin = default;
			localAnchorMax = default;
		}

		private static float InverseLerp(float a, float b, float value)
		{
			return 0f;
		}

		public static void SnapToOtherTransform(this RectTransform source, RectTransform other, Vector3? cameraPos)
		{
		}

		public static void StretchToParent(this RectTransform source)
		{
		}

		public static void MatchRectTransformToTarget(RectTransform source, RectTransform target, AnchorMode anchorMode = AnchorMode.PreserveAnchors)
		{
		}

		private static void SetRectKeepingAnchors(RectTransform source, RectTransform parent, Vector2 desiredMin, Vector2 desiredMax)
		{
		}

		private static void SetAnchorsToRect(RectTransform source, RectTransform parent, Vector2 desiredMin, Vector2 desiredMax)
		{
		}

		private static Camera GetCanvasCamera(Component component)
		{
			return null;
		}
	}

}
