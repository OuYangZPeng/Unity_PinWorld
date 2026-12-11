using Audio;
using Gameplay.Objects;
using UnityEngine;

namespace Gameplay.Scenes.Travel
{
	public class TravelMusicProgressController : MonoBehaviour
	{
		public enum MusicProgress
		{
			Start = 0,
			Flower = 1,
			Hay = 2,
			Bird = 3,
			Cutscene = 4
		}

#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _music;
#endif

		[SerializeField]
		private NestingObject _flowerNesting;

		[SerializeField]
		private CompoundObjectsEventsHandler _flowerObjectsHandler;

		[SerializeField]
		private CompoundObjectsEventsHandler _hayObjectsHandler;

		[SerializeField]
		private CompoundObjectsEventsHandler _birdObjectsHandler;

		[SerializeField]
		private CompoundObjectsEventsHandler _lastObjectsHandler;

		private LevelProgressController _levelProgressController;

		private LevelSwitcher _levelSwitcher;

		private LevelCompleteHandler _levelCompleteHandler;

		private MusicProgress _currentProgress;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnFlowerObjectsAssembled(CompoundObjectsEventsHandler handler, ObjectPart objectPart, bool playWithSounds)
		{
		}

		private void OnHayObjectsAssembled(CompoundObjectsEventsHandler handler, ObjectPart objectPart, bool playWithSounds)
		{
		}

		private void OnBirdObjectsAssembled(CompoundObjectsEventsHandler handler, ObjectPart objectPart, bool playWithSounds)
		{
		}

		private void OnLastObjectsAssembled(CompoundObjectsEventsHandler handler, ObjectPart objectPart, bool playWithSounds)
		{
		}

#if PINWORLD_ENABLE_FMOD
		private void OnMusicPlay(FMODAudioSource audioSource)
		{
		}
#endif

		private void UpdateMusicProgress()
		{
		}

		private MusicProgress GetMainProgress()
		{
			return MusicProgress.Start;
		}
	}
}
