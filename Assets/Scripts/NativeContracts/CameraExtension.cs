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
public static class CameraExtension
{
	public static bool SphereCast(this Camera camera, Vector2 screenPoint, float radius, out RaycastHit hitInfo, LayerMask mask, float distance = 100f, QueryTriggerInteraction interaction = (QueryTriggerInteraction)2)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		hitInfo = default;
		return false;
	}

	public static bool RayCast(this Camera camera, Vector2 screenPoint, out RaycastHit hitInfo, LayerMask mask, float distance = 100f, QueryTriggerInteraction interaction = (QueryTriggerInteraction)2)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		hitInfo = default;
		return false;
	}
}
