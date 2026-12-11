#if PINWORLD_ENABLE_URP_RENDERGRAPH
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

public class CapturePostEffectsFeature : ScriptableRendererFeature
{
	private class CapturePass : ScriptableRenderPass
	{
		private class PassData
		{
			public TextureHandle source;
		}

		private ScriptableRenderer _renderer;

		public void Setup(ScriptableRenderer renderer)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private void ExecutePass(PassData data, UnsafeGraphContext context)
		{
		}
	}

	[SerializeField]
	private RenderPassEvent _event;

	private static readonly int POST_EFFECT_BUFFER;

	private CapturePass _capturePass;

	private const string m_passName = "CapturePostEffectsFeature";

	public override void Create()
	{
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
	}
}
#endif
