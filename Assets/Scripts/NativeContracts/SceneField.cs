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
public class SceneField : ISerializationCallbackReceiver
{
	[SerializeField]
	private Object _sceneAsset;

	[SerializeField]
	private string _scenePath;

	public string m_scenePath => _scenePath;

	public Object m_sceneAsset => _sceneAsset;

	public static implicit operator string(SceneField sceneField)
	{
		return sceneField == null ? null : sceneField._scenePath;
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
