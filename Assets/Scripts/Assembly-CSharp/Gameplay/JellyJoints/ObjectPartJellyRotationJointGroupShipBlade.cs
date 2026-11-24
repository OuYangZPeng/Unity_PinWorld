using UnityEngine;

namespace Gameplay.JellyJoints
{
	public class ObjectPartJellyRotationJointGroupShipBlade : ObjectPartJellyRotationJointGroup
	{
		[SerializeField]
		private Vector3 m_axis;

		protected override void HandleTap(Vector3 point, JellyRotationJoint clickJoint)
		{
		}

		protected override void HandleHover(Vector3 point, Vector3 force, JellyRotationJoint hoverJoint, float forcePower)
		{
		}
	}
}
