using Audio;
using Subtitles;
using UnityEngine;

namespace Gameplay.Scenes
{
	public class ShipMusicProgressController : MonoBehaviour
	{
		public enum MusicProgress
		{
			Start = 0,
			Pirates = 1,
			Cutscene = 2
		}

#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _music;
#endif

		[SerializeField]
		private RepliqueReference _repliqueForPirates;

		[SerializeField]
		private EndCutsceneController _cutsceneController;

		private LevelProgressController _levelProgressController;

		private LevelSwitcher _levelSwitcher;

		private NestingLevelManager _levelManager;

		private LevelCompleteHandler _levelCompleteHandler;

		private SubtitlesController _subtitlesController;

		private MusicProgress _currentProgress;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnCutsceneStarted()
		{
		}

		private void OnCutsceneCompleted()
		{
		}

		private void OnPlayReplique(Replique replique)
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
	}
}
