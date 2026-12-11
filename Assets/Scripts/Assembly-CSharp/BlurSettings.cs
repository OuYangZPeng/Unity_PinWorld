#if PINWORLD_ENABLE_URP_RENDERGRAPH
using System;
using UnityEngine;
using UnityEngine.Rendering;

[Serializable]
[VolumeComponentMenu("Blur")]
public class BlurSettings : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Standard deviation (spread) of the blur. Grid size is approx. 3x larger.")]
	public ClampedFloatParameter strength;

	public Vector3Parameter viewportFocusPoint;

	public FloatParameter blurSpreadDistance;

	public FloatParameter safeZoneScreenRadius;

	public Texture2DParameter blurMask;

	public MaterialParameter material;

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
