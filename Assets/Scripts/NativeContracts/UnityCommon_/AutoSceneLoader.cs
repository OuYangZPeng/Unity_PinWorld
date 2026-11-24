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
	[ExecuteAlways]
	public class AutoSceneLoader : MonoBehaviour
	{
		private static readonly Message ON_PLAY_MODE_CHANGED;

		[SerializeField]
		private SceneField[] _scenes;

		[SerializeField]
		private bool _loadOnEnteredEditMode;

		private void Awake()
		{
		}

		private void LoadSceneByPath(string scenePath)
		{
		}

		private void Load()
		{
		}
	}

}
