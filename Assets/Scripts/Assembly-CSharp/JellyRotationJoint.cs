using System;
using Gameplay.JellyJoints;
using UniLabs.LogRange;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.Serialization;
using Utilities.ExecutionOrderControl.Attributes;

[ExecuteBefore(typeof(RigBuilder))]
public class JellyRotationJoint : MonoBehaviour, IJellyJoint
{
	public enum RotationSpringMode
	{
		Disabled = 0,
		Same = 1,
		Custom = 2
	}

	[Serializable]
	public class SpringSettings
	{
		[LogRange(0.0001f, 500f, 10000f)]
		public float m_springCoef;

		[LogRange(0f, 1f, 100f)]
		public float m_drag;

		[LogRange(0f, 1f, 100f)]
		public float m_dragFriction;

		public RotationSpringMode m_rotationMode;

		[LogRange(0.0001f, 500f, 10000f)]
		public float m_rotationSpringCoef;

		[LogRange(0f, 1f, 100f)]
		public float m_rotationDrag;

		[LogRange(0f, 1f, 100f)]
		public float m_rotationDragFriction;
	}

	public Transform m_parent;

	public Transform m_referenceParentTransform;

	[Tooltip("Положение кончика объекта")]
	public Transform m_offsetChildTransform;

	[Tooltip("Положение кончика объекта относительно родителя(ParentTransform) в локальных координатах")]
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	[PositionGizmo(PositionGizmoSpace.World, "OffsetGetter", "OffsetSetter")]
#endif
	public Vector3 m_offset;

	[LogRange(0.1f, 1f, 20f)]
	public float m_offsetScale;

	[Range(0f, 1f)]
	public float m_affectPower;

	public bool m_resetOnEnable;

	public bool m_useLimit;

	[Range(0f, 180f)]
	public float m_angleLimit;

	public JellyRotationJointConfig m_springConfig;

	[FormerlySerializedAs("m_springSettings")]
	[SerializeField]
	private SpringSettings _springSettings;

	private Transform _transform;

	private IJellyJoint _parentJoint;

	private Vector3 _localUp;

	private Vector3 _localUpPerpendicular;

	private Quaternion? _initialRotation;

	private Quaternion? _initialLocalRotation;

	private Vector3 _initialOffset;

	private int _lastUpdatedFrame;

	private float _rotationYSpeed;

	private float _currentYRotation;

	private Quaternion _parentPrevRotation;

	private Vector3 _calculatedPos;

	private Vector3 _localCalculatedPos;

	private Vector3 _prevTransformPos;

	private Vector3 _moveRotationSpeed;

	private float _affectPowerMultiplier;

	private bool _enabled;

	private bool _initialized;

	public SpringSettings m_springSettings => null;

	public Transform m_transform => null;

	public Vector3 m_calculatedPos => default;

	public Vector3 m_moveRotationSpeed => default;

	public bool m_enabled => false;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private Vector3 GetOffset()
	{
		return default;
	}

	private Vector3? OffsetGetter()
	{
		return null;
	}

	private void OffsetSetter(Vector3 targetWorldPos)
	{
	}

	private void ResetSpeeds(bool totalReset)
	{
	}

	public void ResetRotation()
	{
	}

	public void Update()
	{
	}

	private void UpdateCalculatedPosition()
	{
	}

	private Vector3 MinimizeEulerAngles(Vector3 v)
	{
		return default;
	}

	private void UpdateLocalRotation()
	{
	}

	private float CalculateRelativeAngleAroundAxis(Quaternion a, Quaternion b, Vector3 upPerpendicular, Vector3 axisNormalized)
	{
		return 0f;
	}

	private void LimitAngle()
	{
	}

	public void SetAffectPower(float affectPower)
	{
	}

	public void ApplyTorque(Vector3 axis, float torque)
	{
	}

	public void ApplyForceByAxis(Vector3 axis, float force)
	{
	}

	public void ApplyForceByDir(Vector3 forceDirNormalized, float force)
	{
	}

	private Vector3 GetPerpendicularVector(Vector3 vector)
	{
		return default;
	}
}
