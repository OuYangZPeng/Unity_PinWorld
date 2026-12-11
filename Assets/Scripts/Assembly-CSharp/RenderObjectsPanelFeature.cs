#if PINWORLD_ENABLE_URP_RENDERGRAPH
using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

public class RenderObjectsPanelFeature : ScriptableRendererFeature
{
	[Serializable]
	public class Settings
	{
		public LayerMask m_objectsPanelLayer;

		public LayerMask m_panelObjectLayer;

		public LayerMask m_dragObjectLayer;

		public RenderPassEvent m_renderPassEvent;

		[Header("Stencil Settings")]
		public bool m_overrideStencilForPanelObjects;

		[Range(0f, 255f)]
		public int m_stencilReference;

		[Range(0f, 255f)]
		public int m_stencilReadMask;

		[Range(0f, 255f)]
		public int m_stencilWriteMask;

		public CompareFunction m_stencilCompare;

		public StencilOp m_stencilPass;

		public StencilOp m_stencilFail;

		public StencilOp m_stencilZFail;
	}

	private class RenderOnTopPass : ScriptableRenderPass
	{
		private class PassData
		{
			public RendererListHandle objectsPanelOpaqueRL;

			public RendererListHandle objectsPanelTransparentRL;

			public RendererListHandle objectsOpaqueRL;

			public RendererListHandle objectsTransparentRL;

			public RendererListHandle dragObjectsOpaqueRL;

			public RendererListHandle dragObjectsTransparentRL;

			public TextureHandle source;

			public TextureHandle depth;
		}

		private Settings _settings;

		private readonly ShaderTagId[] _shaderTagIdList;

		private RenderStateBlock _panelObjectsRenderStateBlock;

		public RenderOnTopPass(Settings settings)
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

	private RenderOnTopPass _renderPass;

	private const string m_passName = "RenderObjectsPanelFeature";

	public override void Create()
	{
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
	}
}
#endif
