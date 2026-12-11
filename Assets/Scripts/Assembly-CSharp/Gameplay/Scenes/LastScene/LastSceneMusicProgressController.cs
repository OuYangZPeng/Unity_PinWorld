using Audio;
using UnityEngine;
using Utilities.ExecutionOrderControl.Attributes;

namespace Gameplay.Scenes.LastScene
{
	[ExecuteAfter(typeof(NestingObject))]
	public class LastSceneMusicProgressController : MonoBehaviour
	{
		public enum MusicProgress
		{
			Start = 0,
			Backpack = 1,
			Blue = 2,
			CutScene = 3
		}

#if PINWORLD_ENABLE_FMOD
		public static FMODAudioSource m_Music;
#endif

#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _music;
#endif

		[SerializeField]
		private NestingObject _backpackNesting;

		[SerializeField]
		private LastSceneCompletedView _lastSceneCompletedView;

		[SerializeField]
		private SceneField _cutscene;

		private LevelProgressController _levelProgressController;

		private LevelSwitcher _levelSwitcher;

		private LevelCompleteHandler _levelCompleteHandler;

		private MusicProgress _currentProgress;

		private bool _backpackUnlocked;

		private bool _awakeCalled;

		private bool _isMainStep;

#if PINWORLD_ENABLE_FMOD
		public FMODAudioSource m_music => null;
#endif

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void SetIsMainStep(bool isMainStep)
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

		private void OnBackpackUnlock()
		{
		}

		public void OnLastObjectCollect()
		{
		}

		private void OnBeforeLoadCutScene(string scenePath)
		{
		}
	}
}
