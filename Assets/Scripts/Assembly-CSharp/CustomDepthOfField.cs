#if PINWORLD_ENABLE_URP_RENDERGRAPH
using System;
using UnityEngine;
using UnityEngine.Rendering;

[Serializable]
[VolumeComponentMenu("Custom/CustomDepthOfField")]
public class CustomDepthOfField : VolumeComponent, IPostProcessComponent
{
	public BoolParameter enabled;

	[Tooltip("Additional Blur multiplier for near objects.")]
	public ClampedFloatParameter nearBlurMultiplier;

	[Tooltip("Additional Blur multiplier for far objects.")]
	public ClampedFloatParameter farBlurMultiplier;

	[Tooltip("The distance to the point of focus.")]
	public MinFloatParameter focusDistance;

	[Tooltip("The distance between the lens and the film. The larger the value is, the shallower the depth of field is.")]
	public ClampedFloatParameter focalLength;

	[Tooltip("The ratio of aperture (known as f-stop or f-number). The smaller the value is, the shallower the depth of field is.")]
	public ClampedFloatParameter aperture;

	[Tooltip("The number of aperture blades.")]
	public ClampedIntParameter bladeCount;

	[Tooltip("The curvature of aperture blades. The smaller the value is, the more visible aperture blades are. A value of 1 will make the bokeh perfectly circular.")]
	public ClampedFloatParameter bladeCurvature;

	[Tooltip("The rotation of aperture blades in degrees.")]
	public ClampedFloatParameter bladeRotation;

	public ClampedIntParameter downSample;

	public bool IsActive()
	{
		return false;
	}

	public bool IsTileCompatible()
	{
		return false;
	}
}
#endif
