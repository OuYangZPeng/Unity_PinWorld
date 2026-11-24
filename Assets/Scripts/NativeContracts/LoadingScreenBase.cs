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
public abstract class LoadingScreenBase : MonoSingletonLoadable<LoadingScreenBase>
{
	public enum ShowState
	{
		None,
		Showing,
		Showed,
		Hiding
	}

	public readonly Message m_onShowComplete;

	public readonly Message m_onHideComplete;

	public ShowState m_showState { get; protected set; }

	public virtual void Show()
	{
	}

	public virtual void Hide()
	{
	}
}
