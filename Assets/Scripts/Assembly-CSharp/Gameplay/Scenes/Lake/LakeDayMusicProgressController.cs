using Audio;
using UnityEngine;

namespace Gameplay.Scenes.Lake
{
	public class LakeDayMusicProgressController : MonoBehaviour
	{
		public enum MusicProgress
		{
			Start = 0,
			Fish = 1,
			AfterFish = 2,
			Island = 3,
			Tent = 4,
			Cutscene = 5
		}

#if PINWORLD_ENABLE_FMOD
		public static FMODAudioSource m_Music;
#endif

#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _music;
#endif

		[SerializeField]
		private NestingObject _fishNesting;

		[SerializeField]
		private NestingObject _tentNesting;

		[SerializeField]
		private NestingObject _palaroidNesting;

		private LevelProgressController _levelProgressController;

		private LevelSwitcher _levelSwitcher;

		private NestingLevelManager _levelManager;

		private LevelCompleteHandler _levelCompleteHandler;

		private MusicProgress _currentProgress;

		private bool _fishCompleted;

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

		private void OnNestingLevelSwitched(NestingObject nestingObject, NestingLevelManager.NestingInfo nestingInfo)
		{
		}

		public void OnBeforeLoadNightScene()
		{
		}

		private void OnNestingLevelCompleted()
		{
		}
	}
}
