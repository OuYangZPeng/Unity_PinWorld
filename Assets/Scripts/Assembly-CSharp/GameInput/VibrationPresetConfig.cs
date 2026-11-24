using System;
using Rewired;
using UnityEngine;

namespace GameInput
{
	[CreateAssetMenu(fileName = "VibrationPresetConfig", menuName = "Configs/Input/VibrationPresetConfig", order = 0)]
	public class VibrationPresetConfig : ScriptableObject
	{
		[Serializable]
		public abstract class BaseVibrationSettings
		{
			public float m_duration;

			[Range(0f, 1f)]
			public float m_motorLevel;

			public abstract bool Compatibility(Joystick joystick);

			public abstract void ApplyVibration(InputController inputController, Joystick joystick, object channel, float progress);
		}

		[Serializable]
		public class MainVibrationSettings : BaseVibrationSettings
		{
			public bool m_useLeftVibration;

			public AnimationCurve m_leftCurve;

			public bool m_useRightVibration;

			public AnimationCurve m_rightCurve;

			public override bool Compatibility(Joystick joystick)
			{
				return false;
			}

			public override void ApplyVibration(InputController inputController, Joystick joystick, object channel, float progress)
			{
			}
		}

		[Serializable]
		public class XBoxVibrationSetting : MainVibrationSettings
		{
			public bool m_useLeftShiftVibration;

			public AnimationCurve m_leftShiftCurve;

			public bool m_useRightShiftVibration;

			public AnimationCurve m_rightShiftCurve;

			public override bool Compatibility(Joystick joystick)
			{
				return false;
			}

			public override void ApplyVibration(InputController inputController, Joystick joystick, object channel, float progress)
			{
			}
		}

		[Serializable]
		public class SwitchVibrationSetting : BaseVibrationSettings
		{
			public bool m_useLeftVibration;

			public AnimationCurve m_leftAmplitudeLowCurve;

			public AnimationCurve m_leftAmplitudeHighCurve;

			public AnimationCurve m_leftFrequencyLowCurve;

			public AnimationCurve m_leftFrequencyHighCurve;

			public bool m_useRightVibration;

			public AnimationCurve m_rightAmplitudeLowCurve;

			public AnimationCurve m_rightAmplitudeHighCurve;

			public AnimationCurve m_rightFrequencyLowCurve;

			public AnimationCurve m_rightFrequencyHighCurve;

			public override bool Compatibility(Joystick joystick)
			{
				return false;
			}

			public override void ApplyVibration(InputController inputController, Joystick joystick, object channel, float progress)
			{
			}
		}

		public bool m_enabled;

		public MainVibrationSettings m_mainSettings;

		public bool m_overrideForDualSense;

		public MainVibrationSettings m_playstationDualSense;

		public bool m_overrideForDualShock;

		public bool m_useAsDualSense;

		public MainVibrationSettings m_playstationDualShock;

		public bool m_overrideForXBox;

		public XBoxVibrationSetting m_xbox;

		public bool m_overrideForSwitch;

		public SwitchVibrationSetting m_switch;

		public void Play()
		{
		}
	}
}
