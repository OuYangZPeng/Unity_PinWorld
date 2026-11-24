using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using Utilities.ExecutionOrderControl.Attributes;

namespace Gameplay.Water
{
	[ExecuteAfter(typeof(WaterQualityController))]
	public class WaveSimulator : MonoBehaviour
	{
		[Serializable]
		public struct Input
		{
			public Vector2Int m_coord;

			public float m_radius;

			public float m_strength;
		}

		[Serializable]
		public struct TriangleUV
		{
			public Vector2 m_uv0;

			public Vector2 m_uv1;

			public Vector2 m_uv2;

			public TriangleUV(Vector2 uv0, Vector2 uv1, Vector2 uv2)
			{
				m_uv0 = default;
				m_uv1 = default;
				m_uv2 = default;
			}
		}

		public readonly Message<bool> m_onEnabledChanged;

		public readonly Message m_onBeforeSimulationUpdate;

		public readonly Message<WaterSurface> m_waterSurfaceChanged;

		[SerializeField]
		private ComputeShader _shader;

		[SerializeField]
		private FilterMode _textureFilterMode;

		[Space]
		[Min(1f)]
		public int _updateFPS;

		[Range(1f, 32f)]
		public int _solverIterations;

		private const int THREAD_COUNT = 16;

		private const int MAX_INPUTS = 16;

		private int _inputCount;

		private readonly Input[] _inputs;

		private ComputeBuffer _inputBuffer;

		private ComputeBuffer _trianglesUVBuffer;

		private RenderTexture _normalTexture;

		private RenderTexture _heightTextureA;

		private RenderTexture _heightTextureB;

		private readonly RenderTexture[] _heightTextures;

		private int _kernelCount;

		private int _kernel_Clear;

		private int _kernel_CreateBorders;

		private int _kernel_UpdateInputs;

		private int _kernel_WaveSimulator;

		private int _kernel_CalculateNormals;

		private WaterSurface _waterSurface;

		private int _dispatchSize;

		private float _updateInterval;

		private float _time;

		private bool _initialized;

		private int _currentHeightTextureIndex;

		private static readonly List<int> TRIANGLE_INDICES;

		private static readonly List<Vector2> UVs;

		private static readonly List<TriangleUV> TRIANGLE_UVs;

		private static readonly int DELTA_TIME;

		private static readonly int UV_TRIANGLES;

		private static readonly int UV_TRIANGLES_COUNT;

		private static readonly int CLEAR_COLOR;

		private static readonly int INPUTS;

		private static readonly int INPUT_COUNT;

		private static readonly int HEIGHT_TEXTURE_PREV;

		private static readonly int HEIGHT_TEXTURE_CURRENT;

		private static readonly int NORMAL_TEXTURE;

		private static readonly int TEX_SIZE;

		private static readonly int DECAY;

		private static readonly int SPEED_Y;

		private static readonly int MAX_SPEED_Y;

		private static readonly int MAX_HEIGHT;

		private static readonly int RESTORING_STRENGTH_WITH_DT;

		public WaterSurface m_waterSurface => null;

		private RenderTexture CreateTexture(int texSize, GraphicsFormat format)
		{
			return null;
		}

		private void DispatchKernel(int kernel)
		{
		}

		private void Init()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void AddInput(Vector2? prevUV, Vector2 uv, float worldRadius, float strength)
		{
		}

		private void AddLineDrops(Vector2 prevUV, Vector2 uv, float pixelRadius, int texSize, float strength)
		{
		}

		private void CreateInput(Vector2Int coord, float pixelRadius, float strength)
		{
		}

		private void Update()
		{
		}

		private void SwapTexturesAndApply(int kernel)
		{
		}

		private void UpdateSurfaceParams()
		{
		}

		public RenderTexture GetNormalTexture()
		{
			return null;
		}

		public RenderTexture GetCurrentHeightTexture()
		{
			return null;
		}

		private void OnValidate()
		{
		}

		public void SetSurface(WaterSurface waterSurface)
		{
		}

		private void UpdateTextures(bool forceUpdateTextures)
		{
		}

		private void ClearHeightTextures()
		{
		}

		private void CreateBorders()
		{
		}

		private void UpdateBuffers()
		{
		}

		public void RemoveSurface(WaterSurface waterSurface)
		{
		}
	}
}
