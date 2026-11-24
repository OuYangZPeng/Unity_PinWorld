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
[RequireComponent(typeof(AudioSource))]
public class RandomAudioPlayer : MonoBehaviour
{
	public ShuffledAudioClips m_audioClips;

	[MinMaxSlider(0f, 1f)]
	public Vector2 m_volume;

	[MinMaxSlider(-3f, 3f)]
	public Vector2 m_pitch;

	private AudioSource _source;

	private void Awake()
	{
	}

	public void PlayRandom()
	{
	}

	public float GetRandomVolume()
	{
		return 0f;
	}

	public float GetRandomPitch()
	{
		return 0f;
	}
}
