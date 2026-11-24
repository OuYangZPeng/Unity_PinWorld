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
namespace Common.Data
{
	public class HandledProperty<T> : Property<T>
	{
		public readonly Message<T> m_onValueChanged;

		public override T m_value
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public HandledProperty(string settingName, T defaultValue)
			: base((string)null, default(T))
		{
		}
	}

}
