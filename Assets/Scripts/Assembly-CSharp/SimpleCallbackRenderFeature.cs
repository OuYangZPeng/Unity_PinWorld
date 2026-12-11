#if PINWORLD_ENABLE_URP_RENDERGRAPH
using System;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

public class SimpleCallbackRenderFeature : ScriptableRendererFeature
{
	[Serializable]
	public class Settings
	{
		public RenderPassEvent m_renderPassEvent;
	}

	private class SimpleCallbackPass : ScriptableRenderPass
	{
		private class PassData
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private void ExecutePass(PassData data, UnsafeGraphContext context)
		{
		}
	}

	public static readonly Message<UnsafeGraphContext> m_onExecute;

	public Settings settings;

	private SimpleCallbackPass _simpleCallbackPass;

	private const string m_passName = "SimpleCallbackRenderFeature";

	public override void Create()
	{
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
	}
}
#endif
