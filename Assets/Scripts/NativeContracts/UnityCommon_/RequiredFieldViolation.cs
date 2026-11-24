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
	public class RequiredFieldViolation
	{
		public FieldInfo FieldInfo { get; set; }

		public GameObject ErrorGameObject { get; set; }

		public MonoBehaviour SourceMonoBehaviour { get; set; }

		public string FullName => null;

		public RequiredFieldViolation(FieldInfo fieldInfo, MonoBehaviour sourceMB)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}

}
