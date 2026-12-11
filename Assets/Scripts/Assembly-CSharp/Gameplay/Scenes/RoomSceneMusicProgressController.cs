using Audio;
using Common;
using Subtitles;
using UnityEngine;

namespace Gameplay.Scenes
{
	public class RoomSceneMusicProgressController : MonoBehaviour
	{
		public enum MusicProgress
		{
			Start = 0,
			Table = 1,
			End = 2,
			Cutscene = 3,
			Cutscene2 = 4
		}

		private const string PARAM_NAME = "DiningRoom_Progress";

#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _music;
#endif

		[SerializeField]
		private RepliqueReference _repliqueForTable;

		[SerializeField]
		private RepliqueReference _repliqueForEnd;

		[SerializeField]
		private EndCutsceneController _cutsceneController;

		private LevelProgressController _levelProgressController;

		private SubtitlesController _subtitlesController;

		private MusicProgress _currentProgress;

		private readonly CompositeMessagesDynamic _compositeMessages;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private bool IsRepliquePlayed(RepliqueReference repliqueReference)
		{
			return false;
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

		private void SetProgress(MusicProgress progress)
		{
		}

		private void UpdateMusicProgress()
		{
		}

		public void OnFirstTimelineStart()
		{
		}

		public void OnFirstTimelineEnd()
		{
		}
	}
}
