using UnityEngine;

namespace Gameplay.JellyJoints
{
	[CreateAssetMenu(fileName = "JellyRotationJointConfig", menuName = "Configs/Physics/JellyRotationJointConfig", order = 0)]
	public class JellyRotationJointConfig : ScriptableObject
	{
		public JellyRotationJoint.SpringSettings m_springSettings;
	}
}
