#if PINWORLD_ENABLE_FMOD
using FMOD.Studio;
#endif
using Gameplay.Objects;
using UnityEngine;
using Utils;

namespace Gameplay.Animations
{
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class HoverWheelAnimation : BaseObjectAnimator, IPrebakeHandler
#else
	public class HoverWheelAnimation : BaseObjectAnimator
#endif
	{
		public BaseObjectAnimator m_detachedObjectAnimator;

		[SerializeField]
		private Transform _targetTransform;

		[SerializeField]
		private Vector3 _localRotationAxis;

		[SerializeField]
		private float _placeAddVelocity;

		[SerializeField]
		private float _tapAddVelocity;

		[SerializeField]
		private float _cursorSpeedMultiplier;

		[Range(0f, 59.99f)]
		[SerializeField]
		private float _drag;

		[SerializeField]
		private float _friction;

		[SerializeField]
		private float _maxSpeed;

		[SerializeField]
		private float _tapCooldown;

		[SerializeField]
		private float _startDelay;

		[Header("Rotation SFX")]
		[SerializeField]
		private BaseSoundSFX _rotationSFX;

		[SerializeField]
		private string _sfxSpeedParamName;

		[SerializeField]
		private bool _useCustomSfxSpeedParamMultiplier;

		[SerializeField]
		private float _sfxSpeedParamMultiplier;

		[SerializeField]
		private float _delayToAutostopRotationSFX;

		[SerializeField]
		private Transform _waitForPlaceObjectContainer;

		[SerializeField]
		private ObjectPart[] _customObjectsForWaitPlace;

		[HideInInspector]
		[SerializeField]
		private ObjectPart[] _waitForPlaceObjects;

		[SerializeField]
		private bool _handleOnlyCurrentNestingObjects;

		private Transform _transform;

		private bool _allPlaced;

		private float _prevTapTime;

		private int _placedFrame;

		private Quaternion _initialLocalRotation;

		private bool _initialized;

		private float _currentVelocity;

		private float _currentRotation;

#if PINWORLD_ENABLE_FMOD
		private EventInstance _rotationSFXInstance;
#endif

		private float _lastActiveSFXTime;

#if PINWORLD_ENABLE_FMOD
		private PARAMETER_ID? _sfxSpeedParamId;
#endif

		private bool _forceEnabled;

		public override bool m_allPlaced => false;

		public float m_currentRotation => 0f;

		private void Awake()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		private void Init()
		{
		}

		private void OnObjectPlace(ObjectPart part, bool playWithSoundAndAnim)
		{
		}

		private bool CheckAllPlaced()
		{
			return false;
		}

		public override void OnTap(Vector3 hitPoint)
		{
		}

		public override void OnHoverStart()
		{
		}

		public void OnHover(Vector3 point, Vector3 force)
		{
		}

		private void Update()
		{
		}

		private void AddVelocity(float addVelocity)
		{
		}

		private void UpdateRotationSFX()
		{
		}

		public void ForceEnable()
		{
		}

		public void OnPrebake()
		{
		}
	}
}
