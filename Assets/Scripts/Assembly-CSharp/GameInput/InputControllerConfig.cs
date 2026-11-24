using UnityEngine;
using UnityEngine.Serialization;

namespace GameInput
{
	[CreateAssetMenu(fileName = "InputControllerConfig", menuName = "Configs/Input/InputControllerConfig", order = 0)]
	public class InputControllerConfig : ScriptableObject
	{
		[Header("Virtual cursor settings")]
		public float m_joystickMouseSpeed;

		public float m_joystickMouseAcceleration;

		public float m_joystickMouseGravity;

		public AnimationCurve m_joystickMouseAccelerationCurve;

		[FormerlySerializedAs("m_moveCursorByGiroscope")]
		public bool m_moveCursorByGyroscope;

		[FormerlySerializedAs("m_giroscopeSensitivity")]
		public float m_gyroscopeSensitivity;

		[FormerlySerializedAs("m_giroscopeSmoothTime")]
		public float m_gyroscopeSmoothTime;

		[Min(0f)]
		public float m_accelerometerWeight;

		[Header("Camera control settings")]
		public float m_rotateCameraSpeed;

		public float m_rotateCameraAcceleration;

		public AnimationCurve m_rotateCameraAccelerationCurve;

		[Header("Pan")]
		[Range(0.01f, 60f)]
		public float m_gamepadPanSpeedLerp;

		public float m_gamepadPanCameraMaxSpeed;

		public float m_gamepadPanCameraSpeed;

		public float m_gamepadPanCameraAcceleration;

		public AnimationCurve m_gamepadPanCameraAccelerationCurve;

		[FormerlySerializedAs("m_rotateCameraByGiroscope")]
		public bool m_rotateCameraByGyroscope;

		[FormerlySerializedAs("m_giroscopeRotateCameraSensitivity")]
		public float m_gyroscopeRotateCameraSensitivity;

		[FormerlySerializedAs("m_giroscopeRotateCameraSmoothTime")]
		public float m_gyroscopeRotateCameraSmoothTime;

		public ControllerModelMap[] m_controllerModelMaps;

		private void OnValidate()
		{
		}
	}
}
