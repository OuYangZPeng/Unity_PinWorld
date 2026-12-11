#if PINWORLD_ENABLE_URP_RENDERGRAPH
using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;
using UnityEngine.Serialization;

public sealed class BackgroundBlurRendererFeature : ScriptableRendererFeature
{
	[Serializable]
	public sealed class Settings
	{
		[FormerlySerializedAs("enabled")]
		public bool m_enabled;

		[FormerlySerializedAs("renderPassEvent")]
		public RenderPassEvent m_renderPassEvent;

		[FormerlySerializedAs("downsample")]
		[Range(1f, 4f)]
		public int m_downsample;

		[FormerlySerializedAs("autoDownsample")]
		public bool m_autoDownsample;

		[FormerlySerializedAs("referenceHeight")]
		[Min(1f)]
		public int m_referenceHeight;

		[FormerlySerializedAs("maxDownsample")]
		[Range(1f, 4f)]
		public int m_maxDownsample;

		[FormerlySerializedAs("filterMode")]
		public FilterMode m_filterMode;
	}

	private sealed class BackgroundBlurPass : ScriptableRenderPass
	{
		private sealed class DrawVolumeDepthData
		{
			public Mesh mesh;

			public Matrix4x4 matrix;

			public Material material;

			public int subMeshCount;
		}

		private sealed class DrawVolumeData
		{
			public Mesh mesh;

			public Matrix4x4 matrix;

			public Material material;

			public MaterialPropertyBlock propertyBlock;

			public int subMeshCount;
		}

		private const string SOURCE_NAME = "_BackgroundBlurSourceTexture";

		private const string PING_NAME = "_BackgroundBlurPingTexture";

		private const string BLUR_NAME = "_BackgroundBlurTexture";

		private const string VOLUME_DEPTH_NAME = "_BackgroundBlurVolumeDepthTexture";

		private Settings _settings;

		private Material _material;

		private Material _passesMaterial;

		private RTHandle _sourceTexture;

		private RTHandle _pingTexture;

		private RTHandle _blurTexture;

		private RTHandle _volumeDepthTexture;

		public void Setup(Settings featureSettings, Shader drawShader, Shader blurShader)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private void DrawVolumeDepth(RenderGraph renderGraph, TextureHandle volumeDepth, BackgroundBlurVolume volume, Mesh mesh)
		{
		}

		private void AddBlurPass(RenderGraph renderGraph, string blurPassName, TextureHandle source, TextureHandle destination, int passIndex, Vector4 sourceTexelSize, Vector4 blurParams)
		{
		}

		private int ResolveDownsample(int cameraHeight, int baseDownsample)
		{
			return 0;
		}

		private static GraphicsFormat GetVolumeDepthFormat()
		{
			return GraphicsFormat.None;
		}

		private void DrawVolume(RenderGraph renderGraph, UniversalResourceData resourceData, TextureHandle source, TextureHandle blur, BackgroundBlurVolume volume, Mesh mesh)
		{
		}

		private static Color GetSkyDepthColor()
		{
			return default;
		}

		private static bool IsSupportedCamera(CameraType cameraType)
		{
			return false;
		}

		public void Dispose()
		{
		}

		private static void DestroyMaterial(ref Material target)
		{
		}
	}

	private static readonly int BACKGROUND_BLUR_TEXTURE_ID;

	private static readonly int BACKGROUND_BLUR_SOURCE_TEXTURE_ID;

	private static readonly int BACKGROUND_BLUR_VOLUME_DEPTH_TEXTURE_ID;

	private static readonly int BACKGROUND_BLUR_SOURCE_TEXEL_SIZE_ID;

	private static readonly int BACKGROUND_BLUR_PARAMS_ID;

	private static bool _RuntimeEnabled;

	[FormerlySerializedAs("settings")]
	[SerializeField]
	private Settings _settings;

	[FormerlySerializedAs("shader")]
	[SerializeField]
	private Shader _shader;

	[FormerlySerializedAs("passesShader")]
	[SerializeField]
	private Shader _passesShader;

	private BackgroundBlurPass _pass;

	public static bool m_runtimeEnabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public static BackgroundBlurVolume m_currentVolume { get; private set; }

	public static Transform m_currentTransform => null;

	public static void SetCurrentVolume(BackgroundBlurVolume volume)
	{
	}

	public static void RestoreCurrentVolume(BackgroundBlurVolume expectedCurrent, BackgroundBlurVolume previous)
	{
	}

	public override void Create()
	{
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	private Shader ResolveShader()
	{
		return null;
	}

	private Shader ResolvePassesShader()
	{
		return null;
	}

	private static void DisableGlobalShaderState()
	{
	}
}
#endif
