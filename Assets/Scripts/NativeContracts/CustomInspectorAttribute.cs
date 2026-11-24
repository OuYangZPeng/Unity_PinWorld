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
[AttributeUsage(AttributeTargets.Field, AllowMultiple = true, Inherited = true)]
public class CustomInspectorAttribute : PropertyAttribute
{
	public readonly string m_methodName;

	public readonly string m_getHeightMethodName;

	public readonly int m_height;

	public CustomInspectorAttribute(string methodName, string getHeightMethodName)
	{
	}

	public CustomInspectorAttribute(string methodName, int height = -1)
	{
	}
}
