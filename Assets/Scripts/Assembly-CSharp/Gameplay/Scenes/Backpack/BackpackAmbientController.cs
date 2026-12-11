using System.Collections.Generic;
using Audio;
using UnityEngine;

namespace Gameplay.Scenes.Backpack
{
	public class BackpackAmbientController : MonoBehaviour
	{
#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _audioSource;
#endif

		[SerializeField]
		private List<NestingObject> _disabledInNestingObjects;

		private NestingLevelManager _nestingLevelManager;

		private LevelSwitcher _levelSwitcher;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnLevelSwitched(NestingObject nestingObject, NestingLevelManager.NestingInfo nestingInfo)
		{
		}

		private bool ContainsAllowedNestingObject(NestingObject nestingObject)
		{
			return false;
		}
	}
}
