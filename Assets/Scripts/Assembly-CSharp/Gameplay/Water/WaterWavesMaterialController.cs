using System;
using System.Collections.Generic;
using UniLabs.LogRange;
using UnityEngine;
using UnityEngine.Serialization;

namespace Gameplay.Water
{
	public class WaterWavesMaterialController : MonoBehaviour
	{
		[Serializable]
		public struct WaveSettings
		{
			public bool m_disable;

			[Range(0f, 360f)]
			[Tooltip("Направление распространения волны")]
			public float m_direction;

			[Tooltip("Амплитуда волны.")]
			[LogRange(0.0001f, 0.3f, 2f)]
			public float m_amplitude;

			[Tooltip("Частота волны.")]
			[LogRange(0.0001f, 1f, 10f)]
			public float m_waveFrequency;

			[Tooltip("Скорость фазы волны.")]
			public float m_speed;
		}

		private const int MAX_WAVE_COUNT = 6;

		private static readonly int WAVES_DATA_PROP;

		[FormerlySerializedAs("materials")]
		[SerializeField]
		private Material[] _materials;

		[SerializeField]
		private bool _calculateWaves;

		[Range(0f, 6f)]
		[Tooltip("Количество накладываемых волн")]
		[SerializeField]
		private int _wavesCount;

		[Tooltip("Параметры волн")]
		[SerializeField]
		private List<WaveSettings> _waves;

		private static readonly Vector4[] _WaveData;

		public bool m_calculateWaves => false;

		private void Awake()
		{
		}

		private void OnCalculateWavesChanged()
		{
		}

		private void OnWavesCountChanged()
		{
		}

		private void OnWavesDataChanged()
		{
		}

		private void ClampData()
		{
		}

		private WaveSettings CreateDefaultWave(int index)
		{
			return default;
		}

		private void ApplyToMaterials()
		{
		}

		public float EvaluateHeight(Vector2 xz, float time)
		{
			return 0f;
		}

		public (float, Vector3) EvaluateHeightAndNormal(Vector2 xz, float time)
		{
			return default;
		}

		private float CalcWaveHeight(Vector2 xz, Vector2 scaledDir, float amplitude, float time)
		{
			return 0f;
		}

		private (float, float, float) CalcWaveHeightAndNormal(Vector2 xz, Vector2 dir, float amplitude, float time)
		{
			return default;
		}

		private void UpdateKeywords()
		{
		}
	}
}
