using UnityEngine;

namespace Audio
{
	[CreateAssetMenu(fileName = "AudioSourceFaderConfig", menuName = "Configs/AudioSourceFaderConfig", order = 0)]
	public class AudioSourceFaderConfig : ScriptableObject
	{
		public AnimationCurve m_curve;

		public float m_activateDuration;

		public float m_deactivateDuration;
	}
}
