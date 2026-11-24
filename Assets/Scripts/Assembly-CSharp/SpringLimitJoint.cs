using UnityEngine;

public class SpringLimitJoint : MonoBehaviour
{
	public Rigidbody m_connectedBody;

	public Vector3 m_anchor;

	public Vector3 m_connectedAnchor;

	public float m_spring;

	public float m_minDistance;

	public float m_maxDistance;

	private Rigidbody _rigidbody;

	private void OnEnable()
	{
	}

	private void FixedUpdate()
	{
	}

	private void OnDrawGizmosSelected()
	{
	}
}
