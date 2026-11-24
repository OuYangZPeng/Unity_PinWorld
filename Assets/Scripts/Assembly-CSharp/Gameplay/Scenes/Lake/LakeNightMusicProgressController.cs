using Audio;
using UnityEngine;

namespace Gameplay.Scenes.Lake
{
	public class LakeNightMusicProgressController : MonoBehaviour
	{
#if WOODO_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _nightMusic;
#endif

		[SerializeField]
		private EndCutsceneController _cutsceneController;

#if WOODO_ENABLE_FMOD
		private FMODAudioSource _music;
#endif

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
	}
}
