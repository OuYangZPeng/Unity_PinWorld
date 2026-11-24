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
namespace UnityCommon
{
	public static class Log
	{
		public static void EditorInfo(string message, Object context = null)
		{
		}

		public static void EditorError(string message, Object context = null)
		{
		}

		public static void EditorWarning(string message, Object context = null)
		{
		}

		public static void EditorAssertion(string message, Object context = null)
		{
		}

		public static void DebugInfo(string message, Object context = null)
		{
		}

		public static void DebugError(string message, Object context = null)
		{
		}

		public static void DebugWarning(string message, Object context = null)
		{
		}

		public static void DebugAssertion(string message, Object context = null)
		{
		}

		public static void Info(string message, Object context = null)
		{
		}

		public static void Error(string message, Object context = null)
		{
		}

		public static void Warning(string message, Object context = null)
		{
		}

		public static void Assertion(string message, Object context = null)
		{
		}

		public static void AssertIfTrue(bool condition, string message, Object context = null)
		{
		}

		public static void AssertIfFalse(bool condition, string message, Object context = null)
		{
		}

		public static void AssertIfNull(object obj, string message, Object context = null)
		{
		}

		public static void AssertIfNotNull(object obj, string message, Object context = null)
		{
		}
	}

}
