#if PINWORLD_ENABLE_URP_RENDERGRAPH
using UnityEngine.Rendering.Universal;

public class BlurRendererFeature : ScriptableRendererFeature
{
	private BlurRenderPass blurRenderPass;

	public RenderPassEvent renderPassEvent;

	public override void Create()
	{
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
	}

	public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}
}
#endif
