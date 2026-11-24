using UnityEngine;

namespace Gameplay.Objects
{
	[CreateAssetMenu(fileName = "HighlightConfig", menuName = "Configs/HighlightConfig", order = 0)]
	public class HighlightConfig : ScriptableObject
	{
		public float m_duration;

		public float m_radiusMultiplier;

		public AnimationCurve m_curve;

		public Color m_highlightColor;
	}
}
