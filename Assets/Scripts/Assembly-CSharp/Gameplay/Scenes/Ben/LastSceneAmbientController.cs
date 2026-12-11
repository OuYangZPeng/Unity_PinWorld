using Audio;
using Subtitles;
using UnityEngine;

namespace Gameplay.Scenes.Ben
{
	public class LastSceneAmbientController : MonoBehaviour
	{
#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _ambient;
#endif

		[SerializeField]
		private RepliqueReference _endReplique;

		[SerializeField]
		private float _delayBeforeStop;

		private SubtitlesController _subtitlesController;

		private LevelProgressController _levelProgressController;

		private float _endRepliqueStartedTime;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnPlayReplique(Replique replique)
		{
		}

		private void Update()
		{
		}
	}
}
