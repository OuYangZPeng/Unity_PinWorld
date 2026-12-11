#if PINWORLD_ENABLE_URP_RENDERGRAPH
using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

public class CustomRenderObjectsFeature : ScriptableRendererFeature
{
	[Serializable]
	public class Settings
	{
		public string m_profilerTag;

		public LayerMask m_cullingMask;

		public bool m_opaque;

		[RenderingLayerMask]
		public uint m_renderingLayerMask;

		public RenderPassEvent m_event;

		public StencilStateData m_stencilSettings;
	}

	private class RenderObjectsPass : ScriptableRenderPass
	{
		private class PassData
		{
			public RendererListHandle renderList;

			public RendererListHandle renderListWithStateBlock;

			public RendererListHandle objectsPanelTransparentRL;

			public RendererListHandle objectsOpaqueRL;

			public RendererListHandle objectsTransparentRL;

			public RendererListHandle dragObjectsOpaqueRL;

			public RendererListHandle dragObjectsTransparentRL;

			public TextureHandle source;

			public TextureHandle depth;

			public NativeArray<RenderStateBlock> stencilBlockArray;

			public NativeArray<ShaderTagId> tagArray;
		}

		private readonly Settings _settings;

		private readonly ProfilingSampler _profilingSampler;

		private FilteringSettings _filteringSettings;

		private RenderStateBlock _renderStateBlock;

		private readonly List<ShaderTagId> _shaderTagIds;

		public RenderObjectsPass(Settings settings)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private void ExecutePass(PassData data, UnsafeGraphContext context)
		{
		}

		public void SetStencilState(int reference, CompareFunction compareFunction, StencilOp passOp, StencilOp failOp, StencilOp zFailOp)
		{
		}
	}

	public Settings settings;

	private RenderObjectsPass _renderObjectsPass;

	private const string m_passName = "CustomRenderObjectsFeature";

	public override void Create()
	{
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
	}
}
#endif
