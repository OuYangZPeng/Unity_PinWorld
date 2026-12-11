using Audio;
using Subtitles;
using UnityEngine;

namespace Gameplay.Scenes
{
	public class TogetherMusicProgressController : MonoBehaviour
	{
		public enum MusicProgress
		{
			Start = 0,
			End = 1
		}

		private const string PARAM_NAME = "Together_Progress";

#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _music;
#endif

		[Range(0f, 100f)]
		[SerializeField]
		private float _endProgress;

		private LevelProgressController _levelProgressController;

		private LevelSwitcher _levelSwitcher;

		private NestingLevelManager _nestingLevelManager;

		private LevelCompleteHandler _levelCompleteHandler;

		private SubtitlesController _subtitlesController;

		private MusicProgress _currentProgress;

		private bool _endProgressReached;

		private bool _initializedCalled;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Start()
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

		private void OnSubtitlesInitialized()
		{
		}

		private void OnStoryObjectPlaced(NestingLevelManager.ItemPair itemPair)
		{
		}

		private void UpdateUnlockedState()
		{
		}
	}
}
