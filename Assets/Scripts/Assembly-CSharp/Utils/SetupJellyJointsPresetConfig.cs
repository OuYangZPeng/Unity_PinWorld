using Gameplay.JellyJoints;
using UnityEngine;

namespace Utils
{
	[CreateAssetMenu(fileName = "SetupJellyJointsPreset", menuName = "Configs/SetupJellyJointsPreset", order = 0)]
	public class SetupJellyJointsPresetConfig : ScriptableObject
	{
		public GameObject m_jellyJointsPresetPrefab;

		public JellyRotationJointConfig m_jellyJointsOverrideConfig;
	}
}
