#if PINWORLD_ENABLE_URP_RENDERGRAPH
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace AmplifyOcclusion
{
	public class AmplifyOcclusionRenderer : ScriptableRendererFeature
	{
		private class AmplifyOcclusionRenderPass : ScriptableRenderPass
		{
			private class PassData
			{
				public UniversalRenderingData renderingData;
			}

			public AmplifyOcclusionVolume settings;

			private bool m_HDR;

			private bool m_MSAA;

			private SampleCountLevel m_prevSampleCount;

			private bool m_prevDownsample;

			private bool m_prevCacheAware;

			private bool m_prevBlurEnabled;

			private int m_prevBlurRadius;

			private int m_prevBlurPasses;

			private bool m_prevFilterEnabled;

			private bool m_prevFilterDownsample;

			private bool m_prevHDR;

			private bool m_prevMSAA;

			private RenderTargetIdentifier[] applyDebugTargetsTemporal;

			private RenderTargetIdentifier[] applyPostEffectTargetsTemporal;

			private bool m_isSceneView;

			private bool UsingMotionVectors;

			private bool m_paramsChanged;

			private bool m_clearHistory;

			private float m_oneOverDepthScale;

			private Camera camera;

			private CameraData cameraData;

			private RenderTargetIdentifier source;

			private static Mesh m_quadMesh;

			private static Texture2D defaultRampTex;

			private TargetDesc m_target;

			private static readonly int id_ScreenToTargetScale;

			private AmplifyOcclusionViewProjMatrix m_viewProjMatrix;

			private static Material m_occlusionMat;

			private static Material m_blurMat;

			private static Material m_applyOcclusionMat;

			private RenderTextureFormat m_occlusionRTFormat;

			private RenderTextureFormat m_accumTemporalRTFormat;

			private RenderTextureFormat m_motionIntensityRTFormat;

			private RenderTexture m_occlusionDepthRT;

			private RenderTexture[] m_temporalAccumRT;

			private RenderTexture m_depthMipmap;

			private uint m_sampleStep;

			private uint m_curStepIdx;

			private string[] m_tmpMipString;

			private int m_numberMips;

			private RenderTargetIdentifier curTemporalRT;

			private void createDefaultRamp()
			{
			}

			private void createQuadMesh()
			{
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

			private void UpdateGlobalShaderConstants(CommandBuffer cb, Camera aCamera)
			{
			}

			private void UpdateGlobalShaderConstants_AmbientOcclusion(CommandBuffer cb, Camera aCamera)
			{
			}

			private void UpdateGlobalShaderConstants_Matrices(CommandBuffer cb, Camera aCamera)
			{
			}

			private void PerformBlit(CommandBuffer cb, RenderTargetIdentifier destination, Material mat, int pass)
			{
			}

			private void PerformBlit(CommandBuffer cb, Material mat, int pass)
			{
			}

			private void checkMaterials(bool aThroughErrorMsg)
			{
			}

			private bool checkRenderTextureFormats()
			{
				return false;
			}

			private void commandBuffer_FillComputeOcclusion(CommandBuffer cb)
			{
			}

			private int commandBuffer_NeighborMotionIntensity(CommandBuffer cb, int aSourceWidth, int aSourceHeight)
			{
				return 0;
			}

			private void commandBuffer_Blur(CommandBuffer cb, RenderTargetIdentifier aSourceRT, int aSourceWidth, int aSourceHeight)
			{
			}

			private int getTemporalPass()
			{
				return 0;
			}

			private void commandBuffer_FillApplyPostEffect(CommandBuffer cb, RenderTargetIdentifier aSourceRT, RenderTargetIdentifier aDestinyRT, ref RenderingData renderData)
			{
			}

			private void commandBuffer_FillApplyDebug(CommandBuffer cb, RenderTargetIdentifier aSourceRT, RenderTargetIdentifier aDestinyRT)
			{
			}

			private void clearHistory(CommandBuffer cb)
			{
			}

			private void checkParamsChanged(Camera aCamera)
			{
			}

			private void updateParams()
			{
			}

			public DepthTextureMode GetCameraFlags()
			{
				return DepthTextureMode.None;
			}

			private void releaseTemporalRT()
			{
			}
		}

		private AmplifyOcclusionRenderPass renderPass;

		private const string m_passName = "AmplifyOcclusionRenderer";

		public override void Create()
		{
		}

		protected override void Dispose(bool disposing)
		{
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}
	}
}
#endif
