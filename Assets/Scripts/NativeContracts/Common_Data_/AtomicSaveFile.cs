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
	public class AtomicSaveFile
	{
		public static void AtomicWriteAllBytes(string filePath0, string filePath1, byte[] data, int dataLength)
		{
		}

		private static void SaveToFile(string filePath, byte[] data, int dataLength)
		{
		}

		public static void RenameFile(string oldFilePath, string newFilePath)
		{
		}

		public static byte[] AtomicReadAllBytes(string filePath0, string filePath1, out string actualFilePath)
		{
			actualFilePath = null;
			return null;
		}

		public static void DeleteIfExists(string filePath0, string filePath1)
		{
		}

		private static void TryDelete(string filePath)
		{
		}
	}

}
