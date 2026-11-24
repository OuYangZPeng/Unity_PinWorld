using UnityEngine;

namespace Gameplay.Scenes
{
	[CreateAssetMenu(fileName = "GravityCollisionPenetrationConfig", menuName = "Configs/Gravity/GravityCollisionPenetrationConfig", order = 0)]
	public class GravityCollisionPenetrationConfig : ScriptableObject
	{
		[Min(0f)]
		public float m_immediatelyResetDistance;

		[Min(0f)]
		public float m_maxAvailablePenetrationDistance;

		[Min(0f)]
		public float m_delayBeforeResetWhenPenetrate;

		[Min(0f)]
		public float m_disableTeleportAfterFirstCollision;

		[Min(0f)]
		public float m_maxEnterExitInterval;

		[Min(0f)]
		public float m_teleportAnimDurationHide;

		public AnimationCurve m_teleportAnimScaleCurveHide;

		[Min(0f)]
		public float m_teleportAnimDurationShow;

		public AnimationCurve m_teleportAnimScaleCurveShow;
	}
}
