using Configs;
using UnityEngine;

namespace UI.HUD.SnapMagnetic
{
	[CreateAssetMenu(fileName = "SnapMagneticSettings", menuName = "Configs/Snap/SnapMagneticSettings", order = 0)]
	public class SnapMagneticSettings : BaseSnapMagneticSettings
	{
		[Min(0.0001f)]
		public float m_autoDragInDuration;

		[Min(0.0001f)]
		public float m_autoDragOutDuration;

		public AnimationCurve m_autoDragInCurve;

		public AnimationCurve m_autoDragOutCurve;

		[Header("Smooth by mouse speed")]
		public bool m_smoothByMouseSpeed;

		[Min(0f)]
		public float m_maxMouseSpeed;

		[Min(0.001f)]
		public float m_mouseSmoothTime;

		[Min(0.001f)]
		public float m_mouseSmoothTime2;

		public AnimationCurve m_mouseSpeedCurve;

		public override BaseSnapMagneticController CreateSnapMagneticController(ProjectConfig projectConfig)
		{
			return null;
		}
	}
}
