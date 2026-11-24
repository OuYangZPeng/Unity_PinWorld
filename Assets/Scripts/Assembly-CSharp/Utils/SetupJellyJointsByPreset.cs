using Gameplay.JellyJoints;
using Gameplay.Objects;
using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace Utils
{
	public class SetupJellyJointsByPreset : MonoBehaviour
	{
		[SerializeField]
		private SetupJellyJointsPresetConfig _preset;

		[SerializeField]
		private ObjectPartJellyRotationJointGroup _jellyRotationJointGroup;

		[SerializeField]
		private DetachedObjectAnimator _detachedObjectAnimator;

		[SerializeField]
		private RigBuilder _rigBuilder;

		[SerializeField]
		private Rig _rig;

		[SerializeField]
		private GameObject _jellyJointsPresetInstance;
	}
}
