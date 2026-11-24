using UnityEngine;

namespace Gameplay.Animations
{
	[CreateAssetMenu(fileName = "EyeBlinkConfig", menuName = "Configs/Animations/EyeBlinkConfig", order = 0)]
	public class EyeBlinkConfig : ScriptableObject
	{
		public Vector2 m_blinkCooldown;

		[Range(0f, 1f)]
		public float m_blinkDuration;

		[Range(0f, 0.2f)]
		public float m_blinkClosedDelay;
	}
}
