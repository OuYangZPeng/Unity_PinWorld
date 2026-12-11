using Audio;
#if PINWORLD_ENABLE_FMOD
using FMOD.Studio;
#endif
using UnityEngine;

namespace Gameplay.Animations
{
	public class JellyJointSpeedSFXHandler : MonoBehaviour
	{
		[SerializeField]
		private JellyRotationJoint _jellyRotationJoint;

#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _audioSource;
#endif

		[SerializeField]
		private float _deactivationDelay;

		[SerializeField]
		private float _deactivateSpeedMin;

		[SerializeField]
		private string _sfxParamName;

		[SerializeField]
		private float _speedMultiplier;

		private bool _audioSourceEnabled;

		private float _lastActiveTime;

#if PINWORLD_ENABLE_FMOD
		private PARAMETER_ID? _speedParamId;
#endif

		private void Awake()
		{
		}

		private void Update()
		{
		}
	}
}
