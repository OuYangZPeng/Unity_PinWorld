using UnityEngine;

namespace Gameplay.Objects
{
	[CreateAssetMenu(fileName = "HintConfig", menuName = "Configs/HintConfig", order = 0)]
	public class HintConfig : ScriptableObject
	{
		public float m_timeScale;

		public float m_timescaleMax;

		public AnimationCurve m_curve;

		public Color m_hintColor;

		public AnimationCurve m_timescaleLerpCurve;

		public AnimationCurve m_delayedAlphaCurve;
	}
}
