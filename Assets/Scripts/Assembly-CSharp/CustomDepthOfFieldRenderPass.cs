#if PINWORLD_ENABLE_URP_RENDERGRAPH
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

public class CustomDepthOfFieldRenderPass : ScriptableRenderPass
{
	private static class ShaderConstants
	{
		public static readonly int _FullCoCTexture;

		public static readonly int _DofTexture;

		public static readonly int _CoCParams;

		public static readonly int _BokehKernel;

		public static readonly int _BokehConstants;

		public static readonly int _DownSampleScaleFactor;

		public static readonly int _NearBlurMultiplier;

		public static readonly int _FarBlurMultiplier;

		public static readonly int _ScreenHeight;

		public static readonly int _SourceSize;
	}

	private class PassData
	{
		public TextureHandle source;

		public TextureHandle depthTexture;

		public TextureHandle fullCoCTexture;

		public TextureHandle pingTexture;

		public TextureHandle pongTexture;

		public TextureHandle dofTexture;
	}

	private Material _dofMaterial;

	private readonly RTHandle _cocTexture;

	private readonly RTHandle _dofTexture;

	private readonly RTHandle _tempDofTexture;

	private const string m_passName = "CustomDepthOfFieldRenderPass";

	private Vector4[] m_BokehKernel;

	private CustomDepthOfField m_DepthOfField;

	private RenderTextureDescriptor _descriptor;

	private int _prevBladeCount;

	private float _prevCurvature;

	private int _prevHeight;

	private float _prevBladeRotation;

	private float _prevRCPAspect;

	private static Material _Material;

	private bool m_UseFastSRGBLinearConversion;

	private static Material m_material => null;

	public bool Setup(ScriptableRenderer renderer, Material material)
	{
		return false;
	}

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
	{
	}

	private void ExecutePass(PassData data, UnsafeGraphContext context)
	{
	}

	private void DoBokehDepthOfField(CommandBuffer cmd, PassData data, RTHandle destination, Material material)
	{
	}

	private static void SetSourceSize(CommandBuffer cmd, RenderTextureDescriptor desc)
	{
	}

	private void PrepareBokehKernel(float maxRadius, float rcpAspect, int bladeCount, float curvature, float bladeRotation, float screenHeight)
	{
	}

	private RenderTextureDescriptor GetCompatibleDescriptor()
	{
		return default;
	}

	private RenderTextureDescriptor GetCompatibleDescriptor(int width, int height, GraphicsFormat format, DepthBits depthBufferBits = DepthBits.None)
	{
		return default;
	}

	internal static RenderTextureDescriptor GetCompatibleDescriptor(RenderTextureDescriptor desc, int width, int height, GraphicsFormat format, DepthBits depthBufferBits = DepthBits.None)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static float GetMaxBokehRadiusInPixels(float viewportHeight)
	{
		return 0f;
	}

	public void Dispose()
	{
	}
}
#endif
