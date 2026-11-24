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
[Serializable]
public class SceneFieldList
{
	[SerializeField]
	public SceneField[] m_scenes;

	public string[] ToPathArray()
	{
		return null;
	}

	public void OpenScenes(SceneQueue queue, bool firstSceneOpenSingle, bool showLoadingScreen = true)
	{
	}

	public void OpenScenesAsync(SceneQueue queue, bool firstSceneOpenSingle, bool showLoadingScreen = true)
	{
	}
}
