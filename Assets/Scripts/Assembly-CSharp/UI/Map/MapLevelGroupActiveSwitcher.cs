using System.Collections.Generic;
using Gameplay.Animations;
using Gameplay.JellyJoints;
using UnityEngine;

namespace UI.Map
{
	public class MapLevelGroupActiveSwitcher : MonoBehaviour
	{
		[SerializeField]
		private Behaviour[] _otherComponents;

		private readonly List<ObjectPartJellyRotationJointGroup> _jellyGroups;

		private readonly List<SimpleAnimation> _simpleAnimations;

		private bool _initialized;

		private void Init()
		{
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void SetEnabled(bool value)
		{
		}
	}
}
