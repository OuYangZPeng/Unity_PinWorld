using UnityEngine;

namespace Gameplay.Water
{
	[CreateAssetMenu(fileName = "WaterSurfaceConfig", menuName = "Configs/Water/WaterSurfaceConfig", order = 0)]
	public class WaterSurfaceConfig : ScriptableObject
	{
		[Range(0f, 1f)]
		public float m_decay;

		[Range(0f, 1f)]
		public float m_speedY;

		[Range(0f, 1000f)]
		public float m_maxSpeedY;

		[Range(0f, 1000f)]
		public float m_maxHeight;

		[Range(0f, 200f)]
		public float m_restoringStrength;
	}
}
