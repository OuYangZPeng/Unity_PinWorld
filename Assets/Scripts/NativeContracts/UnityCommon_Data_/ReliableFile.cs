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
namespace UnityCommon.Data
{
	public static class ReliableFile
	{
		private const byte FILE_LENGTH_SIZE = 4;

		private const byte VERSION_SIZE = 4;

		private const byte DATA_COUNT_SIZE = 4;

		private const byte USER_VALUE_SIZE = 4;

		private const byte HASH_SIZE = 16;

		private const byte END_MARKER_SIZE = 4;

		private const byte HEADER_SIZE = 32;

		private const uint END_MARKER = 2806848412u;

		private const ulong HASH_SEED_1 = 0uL;

		private const ulong HASH_SEED_2 = 11400714785074694791uL;

		private static byte[] _WriteBuffer;

		private static readonly object _WriteBufferLock;

		public static bool ReliableWriteAllBytes(string filePath, int version, int userValue, byte[] data, int dataCount)
		{
			return false;
		}

		public static byte[] ReliableReadAllBytes(string filePath, int version, out int userValue, out int contentVersion)
		{
			userValue = default;
			contentVersion = default;
			return null;
		}

		private static bool ReadExactly(Stream stream, byte[] buffer, int offset, int count)
		{
			return false;
		}

		private static void WriteInt32(byte[] buffer, int offset, int value)
		{
		}

		private static int ReadInt32(byte[] buffer, int offset)
		{
			return 0;
		}

		private static void WriteUInt32(byte[] buffer, int offset, uint value)
		{
		}

		private static uint ReadUInt32(byte[] buffer, int offset)
		{
			return 0u;
		}

		private static void WriteUInt64(byte[] buffer, int offset, ulong value)
		{
		}

		private static ulong ReadUInt64(byte[] buffer, int offset)
		{
			return 0uL;
		}

		private static ulong CalculateReliableHash(byte[] data, int count, int version, uint fileLength, int userValue, ulong seed)
		{
			return 0uL;
		}

		private static ulong MixHashValue(ulong hash, uint value)
		{
			return 0uL;
		}

		private static ulong CalculateXxHash64(byte[] data, int count, ulong seed)
		{
			return 0uL;
		}

		private static ulong XxHashRound(ulong accumulator, ulong input)
		{
			return 0uL;
		}

		private static ulong XxHashMergeRound(ulong accumulator, ulong value)
		{
			return 0uL;
		}

		private static ulong RotateLeft(ulong value, int offset)
		{
			return 0uL;
		}
	}

}
