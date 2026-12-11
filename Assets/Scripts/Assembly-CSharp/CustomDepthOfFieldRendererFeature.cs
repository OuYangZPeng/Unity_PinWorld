#if PINWORLD_ENABLE_URP_RENDERGRAPH
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CustomDepthOfFieldRendererFeature : ScriptableRendererFeature
{
	private CustomDepthOfFieldRenderPass customDepthOfFieldRenderPass;

	public RenderPassEvent renderPassEvent;

	public Material m_material;

	public override void Create()
	{
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}
}
#endif
