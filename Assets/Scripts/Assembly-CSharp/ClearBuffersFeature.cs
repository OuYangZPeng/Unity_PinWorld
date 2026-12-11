#if PINWORLD_ENABLE_URP_RENDERGRAPH
using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

public class ClearBuffersFeature : ScriptableRendererFeature
{
	[Serializable]
	public class Settings
	{
		public RenderPassEvent m_renderPassEvent;

		public bool m_clearDepth;

		public float m_depthValue;

		public bool m_clearColor;

		public Color m_backgroundColor;

		public bool m_clearStencil;

		public uint m_stencilValue;
	}

	private class ClearBuffersPass : ScriptableRenderPass
	{
		private class PassData
		{
			public TextureHandle source;
		}

		private readonly Settings settings;

		public ClearBuffersPass(Settings settings)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private void ExecutePass(PassData data, UnsafeGraphContext context)
		{
		}
	}

	public Settings m_settings;

	private ClearBuffersPass _renderPass;

	private const string m_passName = "ClearBuffersFeature";

	public override void Create()
	{
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
	}
}
#endif
