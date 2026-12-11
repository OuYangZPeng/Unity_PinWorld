using System;
using System.Collections.Generic;
using Audio;
using UnityEngine;

namespace Gameplay.Scenes.Backpack
{
	public class BackpackNestingMonkSoundPlayer : MonoBehaviour
	{
		[Serializable]
		public class MongNestingInfo
		{
			public NestingObject m_nestingObject;

			public Transform m_audioContainer;
		}

#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _music;
#endif

#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _audioSource;
#endif

		[SerializeField]
		private List<MongNestingInfo> _playInNestings;

		private LevelSwitcher _levelSwitcher;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

#if PINWORLD_ENABLE_FMOD
		private void OnAudioPlay(FMODAudioSource audioSource)
		{
		}
#endif

		private void OnNestingLevelSwitched(NestingObject nestingObject, NestingLevelManager.NestingInfo nestingInfo)
		{
		}
	}
}
