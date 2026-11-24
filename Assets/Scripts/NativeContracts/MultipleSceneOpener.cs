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
public class MultipleSceneOpener : MonoBehaviour
{
	public enum OpenMode
	{
		OpenManually,
		OpenInAwake,
		OpenInStart
	}

	[RequiredField]
	public SceneList m_sceneList;

	public OpenMode m_openMode;

	public bool m_loadAsync;

	private SceneQueue _queue;

	private void Awake()
	{
	}

	public void Start()
	{
	}

	public void OpenScenes()
	{
	}
}
