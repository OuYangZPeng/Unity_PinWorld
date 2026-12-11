using UnityEngine;
using Utils;

namespace UI.Map
{
	public class ObjectWhiteGroupBlendAlphaCurve : BaseMapMaskAlphaCurve
	{
		[SerializeField]
		private AnimationCurve _alphaCurve;

#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
		private BlendToWhiteTexture[] _blendToWhiteTextures;
#endif

		private void Awake()
		{
		}

		private void Init()
		{
		}

		public override void SetAlpha(float alpha)
		{
		}
	}
}
