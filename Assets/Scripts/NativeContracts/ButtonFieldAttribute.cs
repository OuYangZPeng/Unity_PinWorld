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
public class ButtonFieldAttribute : PropertyAttribute
{
	public enum ButtonEnableMode
	{
		Always,
		Editor,
		Playmode
	}

	public readonly string m_name;

	public readonly string m_methodName;

	public readonly ButtonEnableMode m_mode;

	public readonly bool m_autoDirty;

	public readonly int m_height;

	public readonly float m_colorR;

	public readonly float m_colorG;

	public readonly float m_colorB;

	public readonly float m_colorA;

	public readonly bool m_callOnlyFirst;

	public ButtonFieldAttribute(string methodName, string name = null, ButtonEnableMode mode = ButtonEnableMode.Always, bool autoDirty = false, int height = -1, float r = -1f, float g = 1f, float b = 1f, float a = 1f, bool callOnlyFirst = false)
	{
	}
}
