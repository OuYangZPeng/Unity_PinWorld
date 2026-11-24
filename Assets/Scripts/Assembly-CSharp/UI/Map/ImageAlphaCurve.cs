using UnityEngine;
using UnityEngine.UI;

namespace UI.Map
{
	[RequireComponent(typeof(Image))]
	public class ImageAlphaCurve : BaseMapMaskAlphaCurve
	{
		[SerializeField]
		private AnimationCurve _alphaCurve;

		private Image _image;

		public Image image => null;

		public override void SetAlpha(float alpha)
		{
		}
	}
}
