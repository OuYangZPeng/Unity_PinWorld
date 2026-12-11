#if PINWORLD_ENABLE_URP_RENDERGRAPH
using System;
using UnityEngine.Rendering;

[Serializable]
[VolumeComponentMenu("Custom/ColorBlindCorrection")]
public class ColorBlindComponent : VolumeComponent, IPostProcessComponent
{
	public enum ColorBlindMode
	{
		Off = -1,
		Protanopia = 0,
		Deuteranopia = 1,
		Tritanopia = 2
	}

	public ColorBlindModeParameter m_mode;

	public MaterialParameter m_material;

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
