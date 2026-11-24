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
	public class ManualCoroutine : YieldInstruction
	{
		private struct YieldProcessor
		{
			private enum DataType : byte
			{
				None,
				ManualCoroutine,
				AsyncOP,
				CustomYieldInstruction
			}

			private struct ProcessorData
			{
				public DataType type;

				public object current;
			}

			private ProcessorData data;

			public void Set(object yield)
			{
			}

			public bool MoveNext(IEnumerator enumerator)
			{
				return false;
			}
		}

		private IEnumerator m_Routine;

		private YieldProcessor m_Processor;

		internal bool m_IsDone;

		private static readonly Stack<IEnumerator> kIEnumeratorProcessingStack;

		public bool isDone => false;

		internal ManualCoroutine(IEnumerator routine)
		{
		}

		internal bool MoveNext()
		{
			return false;
		}

		private bool ProcessIEnumeratorRecursive(IEnumerator enumerator)
		{
			return false;
		}

		public void Stop()
		{
		}
	}

}
