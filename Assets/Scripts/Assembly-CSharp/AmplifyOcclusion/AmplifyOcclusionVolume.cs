#if PINWORLD_ENABLE_URP_RENDERGRAPH
using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace AmplifyOcclusion
{
	[VolumeComponentMenu("Amplify Creations/Amplify Occlusion V2")]
	public class AmplifyOcclusionVolume : VolumeComponent, IPostProcessComponent
	{
		public enum ApplicationMethod
		{
			PostEffect = 0,
			Debug = 1
		}

		public enum PerPixelNormalSource
		{
			None = 0,
			GBuffer = 1
		}

		[Serializable]
		public class ApplicationMethodParameter : VolumeParameter<ApplicationMethod>
		{
		}

		[Serializable]
		public class SampleCountLevelVolumeParameter : VolumeParameter<SampleCountLevel>
		{
		}

		[Header("Ambient Occlusion")]
		[Tooltip("How to inject the occlusion: Post Effect = Overlay, Debug - Vizualize.")]
		public ApplicationMethodParameter ApplyMethod;

		[Tooltip("Number of samples per pass.")]
		public SampleCountLevelVolumeParameter SampleCount;

		public NoInterpTextureParameter RampTexture;

		[Tooltip("Final applied intensity of the occlusion effect.")]
		public ClampedFloatParameter Intensity;

		[Tooltip("Color tint for occlusion.")]
		public ColorParameter Tint;

		[Tooltip("Radius spread of the occlusion.")]
		public ClampedFloatParameter Radius;

		[Tooltip("Power exponent attenuation of the occlusion.")]
		public ClampedFloatParameter PowerExponent;

		[Tooltip("Controls the initial occlusion contribution offset.")]
		public ClampedFloatParameter Bias;

		[Tooltip("Controls the thickness occlusion contribution.")]
		public ClampedFloatParameter Thickness;

		[Tooltip("Compute the Occlusion and Blur at half of the resolution.")]
		public BoolParameter Downsample;

		[Tooltip("Cache optimization for best performance / quality tradeoff.")]
		public BoolParameter CacheAware;

		[Header("Distance Fade")]
		[Tooltip("Control parameters at faraway.")]
		public BoolParameter FadeEnabled;

		[Tooltip("Distance in Unity unities that start to fade.")]
		public FloatParameter FadeStart;

		[Tooltip("Length distance to performe the transition.")]
		public FloatParameter FadeLength;

		[Tooltip("Final Intensity parameter.")]
		public ClampedFloatParameter FadeToIntensity;

		public ColorParameter FadeToTint;

		[Tooltip("Final Radius parameter.")]
		public ClampedFloatParameter FadeToRadius;

		[Tooltip("Final PowerExponent parameter.")]
		public ClampedFloatParameter FadeToPowerExponent;

		[Tooltip("Final Thickness parameter.")]
		public ClampedFloatParameter FadeToThickness;

		[Header("Bilateral Blur")]
		public BoolParameter BlurEnabled;

		[Tooltip("Radius in screen pixels.")]
		public ClampedIntParameter BlurRadius;

		[Tooltip("Number of times that the Blur will repeat.")]
		public ClampedIntParameter BlurPasses;

		[Tooltip("Sharpness of blur edge-detection: 0 = Softer Edges, 20 = Sharper Edges.")]
		public ClampedFloatParameter BlurSharpness;

		public bool IsActive()
		{
			return false;
		}

		public bool IsTileCompatible()
		{
			return false;
		}

		protected override void OnEnable()
		{
		}
	}
}
#endif
