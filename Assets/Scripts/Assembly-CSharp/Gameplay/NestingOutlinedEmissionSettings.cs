using UnityEngine;

namespace Gameplay
{
	public class NestingOutlinedEmissionSettings : MonoBehaviour
	{
		[ColorUsage(false, true)]
		public Color m_defaultEmissionColor;

		[ColorUsage(false, true)]
		public Color m_maxEmissionColor;

		public AnimationCurve m_emissionCurve;
	}
}
