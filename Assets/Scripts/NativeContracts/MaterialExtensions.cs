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
public static class MaterialExtensions
{
	public static void TrySetFloat(this Material self, int nameID, float value)
	{
	}

	public static void TrySetInt(this Material self, int nameID, int value)
	{
	}

	public static void TrySetTexture(this Material self, int nameID, Texture value)
	{
	}

	public static void TrySetVector(this Material self, int nameID, Vector4 value)
	{
	}

	public static void TrySetVector(this Material self, int nameID, Color value)
	{
	}

	public static void TrySetVector(this Material self, int nameID, Matrix4x4 value)
	{
	}
}
