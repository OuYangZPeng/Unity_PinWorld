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
namespace Utilities.Patterns
{
	public abstract class MonoSingletonLoadable<T> : MonoBehaviour where T : MonoBehaviour
	{
		private static T _Instance;

		public static string m_ResourceName;

		private static readonly object LOCK;

		private static bool _ApplicationIsQuitting;

		public static T m_Instance => default;

		public void OnDestroy()
		{
		}
	}

}
