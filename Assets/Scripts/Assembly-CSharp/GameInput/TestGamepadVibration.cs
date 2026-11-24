using UnityEngine;

namespace GameInput
{
	public class TestGamepadVibration : MonoBehaviour
	{
		[Range(0f, 1f)]
		[SerializeField]
		private float _motorLevel;

		[Range(0f, 3f)]
		[SerializeField]
		private float _duration;

		[SerializeField]
		private bool _stopOtherMotors;

		[SerializeField]
		private AnimationCurve _motorLevelCurve;

		private void Start()
		{
		}

		private void Update()
		{
		}
	}
}
