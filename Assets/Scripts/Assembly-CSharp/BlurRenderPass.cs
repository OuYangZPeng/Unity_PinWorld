#if PINWORLD_ENABLE_URP_RENDERGRAPH
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

public class BlurRenderPass : ScriptableRenderPass
{
	private class PassData
	{
		public RenderTextureDescriptor cameraTextureDescriptor;
	}

	private Material material;

	private BlurSettings blurSettings;

	private TextureHandle source;

	private RTHandle blurTex;

	private static readonly int BLUR_TEX_ID;

	private static readonly int BLUR_MASK;

	private static readonly int GRID_SIZE;

	private static readonly int SPREAD;

	private static readonly int VIEWPORT_FOCUS_POINT;

	private static readonly int BLUR_DISTANCE_SPREAD;

	private static readonly int SAFE_ZONE_SCREEN_RADIUS;

	private const string m_passName = "BlurRenderPass";

	public override void OnCameraCleanup(CommandBuffer cmd)
	{
	}

	public bool Setup(ScriptableRenderer renderer)
	{
		return false;
	}

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
	{
	}

	private void ExecutePass(PassData data, UnsafeGraphContext context)
	{
	}

	public void Dispose()
	{
	}
}
#endif
