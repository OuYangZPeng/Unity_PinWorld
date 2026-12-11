using Audio;
using Subtitles;
using UnityEngine;

namespace Gameplay.Scenes.Ben
{
	public class BenMusicProgressController : MonoBehaviour
	{
		public enum MusicProgress
		{
			Start = 0,
			Piano = 1,
			Guitar = 2,
			Mallet = 3,
			End = 4
		}

#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _music;
#endif

		[SerializeField]
		private RepliqueReference _pianoReplique;

		[SerializeField]
		private RepliqueReference _guitarReplique;

		[SerializeField]
		private RepliqueReference _malletReplique;

		[SerializeField]
		private RepliqueReference _endReplique;

		private SubtitlesController _subtitlesController;

		private LevelProgressController _levelProgressController;

		private MusicProgress _currentProgress;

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

		public void PlayStartMusic()
		{
		}

		public void PlayPianoMusic()
		{
		}

		public void PlayGuitarMusic()
		{
		}

		public void PlayMalletMusic()
		{
		}

		public void PlayEndMusic()
		{
		}

		private void UpdateMusicProgress()
		{
		}

		private void OnPlayReplique(Replique replique)
		{
		}
	}
}
