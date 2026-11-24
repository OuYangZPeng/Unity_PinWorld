using UnityEngine;

public class JellyJoint : MonoBehaviour, IJellyJoint
{
	public Transform m_parent;

	[Tooltip("Автоматически вычислять Offset")]
	public bool m_autoconfigure;

	[Tooltip("Положение текущего объекта относительно родителя(ParentTransform)")]
	public Vector3 m_offset;

	[Tooltip("Коэффициент упругости")]
	public float m_springCoef;

	[Tooltip("Скорость затухания эффкта")]
	public float m_drag;

	[Tooltip("Использовать ограничения по расстоянию")]
	public bool m_useLimit;

	[Tooltip("Максимальное отклонение от позиции покоя")]
	public float m_maxOffset;

	private Transform _transform;

	private Vector3 _speed;

	private Vector3 _position;

	private float _sqrMaxOffset;

	private Quaternion _rotation;

	private int _lastUpdatedFrame;

	private IJellyJoint _parentJoint;

	private Vector3 _oldParentPosition;

	public bool m_enabled => false;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	public void Update()
	{
	}

	public void SetAffectPower(float affectPower)
	{
	}

	private void LimitPosition()
	{
	}
}
