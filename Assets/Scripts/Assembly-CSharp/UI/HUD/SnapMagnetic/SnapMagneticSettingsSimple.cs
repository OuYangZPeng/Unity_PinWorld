using Configs;
using UnityEngine;

namespace UI.HUD.SnapMagnetic
{
	[CreateAssetMenu(fileName = "SnapMagneticSettingsSimple", menuName = "Configs/Snap/SnapMagneticSettingsSimple", order = 0)]
	public class SnapMagneticSettingsSimple : BaseSnapMagneticSettings
	{
		public AnimationCurve m_snapCurve;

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
