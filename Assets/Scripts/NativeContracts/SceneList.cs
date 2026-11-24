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
[CreateAssetMenu(menuName = "Configs/SceneList", fileName = "SceneList")]
public class SceneList : ScriptableObject
{
	[Tooltip("First Scene will open as Single Mode. I.e. old scenes will be unloaded")]
	public bool m_firstSceneOpenSingle;

	public SceneFieldList m_scenes;

	public string[] m_paths => null;
}
