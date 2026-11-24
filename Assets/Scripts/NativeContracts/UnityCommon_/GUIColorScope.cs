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
	public struct GUIColorScope : IDisposable
	{
		private bool _disposed;

		private readonly Color? _previousColor;

		private readonly Color? _previousBackgroundColor;

		private readonly Color? _previousContentColor;

		public GUIColorScope(Color? color = null, Color? backgroundColor = null, Color? contentColor = null)
		{
			_disposed = false;
			_previousColor = null;
			_previousBackgroundColor = null;
			_previousContentColor = null;
		}

		public void Dispose()
		{
		}
	}

}
