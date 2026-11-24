using UnityEngine;

namespace Gameplay
{
	[CreateAssetMenu(fileName = "HitSFXConfig", menuName = "Configs/HitSFXConfig", order = 0)]
	public class HitSFXConfig : ScriptableObject
	{
		public float m_hitSFXCooldown;

		public float m_hitSFXVolumeMultiplier;
	}
}
