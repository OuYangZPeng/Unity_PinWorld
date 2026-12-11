#if PINWORLD_ENABLE_URP_RENDERGRAPH
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

public class ColorBlindRendererFeature : ScriptableRendererFeature
{
	public class ColorBlindPass : ScriptableRenderPass
	{
		private class PassData
		{
		}

		private ColorBlindComponent _settings;

		private RenderTargetIdentifier _source;

		private const string m_passName = "ColorBlindPass";

		public bool Setup()
		{
			return false;
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private void ExecutePass(PassData data, UnsafeGraphContext context)
		{
		}
	}

	private ColorBlindPass _customPass;

	public override void Create()
	{
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
	}
}
#endif
