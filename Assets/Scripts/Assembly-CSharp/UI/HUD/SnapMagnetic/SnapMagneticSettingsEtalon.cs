using Configs;
using UnityEngine;

namespace UI.HUD.SnapMagnetic
{
	[CreateAssetMenu(fileName = "SnapMagneticSettingsEtalon", menuName = "Configs/Snap/SnapMagneticSettingsEtalon", order = 0)]
	public class SnapMagneticSettingsEtalon : BaseSnapMagneticSettings
	{
		[Header("Inside")]
		public bool m_useSmooth;

		public AnimationCurve m_autoDragSmoothCurve;

		[Min(0f)]
		public float m_smoothFactor;

		[Min(0f)]
		public float m_snapSpeed;

		[Header("Outside")]
		[Min(0.0001f)]
		public float m_autoDragOutDuration;

		[Range(0f, 59.999f)]
		public float m_smoothOutFactor;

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
