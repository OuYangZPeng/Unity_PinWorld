using Audio;
using Common;
using Gameplay.Objects;
using UnityEngine;

namespace Gameplay.Scenes.Fight
{
	public class FightMusicProgressController : MonoBehaviour
	{
		public enum MusicProgress
		{
			Start = 0,
			FiveCarrots = 1,
			Tetris_1 = 2,
			Tetris_2 = 3,
			Dresser = 4,
			Fight = 5,
			Fight_White_Paper = 6
		}

#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _music;
#endif

		[SerializeField]
		private CompoundObjectsEventsHandler _fiveCarrotsEventsHandler;

		[SerializeField]
		private CompoundObjectsEventsHandler _tetris1EventsHandler;

		[SerializeField]
		private CompoundObjectsEventsHandler _tetris2EventsHandler;

		[SerializeField]
		private CompoundObjectsEventsHandler _dresserEventsHandler;

		private LevelProgressController _levelProgressController;

		private MusicProgress _currentProgress;

		private bool _awakeCalled;

		private bool _gameOverShowed;

		private readonly CompositeMessagesDynamic _compositeMessages;

		private void Awake()
		{
		}

		private void OnDestroy()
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

		public void OnEnterLastNesting()
		{
		}

		public void InGameplayAndRepliquesCompleted()
		{
		}

		public void OnCutscenesCompleted()
		{
		}

		private void OnFiveCarrotsAssembled(CompoundObjectsEventsHandler handler, ObjectPart objectPart, bool playWithSoundAndAnim)
		{
		}

		private void OnTetris1Assembled(CompoundObjectsEventsHandler handler, ObjectPart objectPart, bool playWithSoundAndAnim)
		{
		}

		private void OnTetris2Assembled(CompoundObjectsEventsHandler handler, ObjectPart objectPart, bool playWithSoundAndAnim)
		{
		}

		private void OnDresserAssembled(CompoundObjectsEventsHandler handler, ObjectPart objectPart, bool playWithSoundAndAnim)
		{
		}

		public void OnGameOverShowed(bool atStart)
		{
		}
	}
}
