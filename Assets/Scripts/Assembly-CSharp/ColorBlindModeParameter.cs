#if PINWORLD_ENABLE_URP_RENDERGRAPH
using System;
using UnityEngine.Rendering;

[Serializable]
public sealed class ColorBlindModeParameter : VolumeParameter<ColorBlindComponent.ColorBlindMode>
{
	public ColorBlindModeParameter(ColorBlindComponent.ColorBlindMode value, bool overrideState = false)
	{
	}
}
#endif
