using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Water
{
	public class WaterSurface : MonoBehaviour
	{
		[Serializable]
		public class MaterialSettings
		{
			public WaterWavesMaterialController m_waterWavesMaterialController;

			public Texture2D m_heightMap0;

			public Texture2D m_heightMap1;

			public float m_heightMapAmplitude;

			public float m_heightMapScale0;

			public float m_heightMapScale1;

			public Vector2 m_heightMapUVSpeed0;

			public Vector2 m_heightMapUVSpeed1;

			public float m_waveNormalUpValue;

			public float m_waveNormalWeight;

			public float m_waveSimulationHeightAmplitude;
		}

		[SerializeField]
		private bool _raycastThroughAll;

		[SerializeField]
		private WaveSimulator _waveSimulator;

		[SerializeField]
		private WaterSurfaceConfig _waterSurfaceConfig;

		[SerializeField]
		private float _posOffset;

		[Range(0f, 10f)]
		[SerializeField]
		private float _inputStrengthScale;

		[Range(0f, 10f)]
		[SerializeField]
		private float _inputRadiusScale;

		[Header("Texture and material")]
		[Range(32f, 1024f)]
		public int m_textureSize;

		[RequiredField]
		[SerializeField]
		private MeshRenderer _renderer;

		[SerializeField]
		private MeshRenderer _simpleWaterRenderer;

		[HideInInspector]
		[SerializeField]
		private Collider _waterCollider;

		[SerializeField]
		private List<Collider> _waterColliders;

		[Min(0f)]
		[SerializeField]
		private int _surfaceMaterialIndex;

		[Min(-1f)]
		[SerializeField]
		private int _sideMaterialIndex;

		[Min(-1f)]
		[SerializeField]
		private int _invertedSideMaterialIndex;

		public MaterialSettings m_materialSettings;

		[HideInInspector]
		[SerializeField]
		private MeshFilter _meshFilter;

		[SerializeField]
		private List<MeshFilter> _meshFilters;

		[Tooltip("Размер одного пикселя в мировом масштабе")]
		[Min(0f)]
		[SerializeField]
		private float _texelSize;

		private Material _surfaceMaterial;

		private Material _sideMaterial;

		private Material _invertedSideMaterial;

		private Material _simpleSurfaceMaterial;

		private RenderTexture _heightTexture;

		private bool _alreadyStarted;

		private static readonly List<Material> _MATERIALS;

		private static readonly int WAVE_SIMULATION_NORMAL_MAP;

		private static readonly int WAVE_SIMULATION_HEIGHT_MAP;

		private static readonly int HEIGHT_MAP0;

		private static readonly int HEIGHT_MAP1;

		private static readonly int HEIGHT_MAP_AMPLITUDE;

		private static readonly int HEIGHT_MAP_UV_SCALE0;

		private static readonly int HEIGHT_MAP_UV_SCALE1;

		private static readonly int HEIGHT_MAP_UV_SPEED;

		private static readonly int WAVE_NORMAL_UP;

		private static readonly int WAVE_NORMAL_WEIGHT;

		private static readonly int WAVE_SIMULATION_HEIGHT_AMPLITUDE;

		private static readonly int WATER_PLANE_Y;

		public float m_inputStrengthScale => 0f;

		public float m_inputRadiusScale => 0f;

		public bool m_raycastThroughAll => false;

		public float m_posOffset => 0f;

		public float m_topPosY => 0f;

		public List<Collider> m_waterColliders => null;

		public int m_surfaceMaterialIndex => 0;

		public List<MeshFilter> m_meshFilters => null;

		public WaterSurfaceConfig m_config => null;

		public float m_texelSize => 0f;

		private void OnEnable()
		{
		}

		private void Start()
		{
		}

		private void SetAsCurrentSurface()
		{
		}

		private void OnDisable()
		{
		}

		private void InitMaterials()
		{
		}

		private void OnSimulatorEnabledChanged(bool simulatorEnabled)
		{
		}

		private void UpdateMaterialParameters()
		{
		}

		private void SetMaterialSettings(Material mat, RenderTexture simWaveNormalTexture)
		{
		}

		public void SetHeightTexture(RenderTexture simHeightTexture)
		{
		}
	}
}
