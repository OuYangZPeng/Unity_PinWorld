#if PINWORLD_ENABLE_FMOD
using FMOD.Studio;
#endif
using UnityEngine;
using UnityEngine.Serialization;

namespace Gameplay.Water
{
	public class WaterCursorSound : MonoBehaviour
	{
		[SerializeField]
		private BaseSoundSFX _waterSFX;

		[FormerlySerializedAs("_cusrorSpeedMultiplier")]
		[FormerlySerializedAs("_speedMultiplier")]
		[SerializeField]
		private float _cursorSpeedMultiplier;

		[Range(0f, 59.999f)]
		[SerializeField]
		private float _positionLerpSpeed;

#if PINWORLD_ENABLE_FMOD
		private EventInstance _eventInstance;
#endif

		private Vector3 _lastMouseWorldPos;

		private float _cursorSpeed;

		private bool _initialized;

		private Vector3 _soundWorldPosition;

		private Vector3? _hitPosition;

		private int _lastHitFrame;

#if PINWORLD_ENABLE_FMOD
		private PARAMETER_ID _cursorSpeedParamId;
#endif

		private float _lastHitTime;

		private bool _hasFocus;

		private float _volumeMultiplier;

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void SetCursorSpeedValue(float cursorSpeed)
		{
		}

		public void SetHitPosition(Vector3? position)
		{
		}

		private void OnDestroy()
		{
		}

		private void OnApplicationFocus(bool hasFocus)
		{
		}

		public void SetVolume(float value)
		{
		}
	}
}
